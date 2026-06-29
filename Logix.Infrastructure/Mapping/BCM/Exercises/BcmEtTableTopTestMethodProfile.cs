using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtTableTopTestMethodProfile : Profile

    {
        public BcmEtTableTopTestMethodProfile()
        {
            CreateMap<BcmEtTableTopTestMethodDto, BcmEtTableTopTestMethod>().ReverseMap();

            CreateMap<BcmEtTableTopTestMethodAddDto, BcmEtTableTopTestMethod>().ReverseMap();

            CreateMap<BcmEtTableTopTestMethodEditDto, BcmEtTableTopTestMethod>().ReverseMap();


        }

    }


}
