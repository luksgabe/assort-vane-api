using Assortvane.Domain.Common;

namespace Assortvane.Domain.Products;

public class MarketOfferSnapshot : Entity<Guid>
{
    private MarketOfferSnapshot() : base(Guid.Empty) { }

    public MarketOfferSnapshot(ProductCandidate candidate, string title, decimal listedPrice,
        DateTimeOffset observedAt, string? seller = null, Uri? sourceUrl = null,
        string? asin = null) : base(Guid.NewGuid())
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(listedPrice);
        ArgumentOutOfRangeException.ThrowIfEqual(observedAt, default(DateTimeOffset));
        if (sourceUrl != null && (!sourceUrl.IsAbsoluteUri || sourceUrl.Scheme is not ("http" or "https")))
            throw new ArgumentException("Expected an absolute HTTP or HTTPS URL.", nameof(sourceUrl));

        CandidateId = candidate.Id;
        Title = title.Trim();
        ListedPrice = listedPrice;
        ObservedAt = observedAt.ToUniversalTime();
        Seller = seller?.Trim();
        SourceUrl = sourceUrl;
        Asin = asin?.Trim();
    }

    public Guid CandidateId { get; private set; }
    public string Title { get; private set; } = null!;
    public decimal ListedPrice { get; private set; }
    public DateTimeOffset ObservedAt { get; private set; }
    public string? Seller { get; private set; }
    public Uri? SourceUrl { get; private set; }
    public string? Asin { get; private set; }
}
