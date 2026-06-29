using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpResourcesRequiredProfile : Profile //BcmFrpResourcesRequired 
    {
        public BcmFrpResourcesRequiredProfile()
        {
            CreateMap<BcmFrpResourcesRequiredDto, BcmFrpResourcesRequired>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpResourcesRequiredDto, BcmFrpResourcesRequired>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpResourcesRequiredEditDto, BcmFrpResourcesRequired>().ReverseMap();
        }
    }

}

