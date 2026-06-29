using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpResourceProfile : Profile //BcmFrpExternalDependency 
    {
        public BcmFrpResourceProfile()
        {
            CreateMap<BcmFrpResourceDto, BcmFrpResource>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpResourceEditDto, BcmFrpResourceDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpResourceEditDto, BcmFrpResource>().ReverseMap();
        }
    }


}

