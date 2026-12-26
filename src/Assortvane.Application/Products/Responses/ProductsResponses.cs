namespace Assortvane.Application.Products.Responses;

public record CandidateResponse(Guid Id, string Name, string Category, string Marketplace, string? Asin, string? Ean);

public record OfferResponse(Guid Id, Guid CandidateId, string Title, decimal ListedPrice, DateTimeOffset ObservedAt, string? Seller, Uri? SourceUrl, string? Asin);
