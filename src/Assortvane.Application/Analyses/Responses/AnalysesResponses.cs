using Assortvane.Application.Products.Responses;

namespace Assortvane.Application.Analyses.Responses;

public record ReportResponse(Guid Id, DateTimeOffset CreatedAt, IReadOnlyList<ItemResponse> Items, Recommendation? FinalRecommendation);

public record ItemResponse(Guid CandidateId, string CandidateName, SaleTerms Terms, IReadOnlyList<OfferResponse> ConfirmedOffers, bool HasSufficientData, AnalysisMetrics? Metrics);
