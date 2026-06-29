using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmContactProfile : Profile //Contact 
    {
        public BcmContactProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmContactDto, BcmContact>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmContactAddDto, BcmContact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmContactEditDto, BcmContact>().ReverseMap();
        }
    }
}
