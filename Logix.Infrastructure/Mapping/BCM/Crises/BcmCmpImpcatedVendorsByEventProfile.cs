using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpImpcatedVendorsByEventProfile : Profile

    {
        public BcmCmpImpcatedVendorsByEventProfile()
        {
            CreateMap<BcmCmpImpcatedVendorsByEventDto, BcmCmpImpcatedVendorsByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedVendorsByEventAddDto, BcmCmpImpcatedVendorsByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedVendorsByEventEditDto, BcmCmpImpcatedVendorsByEvent>().ReverseMap();


        }

    }


}
