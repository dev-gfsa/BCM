using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaLocationDependencyProfile : Profile //BiaLocationDependency 
    {
        public BcmBiaLocationDependencyProfile()
        {
            CreateMap<BcmBiaLocationDependencyDto, BcmBiaLocationDependency>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaLocationDependencyAddDto, BcmBiaLocationDependency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaLocationDependencyEditDto, BcmBiaLocationDependency>().ReverseMap();
        }
    }
}
