using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;


namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpRelatedCrisesResponsePlanProfile : Profile

    {
        public BcmCmpRelatedCrisesResponsePlanProfile()
        {
            CreateMap<BcmCmpRelatedCrisesResponsePlanDto, BcmCmpRelatedCrisesResponsePlan>().ReverseMap();

            CreateMap<BcmCmpRelatedCrisesResponsePlanAddDto, BcmCmpRelatedCrisesResponsePlan>().ReverseMap();

            CreateMap<BcmCmpRelatedCrisesResponsePlanEditDto, BcmCmpRelatedCrisesResponsePlan>().ReverseMap();


        }

    }


}
