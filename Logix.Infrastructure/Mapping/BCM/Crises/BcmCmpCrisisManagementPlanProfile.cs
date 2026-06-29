using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCrisisManagementPlanProfile : Profile

    {
        public BcmCmpCrisisManagementPlanProfile()
        {
            CreateMap<BcmCmpCrisisManagementPlanAddDto, BcmCmpCrisisManagementPlan>().ReverseMap();

            CreateMap<BcmCmpCrisisManagementPlanEditDto, BcmCmpCrisisManagementPlan>().ReverseMap();

            CreateMap<BcmCmpCrisisManagementPlanDto, BcmCmpCrisisManagementPlan>().ReverseMap();


        }

    }


}
