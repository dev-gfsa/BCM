using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaResourcesRequiredProfile : Profile //BiaResourcesRequired 
    {
        public BcmBiaResourcesRequiredProfile()
        {
            CreateMap<BcmBiaResourcesRequiredDto, BcmBiaResourcesRequired>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaResourcesRequiredAddDto, BcmBiaResourcesRequired>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaResourcesRequiredEditDto, BcmBiaResourcesRequired>().ReverseMap();
        }
    }
}
