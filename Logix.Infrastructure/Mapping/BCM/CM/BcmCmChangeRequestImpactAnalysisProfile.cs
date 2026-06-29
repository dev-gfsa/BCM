using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmChangeRequestImpactAnalysisProfile : Profile
    {
        public BcmCmChangeRequestImpactAnalysisProfile()
        {
            CreateMap<BcmCmChangeRequestImpactAnalysisDto, BcmCmChangeRequestImpactAnalysis>().ReverseMap();
            CreateMap<BcmCmChangeRequestImpactAnalysisAddDto, BcmCmChangeRequestImpactAnalysis>().ReverseMap();
            CreateMap<BcmCmChangeRequestImpactAnalysisEditDto, BcmCmChangeRequestImpactAnalysis>().ReverseMap();
        }
    }
}
