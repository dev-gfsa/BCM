using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmApplicationDependencyProfile : Profile //Application 
    {
        public BcmApplicationDependencyProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmApplicationDependencyDto, BcmApplicationDependency>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmApplicationDependencyAddDto, BcmApplicationDependency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmApplicationDependencyEditDto, BcmApplicationDependency>().ReverseMap();
        }
    }
}
