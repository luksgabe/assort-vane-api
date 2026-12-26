using System.ComponentModel.DataAnnotations;

namespace Assortvane.Application.Analyses.Commands.Validations;

internal record ReviewedItem(ProductCandidate Candidate, SaleTerms Terms, MarketOfferSnapshot[] Offers);

internal static class AnalysisValidation
{
    public static async Task<List<ReviewedItem>> ReviewAsync(CreateAnalysis command,
        IProductCatalog catalog, CancellationToken ct)
    {
        var items = command.Items;
        if (items is not { Count: >= 1 and <= 3 } || items.Any(i => i is null) ||
            items.DistinctBy(i => i.CandidateId).Count() != items.Count)
            throw new ValidationException("Select one to three distinct candidates.");

        var candidates = await catalog.ListAsync(ct);
        var reviewed = new List<ReviewedItem>();
        foreach (var input in items)
        {
            var candidate = candidates.SingleOrDefault(p => p.Id == input.CandidateId)
                ?? throw new ValidationException("Unknown candidate.");
            var terms = ValidateTerms(input);
            var offers = await catalog.OffersAsync(candidate.Id, ct);
            var selected = offers.Where(o => o.CandidateId == candidate.Id &&
                input.OfferIds.Contains(o.Id)).ToArray();
            if (selected.Length != input.OfferIds.Count)
                throw new ValidationException("Select distinct offers belonging to this candidate.");

            reviewed.Add(new(candidate, terms, selected));
        }

        return reviewed;
    }

    private static SaleTerms ValidateTerms(ItemInput item)
    {
        if (item.OfferIds is null || item.UnitCost < 0 || item.OtherCosts < 0 ||
            item.LogisticsCost < 0 || item.CommissionRate is < 0 or > 1 || item.TargetMargin is < 0 or > 1)
            throw new ValidationException("Provide offer IDs, nonnegative costs and rates between zero and one.");

        return new(item.UnitCost, item.CommissionRate, item.LogisticsCost, item.OtherCosts, item.TargetMargin);
    }
}
