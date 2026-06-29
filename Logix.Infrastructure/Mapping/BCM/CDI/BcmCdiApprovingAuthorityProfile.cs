using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CDI

{
    public class BcmCdiApprovingAuthorityProfile : Profile //BcmCdiApprovingAuthority 
    {
        public BcmCdiApprovingAuthorityProfile()
        {
            CreateMap<BcmCdiApprovingAuthorityDto, BcmCdiApprovingAuthority>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiApprovingAuthorityAddDto, BcmCdiApprovingAuthority>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiApprovingAuthorityEditDto, BcmCdiApprovingAuthority>().ReverseMap();
        }
    }
}
