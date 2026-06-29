using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpServicesandAppProfile : Profile
    {
        public BcmItdrpServicesandAppProfile()
        {
            CreateMap<BcmItdrpServicesandAppDto, BcmItdrpServicesandApp>().ReverseMap();
            CreateMap<BcmItdrpServicesandAppEditDto, BcmItdrpServicesandApp>().ReverseMap();
            CreateMap<BcmItdrpServicesandAppEditDto, BcmItdrpServicesandAppDto>().ReverseMap();
        }
    }
}
