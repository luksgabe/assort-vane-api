using Assortvane.Application.Products.Queries;

namespace Assortvane.Application.Analyses.Queries;

public record ReportResult(Guid Id, DateTimeOffset CreatedAt, IReadOnlyList<ItemResult> Items, Recommendation? FinalRecommendation);

public record ItemResult(Guid CandidateId, string CandidateName, SaleTerms Terms, IReadOnlyList<OfferResult> ConfirmedOffers, bool HasSufficientData, AnalysisMetrics? Metrics);
