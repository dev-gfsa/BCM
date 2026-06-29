using AutoMapper;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Domain.BCM.Pro;

namespace Logix.Infrastructure.Mapping.BCM.Pro
{
    public class BcmProActivityOwnerProfile : Profile //ProActivityOwner 
    {
        public BcmProActivityOwnerProfile()
        {
            CreateMap<BcmProActivityOwnerDto, BcmProActivityOwner>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmProActivityOwnerAddDto, BcmProActivityOwner>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmProActivityOwnerEditDto, BcmProActivityOwner>().ReverseMap();
        }
    }
}
