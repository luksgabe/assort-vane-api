namespace Assortvane.Application.Analyses.Commands;

public record CreateAnalysis(IReadOnlyList<ItemInput> Items) : IRequest<Guid>;

public record ItemInput(Guid CandidateId, decimal UnitCost, decimal CommissionRate,
    decimal LogisticsCost, decimal OtherCosts, decimal TargetMargin, IReadOnlyList<Guid> OfferIds);
