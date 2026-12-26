using Assortvane.Application.Analyses.Commands;
using Assortvane.Application.Analyses.Queries;
using Assortvane.Application.Analyses.Requests;
using Assortvane.Application.Analyses.Responses;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assortvane.Api.Controllers;

[ApiController]
[Route("analyses")]
[Authorize(Policy = "Reports")]
public class AnalysisController(ISender sender, IMapper mapper) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReportCreated>> CreateAsync(
        [FromBody] CreateAnalysisRequest request, CancellationToken ct)
    {
        var id = await sender.Send(mapper.Map<CreateAnalysis>(request), ct);
        return Created($"/analyses/{id}", new ReportCreated(id));
    }

    [HttpGet]
    public async Task<ReportResponse[]> ListAsync(CancellationToken ct) =>
        mapper.Map<ReportResponse[]>(await sender.Send(new GetAnalyses(), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReportResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var report = (await sender.Send(new GetAnalyses(id), ct)).SingleOrDefault();
        return report == null ? Problem(statusCode: 404) : Ok(mapper.Map<ReportResponse>(report));
    }
}
