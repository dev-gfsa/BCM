using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmApplicationContactProfile : Profile //ApplicationContact
    {
        public BcmApplicationContactProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmApplicationContactDto, BcmApplicationContact>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmApplicationContactAddDto, BcmApplicationContact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmApplicationContactEditDto, BcmApplicationContact>().ReverseMap();
        }
    }
}
