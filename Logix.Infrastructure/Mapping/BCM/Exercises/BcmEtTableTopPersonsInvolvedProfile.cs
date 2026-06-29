using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtTableTopPersonsInvolvedProfile : Profile

    {
        public BcmEtTableTopPersonsInvolvedProfile()
        {
            CreateMap<BcmEtTableTopPersonsInvolvedDto, BcmEtTableTopPersonsInvolved>().ReverseMap();

            CreateMap<BcmEtTableTopPersonsInvolvedAddDto, BcmEtTableTopPersonsInvolved>().ReverseMap();

            CreateMap<BcmEtTableTopPersonsInvolvedEditDto, BcmEtTableTopPersonsInvolved>().ReverseMap();


        }

    }


}
