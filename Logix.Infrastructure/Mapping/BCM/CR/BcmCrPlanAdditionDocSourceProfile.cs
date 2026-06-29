using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrPlanAdditionDocSourceProfile : Profile //BcmCrPlanAdditionDocSource 
    {
        public BcmCrPlanAdditionDocSourceProfile()
        {
            CreateMap<BcmCrPlanAdditionDocSourceDto, BcmCrPlanAdditionDocSource>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrPlanAdditionDocSourceAddDto, BcmCrPlanAdditionDocSource>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrPlanAdditionDocSourceEditDto, BcmCrPlanAdditionDocSource>().ReverseMap();
        }
    }
}

