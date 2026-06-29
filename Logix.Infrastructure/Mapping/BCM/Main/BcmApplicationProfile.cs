using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmApplicationProfile : Profile //Application 
    {
        public BcmApplicationProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmApplicationDto, BcmApplication>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmApplicationAddDto, BcmApplication>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmApplicationEditDto, BcmApplication>().ReverseMap();
        }
    }
}
