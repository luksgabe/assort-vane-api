using AutoMapper;
using Assortvane.Application.Products.Queries;
using Assortvane.Application.Products.Responses;

namespace Assortvane.Application.Products.Maps;

public class ProductsProfile : Profile
{
    public ProductsProfile()
    {
        CreateMap<CandidateResult, CandidateResponse>();
        CreateMap<OfferResult, OfferResponse>();
    }
}
