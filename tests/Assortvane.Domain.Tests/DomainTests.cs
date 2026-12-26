using Assortvane.Domain.Analyses;
using Assortvane.Domain.Identity;
using Assortvane.Domain.Products;
using Xunit;

namespace Assortvane.Domain.Tests;

public class DomainTests
{
    private readonly ProductCandidate _candidate = new("Cup", "Kitchen");
    private readonly SaleTerms _terms = new(10m, 0.15m, 2m, 0m, 0.2m);
    private readonly AnalysisMetrics _metrics = new(9m, 11m, 10m, 10m, -3.5m, -0.35m);

    private MarketOfferSnapshot Offer(decimal price) =>
        new(_candidate, "Cup", price, DateTimeOffset.UtcNow);

    [Fact]
    public void AnalysisRequiresOneToThreeDistinctCandidates()
    {
        var analysis = new Analysis(new User(), _candidate, _terms, []);
        Assert.Throws<InvalidOperationException>(() => analysis.RemoveItem(_candidate.Id));
        Assert.Throws<InvalidOperationException>(() => analysis.AddItem(_candidate, _terms, []));
        analysis.AddItem(new("Plate", "Kitchen"), _terms, []);
        analysis.AddItem(new("Fork", "Kitchen"), _terms, []);
        Assert.Throws<InvalidOperationException>(() => analysis.AddItem(new("Knife", "Kitchen"), _terms, []));
        Assert.Equal(3, analysis.Items.Count);
        analysis.RemoveItem(_candidate.Id);
        Assert.DoesNotContain(analysis.Items, item => item.CandidateId == _candidate.Id);
    }

    [Fact]
    public void CompletedReportRetainsOriginalInputsAndResults()
    {
        var owner = new User();
        var offers = new List<MarketOfferSnapshot> { Offer(9), Offer(10), Offer(11) };
        var analysis = new Analysis(owner, _candidate, _terms, offers);
        offers[0] = Offer(50);
        offers.Clear();
        Assert.Throws<InvalidOperationException>(() => analysis.Complete());
        analysis.RecordMetrics(_candidate.Id, _metrics);
        analysis.Complete(new Recommendation("Review costs", "Provider", "Model"));

        var item = Assert.Single(analysis.Items);
        Assert.Equal(owner.Id, analysis.UserId);
        Assert.Equal(analysis.Id, item.AnalysisId);
        Assert.Equal(9m, item.ConfirmedOffers[0].ListedPrice);
        Assert.Equal(0.15m, item.Terms.CommissionRate);
        Assert.Equal(_metrics, item.Metrics);
        Assert.Equal("Model", analysis.FinalRecommendation?.Model);
        Assert.Throws<InvalidOperationException>(() => analysis.AddItem(new("Fork", "Kitchen"), _terms, []));
        Assert.Throws<InvalidOperationException>(() => analysis.RecordMetrics(_candidate.Id, _metrics));
        Assert.Throws<InvalidOperationException>(() => analysis.Complete());
    }

    [Fact]
    public void InsufficientDataCanBeSavedWithoutMetrics()
    {
        var analysis = new Analysis(new User(), _candidate, _terms, [Offer(10), Offer(11)]);
        Assert.Throws<InvalidOperationException>(() => analysis.RecordMetrics(_candidate.Id, _metrics));
        analysis.Complete();
        Assert.False(analysis.Items[0].HasSufficientData);
        Assert.Null(analysis.Items[0].Metrics);
    }

    [Fact]
    public void RejectsRepeatedAndUnrelatedSnapshots()
    {
        var offer = Offer(1);
        Assert.Throws<ArgumentException>(() => new Analysis(new User(), _candidate, _terms, [offer, offer]));
        Assert.Throws<ArgumentException>(() => new Analysis(new User(), new("Fork", "Kitchen"), _terms, [offer]));
    }

    [Fact]
    public void EnforcesMoneyAndRateBoundaries()
    {
        _ = new SaleTerms(0, 1, 0, 0, 0);
        _ = new SaleTerms(0, 0, 0, 0, 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => Offer(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Offer(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SaleTerms(-1, 0, 0, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SaleTerms(0, 0, -1, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SaleTerms(0, 0, 0, -1, 0));
        foreach (var rate in new[] { -0.01m, 1.01m })
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SaleTerms(0, rate, 0, 0, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SaleTerms(0, 0, 0, 0, rate));
        }
    }

    [Fact]
    public void RequiresBothProviderAndModelForAttributedRecommendations()
    {
        Assert.Throws<ArgumentNullException>(() => new Recommendation("Review", "Provider"));
        Assert.Throws<ArgumentNullException>(() => new Recommendation("Review", model: "Model"));
    }

    [Fact]
    public void IdentityIsUniqueByIssuerAndSubjectWithinUser()
    {
        var user = new User();
        Assert.Equal(user.Id, user.LinkIdentity("issuer", "subject").UserId);
        Assert.Throws<InvalidOperationException>(() => user.LinkIdentity("issuer", "subject"));
        user.LinkIdentity("other", "subject");
        Assert.Equal(2, user.Identities.Count);
    }
}
