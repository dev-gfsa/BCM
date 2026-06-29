using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrPlanMapProfile : Profile //BcmCrPlanMap 
    {
        public BcmCrPlanMapProfile()
        {
            CreateMap<BcmCrPlanMapDto, BcmCrPlanMap>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrPlanMapAddDto, BcmCrPlanMap>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrPlanMapEditDto, BcmCrPlanMap>().ReverseMap();
        }
    }
}

