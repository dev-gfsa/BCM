using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaPeriodImpactProfile : Profile //BiaPeriodImpact 
    {
        public BcmBiaPeriodImpactProfile()
        {
            CreateMap<BcmBiaPeriodImpactDto, BcmBiaPeriodImpact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaPeriodImpactAddDto, BcmBiaPeriodImpact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaPeriodImpactEditDto, BcmBiaPeriodImpact>().ReverseMap();
        }
    }
}
