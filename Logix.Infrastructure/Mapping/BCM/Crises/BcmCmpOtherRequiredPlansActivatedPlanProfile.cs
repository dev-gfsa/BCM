using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpOtherRequiredPlansActivatedPlanProfile : Profile

    {
        public BcmCmpOtherRequiredPlansActivatedPlanProfile()
        {
            CreateMap<BcmCmpOtherRequiredPlansActivatedPlanDto, BcmCmpOtherRequiredPlansActivatedPlan>().ReverseMap();

            CreateMap<BcmCmpOtherRequiredPlansActivatedPlanEditDto, BcmCmpOtherRequiredPlansActivatedPlan>().ReverseMap();

            CreateMap<BcmCmpOtherRequiredPlansActivatedPlanAddDto, BcmCmpOtherRequiredPlansActivatedPlan>().ReverseMap();


        }

    }


}
