using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaDependencyOwnerProfile : Profile //BiaDependencyOwner 
    {
        public BcmBiaDependencyOwnerProfile()
        {
            CreateMap<BcmBiaDependencyOwnerDto, BcmBiaDependencyOwner>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaDependencyOwnerAddDto, BcmBiaDependencyOwner>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaDependencyOwnerEditDto, BcmBiaDependencyOwner>().ReverseMap();
        }
    }
}
