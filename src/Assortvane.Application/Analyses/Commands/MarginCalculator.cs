using System.ComponentModel.DataAnnotations;

namespace Assortvane.Application.Analyses.Commands;

internal static class MarginCalculator
{
    public static AnalysisMetrics Calculate(AnalysisItem item)
    {
        try
        {
            var prices = item.ConfirmedOffers.Select(o => o.ListedPrice).Order().ToArray();
            var middle = prices.Length / 2;
            var median = prices.Length % 2 == 1 ? prices[middle] : (prices[middle - 1] + prices[middle]) / 2m;
            var terms = item.Terms;
            var margin = median * (1m - terms.CommissionRate) - terms.UnitCost
                - terms.LogisticsCost - terms.OtherCosts;
            return new(prices[0], prices[^1], prices.Average(), median, margin, margin / median);
        }
        catch (OverflowException)
        {
            throw new ValidationException("Amounts exceed the supported decimal range.");
        }
    }
}
