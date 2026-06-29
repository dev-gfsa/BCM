using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{

    public class BcmEtTestsTypeProfile : Profile

    {
        public BcmEtTestsTypeProfile()
        {
            CreateMap<BcmEtTestsTypeDto, BcmEtTestsType>().ReverseMap();

            CreateMap<BcmEtTestsTypeAddDto, BcmEtTestsType>().ReverseMap();

            CreateMap<BcmEtTestsTypeEditDto, BcmEtTestsType>().ReverseMap();


        }

    }



}
