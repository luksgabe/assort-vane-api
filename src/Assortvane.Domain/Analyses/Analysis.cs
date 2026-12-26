using Assortvane.Domain.Common;
using Assortvane.Domain.Identity;
using Assortvane.Domain.Products;

namespace Assortvane.Domain.Analyses;

public class Analysis : Entity<Guid>
{
    private Analysis() : base(Guid.Empty) { }

    private readonly List<AnalysisItem> _items = [];

    public Analysis(User owner, ProductCandidate candidate, SaleTerms terms,
        IEnumerable<MarketOfferSnapshot> confirmedOffers) : base(Guid.NewGuid())
    {
        ArgumentNullException.ThrowIfNull(owner);
        UserId = owner.Id;
        CreatedAt = DateTimeOffset.UtcNow;
        AddItem(candidate, terms, confirmedOffers);
    }

    public Guid UserId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyList<AnalysisItem> Items => _items.AsReadOnly();
    public Recommendation? FinalRecommendation { get; private set; }
    public bool IsCompleted { get; private set; }

    public void AddItem(ProductCandidate candidate, SaleTerms terms,
        IEnumerable<MarketOfferSnapshot> confirmedOffers)
    {
        EnsureEditable();
        ArgumentNullException.ThrowIfNull(candidate);
        if (_items.Count >= 3)
            throw new InvalidOperationException("An analysis supports up to three candidates.");
        if (_items.Any(item => item.CandidateId == candidate.Id))
            throw new InvalidOperationException("This candidate is already included.");

        _items.Add(new AnalysisItem(Id, candidate, terms, confirmedOffers));
    }

    public void RemoveItem(Guid candidateId)
    {
        EnsureEditable();
        if (_items.Count == 1)
            throw new InvalidOperationException("An analysis requires at least one candidate.");

        _items.Remove(FindItem(candidateId));
    }

    public void RecordMetrics(Guid candidateId, AnalysisMetrics metrics)
    {
        EnsureEditable();
        FindItem(candidateId).RecordMetrics(metrics);
    }

    public void Complete(Recommendation? recommendation = null)
    {
        EnsureEditable();
        if (_items.Any(item => item.HasSufficientData && item.Metrics == null))
            throw new InvalidOperationException("Record metrics for all eligible candidates first.");

        FinalRecommendation = recommendation;
        IsCompleted = true;
    }

    private AnalysisItem FindItem(Guid candidateId) =>
        _items.SingleOrDefault(item => item.CandidateId == candidateId)
        ?? throw new ArgumentException("Candidate is absent from this analysis.", nameof(candidateId));

    private void EnsureEditable()
    {
        if (IsCompleted)
            throw new InvalidOperationException("Completed analyses cannot be changed.");
    }
}
