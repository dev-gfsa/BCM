using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaImpactPeriodProfile : Profile //BiaImpactPeriod 
    {
        public BcmBiaImpactPeriodProfile()
        {
            CreateMap<BcmBiaImpactPeriodDto, BcmBiaImpactPeriod>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaImpactPeriodAddDto, BcmBiaImpactPeriod>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaImpactPeriodEditDto, BcmBiaImpactPeriod>().ReverseMap();
        }
    }
}
