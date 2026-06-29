using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpRecoverPlanProfile : Profile //BcmFrpRecoverPlan 
    {
        public BcmFrpRecoverPlanProfile()
        {
            CreateMap<BcmFrpRecoverPlanDto, BcmFrpRecoverPlan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpRecoverPlanAddDto, BcmFrpRecoverPlan>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpRecoverPlanEditDto, BcmFrpRecoverPlan>().ReverseMap();
        }
    }
}

