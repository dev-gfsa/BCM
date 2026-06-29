using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpRelatedComuncationPlanProfile : Profile

    {
        public BcmCmpRelatedComuncationPlanProfile()
        {
            CreateMap<BcmCmpRelatedComuncationPlanDto, BcmCmpRelatedComuncationPlan>().ReverseMap();

            CreateMap<BcmCmpRelatedComuncationPlanAddDto, BcmCmpRelatedComuncationPlan>().ReverseMap();

            CreateMap<BcmCmpRelatedComuncationPlanEditDto, BcmCmpRelatedComuncationPlan>().ReverseMap();


        }

    }


}
