using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;


namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpImpcatedLocationsByEventProfile : Profile

    {
        public BcmCmpImpcatedLocationsByEventProfile()
        {
            CreateMap<BcmCmpImpcatedLocationsByEventDto, BcmCmpImpcatedLocationsByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedLocationsByEventAddDto, BcmCmpImpcatedLocationsByEvent>().ReverseMap();

            CreateMap<BcmCmpImpcatedLocationsByEventEditDto, BcmCmpImpcatedLocationsByEvent>().ReverseMap();


        }

    }


}
