using System.ComponentModel.DataAnnotations;
using Assortvane.Application;
using Assortvane.Application.Analyses.Commands;
using Assortvane.Application.Analyses.Queries;
using Assortvane.Application.Analyses.Requests;
using Assortvane.Application.Analyses.Responses;
using Assortvane.Application.Contracts;
using Assortvane.Application.Products.Queries;
using Assortvane.Application.Products.Responses;
using Assortvane.Domain.Analyses;
using Assortvane.Domain.Identity;
using Assortvane.Domain.Products;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Assortvane.Application.Tests;

public class ApplicationWorkflows
{
    private readonly ProductCandidate candidate = new("Bottle", "Kitchen", asin: "B123", ean: "123");
    private readonly User owner = new();
    private readonly TestRepository repository = new();

    [Fact]
    public async Task CatalogQueriesReturnCandidateAndOfferDetails()
    {
        var offer = Offer(100);
        using var services = BuildServices(owner, [offer]);
        var sender = services.GetRequiredService<ISender>();
        var mapper = services.GetRequiredService<IMapper>();

        mapper.ConfigurationProvider.AssertConfigurationIsValid();
        var result = Assert.Single(await sender.Send(new ListCandidates()));
        Assert.Equal(new CandidateResponse(candidate.Id, "Bottle", "Kitchen", "Amazon", "B123", "123"),
            mapper.Map<CandidateResponse>(result));
        var offerResult = Assert.Single(await sender.Send(new GetOffers(candidate.Id)));
        Assert.Equal(new OfferResponse(offer.Id, candidate.Id, offer.Title, 100, offer.ObservedAt,
            offer.Seller, offer.SourceUrl, offer.Asin), mapper.Map<OfferResponse>(offerResult));
        Assert.Empty(await sender.Send(new GetOffers(Guid.NewGuid())));
    }

