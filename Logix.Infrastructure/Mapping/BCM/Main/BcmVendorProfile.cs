using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmVendorProfile : Profile //Vendor 
    {
        public BcmVendorProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmVendorDto, BcmVendor>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmVendorAddDto, BcmVendor>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmVendorEditDto, BcmVendor>().ReverseMap();
        }
    }
}
