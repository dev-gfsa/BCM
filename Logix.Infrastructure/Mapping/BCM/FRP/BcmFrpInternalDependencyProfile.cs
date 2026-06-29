using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpInternalDependencyProfile : Profile //BcmFrpInternalDependency 
    {
        public BcmFrpInternalDependencyProfile()
        {
            CreateMap<BcmFrpInternalDependencyDto, BcmFrpInternalDependency>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpInternalDependencyDto, BcmFrpInternalDependency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpInternalDependencyEditDto, BcmFrpInternalDependency>().ReverseMap();
        }
    }
}

