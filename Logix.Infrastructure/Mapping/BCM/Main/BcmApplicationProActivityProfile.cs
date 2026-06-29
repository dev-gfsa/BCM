using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmApplicationProActivityProfile : Profile //ApplicationProActivity
    {
        public BcmApplicationProActivityProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmApplicationProActivityDto, BcmApplicationProActivity>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmApplicationProActivityAddDto, BcmApplicationProActivity>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmApplicationProActivityEditDto, BcmApplicationProActivity>().ReverseMap();
        }
    }
}
