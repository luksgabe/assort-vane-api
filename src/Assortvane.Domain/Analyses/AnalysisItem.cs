using Assortvane.Domain.Common;
using Assortvane.Domain.Products;

namespace Assortvane.Domain.Analyses;

public class AnalysisItem : Entity<Guid>
{
    private AnalysisItem() : base(Guid.Empty) { }

    internal AnalysisItem(Guid analysisId, ProductCandidate candidate, SaleTerms terms,
        IEnumerable<MarketOfferSnapshot> confirmedOffers) : base(Guid.NewGuid())
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(terms);
        ArgumentNullException.ThrowIfNull(confirmedOffers);

        var offers = confirmedOffers.ToList();
        if (offers.Any(offer => offer == null || offer.CandidateId != candidate.Id))
            throw new ArgumentException("Each offer must belong to the candidate.", nameof(confirmedOffers));
        if (offers.DistinctBy(offer => offer.Id).Count() != offers.Count)
            throw new ArgumentException("Each snapshot can be selected only once.", nameof(confirmedOffers));

        AnalysisId = analysisId;
        CandidateId = candidate.Id;
        CandidateName = candidate.Name;
        Terms = terms;
        _confirmedOffers = offers;
    }

    public Guid AnalysisId { get; private set; }
    public Guid CandidateId { get; private set; }
    public string CandidateName { get; private set; } = null!;
    public SaleTerms Terms { get; private set; } = null!;
    private readonly List<MarketOfferSnapshot> _confirmedOffers = [];
    public IReadOnlyList<MarketOfferSnapshot> ConfirmedOffers => _confirmedOffers.AsReadOnly();
    public bool HasSufficientData => ConfirmedOffers.Count >= 3;
    public AnalysisMetrics? Metrics { get; private set; }

    internal void RecordMetrics(AnalysisMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        if (!HasSufficientData)
            throw new InvalidOperationException("At least three confirmed offers are required.");

        Metrics = metrics;
    }
}
