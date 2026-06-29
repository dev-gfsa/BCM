using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmVendorServicingProfile : Profile //BcmVendorServicing 
    {
        public BcmVendorServicingProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmVendorServicingDto, BcmVendorServicing>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmVendorServicingAddDto, BcmVendorServicing>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmVendorServicingEditDto, BcmVendorServicing>().ReverseMap();
        }
    }
}
