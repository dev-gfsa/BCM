using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaDependencyProfile : Profile //BiaDependency 
    {
        public BcmBiaDependencyProfile()
        {
            CreateMap<BcmBiaDependencyDto, BcmBiaDependency>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaDependencyAddDto, BcmBiaDependency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaDependencyEditDto, BcmBiaDependency>().ReverseMap();
        }
    }
}
