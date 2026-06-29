using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpPlanProfile : Profile
    {
        public BcmItdrpPlanProfile()
        {
            CreateMap<BcmItdrpPlanDto, BcmItdrpPlan>().ReverseMap();
            CreateMap<BcmItdrpPlanEditDto, BcmItdrpPlan>().ReverseMap();
            CreateMap<BcmItdrpPlanEditDto, BcmItdrpPlanDto>().ReverseMap();
        }
    }
}
