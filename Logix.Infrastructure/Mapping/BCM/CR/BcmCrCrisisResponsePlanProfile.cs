using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrCrisisResponsePlanProfile : Profile //BcmCrCrisisResponsePlan 
    {
        public BcmCrCrisisResponsePlanProfile()
        {
            CreateMap<BcmCrCrisisResponsePlanDto, BcmCrCrisisResponsePlan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrCrisisResponsePlanAddDto, BcmCrCrisisResponsePlan>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrCrisisResponsePlanEditDto, BcmCrCrisisResponsePlan>().ReverseMap();
        }
    }
}
