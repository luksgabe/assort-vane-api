namespace Assortvane.Application.Products.Queries;

public record CandidateResult(Guid Id, string Name, string Category, string Marketplace, string? Asin, string? Ean);

public record OfferResult(Guid Id, Guid CandidateId, string Title, decimal ListedPrice, DateTimeOffset ObservedAt, string? Seller, Uri? SourceUrl, string? Asin);
