namespace Assortvane.Application.Products.Queries;

public record GetOffers(Guid CandidateId) : IRequest<IReadOnlyList<OfferResult>>;

public class GetOffersHandler(IProductCatalog catalog)
    : IRequestHandler<GetOffers, IReadOnlyList<OfferResult>>
{
    public async Task<IReadOnlyList<OfferResult>> Handle(GetOffers request, CancellationToken ct) =>
        (await catalog.OffersAsync(request.CandidateId, ct)).Select(Project).ToArray();

    internal static OfferResult Project(MarketOfferSnapshot offer) =>
        new(offer.Id, offer.CandidateId, offer.Title, offer.ListedPrice, offer.ObservedAt,
            offer.Seller, offer.SourceUrl, offer.Asin);
}
