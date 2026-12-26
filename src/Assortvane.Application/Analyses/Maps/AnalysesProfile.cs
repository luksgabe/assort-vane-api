using AutoMapper;
using Assortvane.Application.Analyses.Queries;
using Assortvane.Application.Analyses.Responses;
using Assortvane.Application.Analyses.Requests;
using Assortvane.Application.Analyses.Commands;

namespace Assortvane.Application.Analyses.Maps;

public class AnalysesProfile : Profile
{
    public AnalysesProfile()
    {
        CreateMap<ReportResult, ReportResponse>();
        CreateMap<ItemResult, ItemResponse>();
        CreateMap<AnalysisItemRequest, ItemInput>();
        CreateMap<CreateAnalysisRequest, CreateAnalysis>();
    }
}
