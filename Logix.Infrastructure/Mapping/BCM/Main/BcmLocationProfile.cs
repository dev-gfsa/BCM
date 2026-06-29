using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmLocationProfile : Profile //BcmLocation 
    {
        public BcmLocationProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmLocationDto, BcmLocation>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmLocationAddDto, BcmLocation>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmLocationEditDto, BcmLocation>().ReverseMap();
        }
    }
}
