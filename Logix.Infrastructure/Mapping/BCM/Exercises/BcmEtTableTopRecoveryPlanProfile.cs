using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtTableTopRecoveryPlanProfile : Profile

    {
        public BcmEtTableTopRecoveryPlanProfile()
        {
            CreateMap<BcmEtTableTopRecoveryPlanDto, BcmEtTableTopRecoveryPlan>().ReverseMap();

            CreateMap<BcmEtTableTopRecoveryPlanAddDto, BcmEtTableTopRecoveryPlan>().ReverseMap();

            CreateMap<BcmEtTableTopRecoveryPlanEditDto, BcmEtTableTopRecoveryPlan>().ReverseMap();


        }

    }


}
