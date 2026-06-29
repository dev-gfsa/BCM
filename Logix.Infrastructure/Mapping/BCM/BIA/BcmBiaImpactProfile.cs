using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaImpactProfile : Profile //BiaImpact 
    {
        public BcmBiaImpactProfile()
        {
            CreateMap<BcmBiaImpactDto, BcmBiaImpact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaImpactAddDto, BcmBiaImpact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaImpactEditDto, BcmBiaImpact>().ReverseMap();
        }
    }
}
