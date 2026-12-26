using Assortvane.Application.Analyses.Commands.Validations;

namespace Assortvane.Application.Analyses.Commands;

public class CreateAnalysisHandler(IProductCatalog catalog, ICurrentUser current, IAnalysisRepository reports)
    : IRequestHandler<CreateAnalysis, Guid>
{
    public async Task<Guid> Handle(CreateAnalysis request, CancellationToken ct)
    {
        var reviewed = await AnalysisValidation.ReviewAsync(request, catalog, ct);
        var owner = await current.ResolveAsync(ct);
        var first = reviewed[0];
        var analysis = new Analysis(owner, first.Candidate, first.Terms, first.Offers);
        foreach (var item in reviewed.Skip(1))
            analysis.AddItem(item.Candidate, item.Terms, item.Offers);

        foreach (var item in analysis.Items.Where(i => i.HasSufficientData))
            analysis.RecordMetrics(item.CandidateId, MarginCalculator.Calculate(item));

        analysis.Complete();
        await reports.SaveAsync(analysis, ct);
        return analysis.Id;
    }
}
