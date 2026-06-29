using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpRelatedPlanProfile : Profile
    {
        public BcmItdrpRelatedPlanProfile()
        {
            CreateMap<BcmItdrpRelatedPlanDto, BcmItdrpRelatedPlan>().ReverseMap();
            CreateMap<BcmItdrpRelatedPlanEditDto, BcmItdrpRelatedPlan>().ReverseMap();
            CreateMap<BcmItdrpRelatedPlanEditDto, BcmItdrpRelatedPlanDto>().ReverseMap();
        }
    }
}
