using Assortvane.Application.Products.Queries;

namespace Assortvane.Application.Analyses.Queries;

public record GetAnalyses(Guid? Id = null) : IRequest<IReadOnlyList<ReportResult>>;

public class GetAnalysesHandler(ICurrentUser current, IAnalysisRepository reports)
    : IRequestHandler<GetAnalyses, IReadOnlyList<ReportResult>>
{
    public async Task<IReadOnlyList<ReportResult>> Handle(GetAnalyses request, CancellationToken ct)
    {
        var user = await current.ResolveAsync(ct);
        var analyses = await reports.ReadAsync(user.Id, request.Id, ct);
        return analyses.Select(a => new ReportResult(a.Id, a.CreatedAt,
            a.Items.Select(Project).ToArray(), a.FinalRecommendation)).ToArray();
    }

    private static ItemResult Project(AnalysisItem item) =>
        new(item.CandidateId, item.CandidateName, item.Terms,
            item.ConfirmedOffers.Select(GetOffersHandler.Project).ToArray(),
            item.HasSufficientData, item.Metrics);
}
