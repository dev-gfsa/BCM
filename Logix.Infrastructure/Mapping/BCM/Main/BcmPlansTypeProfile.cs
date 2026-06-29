using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmPlansTypeProfile : Profile //ApplicationProActivity
    {
        public BcmPlansTypeProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmPlansTypeDto, BcmPlansType>().ReverseMap();


            //Mapping EditDto To Entity
            CreateMap<BcmPlansTypeEditDto, BcmPlansType>().ReverseMap();
        }
    }
}
