namespace Assortvane.Domain.Analyses;

public record SaleTerms
{
    public SaleTerms(decimal unitCost, decimal commissionRate, decimal logisticsCost,
        decimal otherCosts, decimal targetMargin)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(unitCost);
        ArgumentOutOfRangeException.ThrowIfNegative(logisticsCost);
        ArgumentOutOfRangeException.ThrowIfNegative(otherCosts);
        ArgumentOutOfRangeException.ThrowIfNegative(commissionRate);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(commissionRate, 1m);
        ArgumentOutOfRangeException.ThrowIfNegative(targetMargin);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(targetMargin, 1m);

        UnitCost = unitCost;
        CommissionRate = commissionRate;
        LogisticsCost = logisticsCost;
        OtherCosts = otherCosts;
        TargetMargin = targetMargin;
    }

    public decimal UnitCost { get; }
    public decimal CommissionRate { get; }
    public decimal LogisticsCost { get; }
    public decimal OtherCosts { get; }
    public decimal TargetMargin { get; }
}