    [Theory]
    [InlineData(3, 100, 110, 55)]
    [InlineData(4, 125, 130, 75)]
    public async Task SavedReportPreservesReviewedOffersAndCalculations(
        int offerCount, int expectedMedian, int expectedAverage, int expectedMargin)
    {
        MarketOfferSnapshot[] offers = [Offer(150), Offer(100), Offer(80), Offer(190)];
        var reviewed = offers.Take(offerCount).ToArray();
        using var services = BuildServices(owner, offers);
        var sender = services.GetRequiredService<ISender>();
        var mapper = services.GetRequiredService<IMapper>();
        var input = Input(reviewed);
        var request = new CreateAnalysisRequest([new(input.CandidateId, input.UnitCost, input.CommissionRate,
            input.LogisticsCost, input.OtherCosts, input.TargetMargin, input.OfferIds)]);

        var id = await sender.Send(mapper.Map<CreateAnalysis>(request));
        var report = Assert.Single(await sender.Send(new GetAnalyses(id)));
        var item = Assert.Single(mapper.Map<ReportResponse>(report).Items);

        Assert.Equal(id, report.Id);
        Assert.True(item.HasSufficientData);
        Assert.Equal(0.25m, item.Terms.TargetMargin);
        Assert.Equal(reviewed.Select(offer => offer.Id), item.ConfirmedOffers.Select(offer => offer.Id));
        Assert.Equal(new AnalysisMetrics(80, offerCount == 3 ? 150 : 190, expectedAverage, expectedMedian,
            expectedMargin, (decimal)expectedMargin / expectedMedian), item.Metrics);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task FewerThanThreeConfirmedOffersReportInsufficientData(int count)
    {
        MarketOfferSnapshot[] offers = [Offer(90), Offer(100), Offer(110)];
        using var services = BuildServices(owner, offers);
        var sender = services.GetRequiredService<ISender>();

        var id = await sender.Send(new CreateAnalysis([Input(offers.Take(count).ToArray())]));
        var report = Assert.Single(await sender.Send(new GetAnalyses(id)));
        var item = Assert.Single(report.Items);

        Assert.False(item.HasSufficientData);
        Assert.Null(item.Metrics);
        Assert.Equal(count, item.ConfirmedOffers.Count);
    }

    [Fact]
    public async Task InvalidInputsAreRejectedBeforeSaving()
    {
        var offer = Offer(100);
        var otherCandidate = new ProductCandidate("Mug", "Kitchen");
        var otherOffer = new MarketOfferSnapshot(otherCandidate, "Mug", 20, DateTimeOffset.UnixEpoch);
        using var services = BuildServices(owner, [offer, otherOffer]);
        var sender = services.GetRequiredService<ISender>();
        var input = Input([offer]);

        CreateAnalysis[] invalidCommands =
        [
            new([]),
            new([input, input]),
            new([input with { CandidateId = Guid.NewGuid() }]),
            new([input with { OfferIds = [Guid.NewGuid()] }]),
            new([input with { OfferIds = [offer.Id, offer.Id] }]),
            new([input with { OfferIds = [otherOffer.Id] }]),
            new([input with { UnitCost = -1 }]),
            new([input with { CommissionRate = 1.01m }]),
            new([input with { TargetMargin = -0.01m }])
        ];

        foreach (var command in invalidCommands)
            await Assert.ThrowsAsync<ValidationException>(() => sender.Send(command));

        Assert.Empty(repository.Saved);
    }

    [Fact]
    public async Task AnalysisReadsAndWritesUseTheResolvedUser()
    {
        using var ownerServices = BuildServices(owner, []);
        var ownerSender = ownerServices.GetRequiredService<ISender>();
        var id = await ownerSender.Send(new CreateAnalysis([Input([])]));
        var anotherUser = new User();
        using var anotherServices = BuildServices(anotherUser, []);
        var anotherSender = anotherServices.GetRequiredService<ISender>();
        var anotherId = await anotherSender.Send(new CreateAnalysis([Input([])]));

        Assert.Equal(owner.Id, repository.Saved.Single(report => report.Id == id).UserId);
        Assert.Equal(anotherUser.Id, repository.Saved.Single(report => report.Id == anotherId).UserId);
        Assert.Equal(id, Assert.Single(await ownerSender.Send(new GetAnalyses())).Id);
        Assert.Equal(anotherId, Assert.Single(await anotherSender.Send(new GetAnalyses())).Id);
        Assert.Empty(await anotherSender.Send(new GetAnalyses(id)));
    }

    private ServiceProvider BuildServices(User user, MarketOfferSnapshot[] offers) =>
        new ServiceCollection()
            .AddSingleton<IProductCatalog>(new TestCatalog(candidate, offers))
            .AddSingleton<ICurrentUser>(new CurrentUser(user))
            .AddSingleton<IAnalysisRepository>(repository)
            .AddLogging()
            .AddApplication()
            .BuildServiceProvider();

    private MarketOfferSnapshot Offer(decimal price) =>
        new(candidate, "Bottle listing", price, DateTimeOffset.UnixEpoch, "Seller",
            new Uri("https://example.com/listing"), "B123");

    private ItemInput Input(MarketOfferSnapshot[] offers) =>
        new(candidate.Id, 15, 0.20m, 7, 3, 0.25m, offers.Select(offer => offer.Id).ToArray());

    private class TestCatalog(ProductCandidate candidate, MarketOfferSnapshot[] offers) : IProductCatalog
    {
        public Task<List<ProductCandidate>> ListAsync(CancellationToken ct) =>
            Task.FromResult<List<ProductCandidate>>([candidate]);

        public Task<List<MarketOfferSnapshot>> OffersAsync(Guid candidateId, CancellationToken ct) =>
            Task.FromResult(offers.Where(offer => offer.CandidateId == candidateId).ToList());
    }

    private class CurrentUser(User user) : ICurrentUser
    {
        public Task<User> ResolveAsync(CancellationToken ct) => Task.FromResult(user);
    }

    private class TestRepository : IAnalysisRepository
    {
        public List<Analysis> Saved { get; } = [];

        public Task SaveAsync(Analysis analysis, CancellationToken ct)
        {
            Saved.Add(analysis);
            return Task.CompletedTask;
        }

        public Task<List<Analysis>> ReadAsync(Guid userId, Guid? analysisId, CancellationToken ct) =>
            Task.FromResult(Saved.Where(analysis => analysis.UserId == userId &&
                (analysisId is null || analysis.Id == analysisId)).ToList());
    }
}
