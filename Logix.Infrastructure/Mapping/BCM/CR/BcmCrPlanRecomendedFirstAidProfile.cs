using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrPlanRecomendedFirstAidProfile : Profile //BcmCrPlanRecomendedFirstAid 
    {
        public BcmCrPlanRecomendedFirstAidProfile()
        {
            CreateMap<BcmCrPlanRecomendedFirstAidDto, BcmCrPlanRecomendedFirstAid>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrPlanRecomendedFirstAidAddDto, BcmCrPlanRecomendedFirstAid>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrPlanRecomendedFirstAidEditDto, BcmCrPlanRecomendedFirstAid>().ReverseMap();
        }
    }
}
