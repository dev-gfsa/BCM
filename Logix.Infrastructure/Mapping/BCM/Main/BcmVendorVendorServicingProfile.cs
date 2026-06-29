using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmVendorVendorServicingProfile : Profile //VendorVendorServicing
    {
        public BcmVendorVendorServicingProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmVendorVendorServicingDto, BcmVendorVendorServicing>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmVendorVendorServicingAddDto, BcmVendorVendorServicing>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmVendorVendorServicingEditDto, BcmVendorVendorServicing>().ReverseMap();
        }
    }
}
