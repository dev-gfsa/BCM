using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmActionPlanDetailProfile : Profile
    {
        public BcmCmActionPlanDetailProfile()
        {
            CreateMap<BcmCmActionPlanDetailDto, BcmCmActionPlanDetail>().ReverseMap();
            CreateMap<ActionPlanDetailAddDto, BcmCmActionPlanDetail>().ReverseMap();
            CreateMap<BcmCmActionPlanDetailAddDto, BcmCmActionPlanDetail>().ReverseMap();
            CreateMap<BcmCmActionPlanDetailEditDto, BcmCmActionPlanDetail>().ReverseMap();
        }
    }
}
