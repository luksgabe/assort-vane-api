using Assortvane.Application.Products.Queries;
using Assortvane.Application.Products.Responses;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Assortvane.Api.Controllers;

[ApiController]
[Route("candidates")]
public class ProductController(ISender sender, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<CandidateResponse[]> ListAsync(CancellationToken ct) =>
        mapper.Map<CandidateResponse[]>(await sender.Send(new ListCandidates(), ct));

    [HttpGet("{candidateId:guid}/offers")]
    public async Task<OfferResponse[]> OffersAsync(Guid candidateId, CancellationToken ct) =>
        mapper.Map<OfferResponse[]>(await sender.Send(new GetOffers(candidateId), ct));
}
