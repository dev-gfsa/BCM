using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpExternalDependencyProfile : Profile //BcmFrpExternalDependency 
    {
        public BcmFrpExternalDependencyProfile()
        {
            CreateMap<BcmFrpExternalDependencyDto, BcmFrpExternalDependency>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpExternalDependencyDto, BcmFrpExternalDependency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpExternalDependencyEditDto, BcmFrpExternalDependency>().ReverseMap();
        }
    }


}

