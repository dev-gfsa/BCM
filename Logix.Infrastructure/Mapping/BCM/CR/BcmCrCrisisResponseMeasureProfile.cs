using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrResponseMeasureProfile : Profile //BcmCrResponseMeasure 
    {
        public BcmCrResponseMeasureProfile()
        {
            CreateMap<BcmCrResponseMeasureDto, BcmCrResponseMeasure>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrResponseMeasureAddDto, BcmCrResponseMeasure>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrResponseMeasureEditDto, BcmCrResponseMeasure>().ReverseMap();
        }
    }
}

