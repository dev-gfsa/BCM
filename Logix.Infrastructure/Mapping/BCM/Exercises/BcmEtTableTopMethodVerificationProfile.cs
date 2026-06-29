using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtTableTopMethodVerificationProfile : Profile

    {
        public BcmEtTableTopMethodVerificationProfile()
        {
            CreateMap<BcmEtTableTopMethodVerificationDto, BcmEtTableTopMethodVerification>().ReverseMap();

            CreateMap<BcmEtTableTopMethodVerificationAddDto, BcmEtTableTopMethodVerification>().ReverseMap();

            CreateMap<BcmEtTableTopMethodVerificationEditDto, BcmEtTableTopMethodVerification>().ReverseMap();


        }

    }


}
