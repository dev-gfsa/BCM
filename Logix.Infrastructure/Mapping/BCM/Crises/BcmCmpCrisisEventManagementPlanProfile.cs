using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCrisisEventManagementPlanProfile : Profile

    {
        public BcmCmpCrisisEventManagementPlanProfile()
        {
            CreateMap<BcmCmpCrisisEventManagementPlanAddDto, BcmCmpCrisisEventManagementPlan>().ReverseMap();

            CreateMap<BcmCmpCrisisEventManagementPlanEditDto, BcmCmpCrisisEventManagementPlan>().ReverseMap();

            CreateMap<BcmCmpCrisisEventManagementPlanDto, BcmCmpCrisisEventManagementPlan>().ReverseMap();


        }

    }


}
