using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpVendorProfile : Profile
    {
        public BcmItdrpVendorProfile()
        {
            CreateMap<BcmItdrpVendorDto, BcmItdrpVendor>().ReverseMap();
            CreateMap<BcmItdrpVendorEditDto, BcmItdrpVendor>().ReverseMap();
            CreateMap<BcmItdrpVendorEditDto, BcmItdrpVendorDto>().ReverseMap();
        }
    }
}
