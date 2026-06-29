using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtSimulationTestMethodProfile : Profile

    {
        public BcmEtSimulationTestMethodProfile()
        {
            CreateMap<BcmEtSimulationTestMethodDto, BcmEtSimulationTestMethod>().ReverseMap();

            CreateMap<BcmEtSimulationTestMethodAddDto, BcmEtSimulationTestMethod>().ReverseMap();

            CreateMap<BcmEtSimulationTestMethodEditDto, BcmEtSimulationTestMethod>().ReverseMap();


        }

    }



}
