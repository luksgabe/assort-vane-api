namespace Assortvane.Domain.Analyses;

public record AnalysisMetrics
{
    public AnalysisMetrics(decimal minimumPrice, decimal maximumPrice, decimal averagePrice,
        decimal medianPrice, decimal contributionMargin, decimal contributionMarginRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumPrice);
        ArgumentOutOfRangeException.ThrowIfLessThan(maximumPrice, minimumPrice);
        ArgumentOutOfRangeException.ThrowIfLessThan(averagePrice, minimumPrice);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(averagePrice, maximumPrice);
        ArgumentOutOfRangeException.ThrowIfLessThan(medianPrice, minimumPrice);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(medianPrice, maximumPrice);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(contributionMarginRate, 1m);

        MinimumPrice = minimumPrice;
        MaximumPrice = maximumPrice;
        AveragePrice = averagePrice;
        MedianPrice = medianPrice;
        ContributionMargin = contributionMargin;
        ContributionMarginRate = contributionMarginRate;
    }

    public decimal MinimumPrice { get; }
    public decimal MaximumPrice { get; }
    public decimal AveragePrice { get; }
    public decimal MedianPrice { get; }
    public decimal ContributionMargin { get; }
    public decimal ContributionMarginRate { get; }
}
