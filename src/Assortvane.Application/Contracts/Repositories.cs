namespace Assortvane.Application.Contracts;

public interface IProductCatalog
{
    Task<List<ProductCandidate>> ListAsync(CancellationToken ct);
    Task<List<MarketOfferSnapshot>> OffersAsync(Guid candidateId, CancellationToken ct);
}

public interface IAnalysisRepository
{
    Task SaveAsync(Analysis analysis, CancellationToken ct);
    Task<List<Analysis>> ReadAsync(Guid userId, Guid? analysisId, CancellationToken ct);
}

public interface ICurrentUser
{
    Task<User> ResolveAsync(CancellationToken ct);
}

public interface IUserDirectory
{
    Task<User> ResolveAsync(string issuer, string subject, CancellationToken ct);
}
