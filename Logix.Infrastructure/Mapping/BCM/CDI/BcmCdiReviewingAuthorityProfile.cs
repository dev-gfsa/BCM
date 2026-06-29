using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CDI
{
    public class BcmCdiReviewingAuthorityProfile : Profile //BcmCdiReviewingAuthority 
    {
        public BcmCdiReviewingAuthorityProfile()
        {
            CreateMap<BcmCdiReviewingAuthorityDto, BcmCdiReviewingAuthority>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiReviewingAuthorityAddDto, BcmCdiReviewingAuthority>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiReviewingAuthorityEditDto, BcmCdiReviewingAuthority>().ReverseMap();
        }
    }
}
