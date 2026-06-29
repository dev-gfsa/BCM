using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;


namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCriseEventProfile : Profile

    {
        public BcmCmpCriseEventProfile()
        {
            CreateMap<BcmCmpCriseEventDto, BcmCmpCriseEvent>().ReverseMap();

            CreateMap<BcmCmpCriseEventAddDto, BcmCmpCriseEvent>().ReverseMap();

            CreateMap<BcmCmpCriseEventEditDto, BcmCmpCriseEvent>().ReverseMap();


        }

    }


}
