namespace Assortvane.Application.Analyses.Requests;

public record CreateAnalysisRequest(IReadOnlyList<AnalysisItemRequest> Items);

public record AnalysisItemRequest(Guid CandidateId, decimal UnitCost, decimal CommissionRate,
    decimal LogisticsCost, decimal OtherCosts, decimal TargetMargin, IReadOnlyList<Guid> OfferIds);
