using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrThreatsClassProfile : Profile //BcmCrThreatsClass
    {
        public BcmCrThreatsClassProfile()
        {
            CreateMap<BcmCrThreatsClassDto, BcmCrThreatsClass>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrThreatsClassAddDto, BcmCrThreatsClass>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrThreatsClassEditDto, BcmCrThreatsClass>().ReverseMap();
        }
    }
}
