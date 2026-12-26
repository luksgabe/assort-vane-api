namespace Assortvane.Infra.Persistence;

public class ProductCatalog(AssortvaneDbContext db) : IProductCatalog
{
    public Task<List<ProductCandidate>> ListAsync(CancellationToken ct) =>
        db.Candidates.OrderBy(p => p.Name).ThenBy(p => p.Id).ToListAsync(ct);

    public Task<List<MarketOfferSnapshot>> OffersAsync(Guid candidateId, CancellationToken ct) =>
        db.Offers.Where(o => o.CandidateId == candidateId)
            .OrderByDescending(o => o.ObservedAt).ThenBy(o => o.Id).ToListAsync(ct);
}
