namespace Assortvane.Application.Products.Queries;

public record ListCandidates : IRequest<IReadOnlyList<CandidateResult>>;

public class ListCandidatesHandler(IProductCatalog catalog)
    : IRequestHandler<ListCandidates, IReadOnlyList<CandidateResult>>
{
    public async Task<IReadOnlyList<CandidateResult>> Handle(ListCandidates request, CancellationToken ct) =>
        (await catalog.ListAsync(ct)).Select(p => new CandidateResult(
            p.Id, p.Name, p.Category, p.Marketplace, p.Asin, p.Ean)).ToArray();
}
