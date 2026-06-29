using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtTableTopMethodDeficiencyProfile : Profile

    {
        public BcmEtTableTopMethodDeficiencyProfile()
        {
            CreateMap<BcmEtTableTopMethodDeficiencyDto, BcmEtTableTopMethodDeficiency>().ReverseMap();

            CreateMap<BcmEtTableTopMethodDeficiencyAddDto, BcmEtTableTopMethodDeficiency>().ReverseMap();

            CreateMap<BcmEtTableTopMethodDeficiencyEditDto, BcmEtTableTopMethodDeficiency>().ReverseMap();


        }

    }


}
