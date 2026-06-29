using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtSequenceActionSimulationProfile : Profile

    {
        public BcmEtSequenceActionSimulationProfile()
        {
            CreateMap<BcmEtSequenceActionSimulationDto, BcmEtSequenceActionSimulation>().ReverseMap();

            CreateMap<BcmEtSequenceActionSimulationAddDto, BcmEtSequenceActionSimulation>().ReverseMap();

            CreateMap<BcmEtSequenceActionSimulationEditDto, BcmEtSequenceActionSimulation>().ReverseMap();


        }

    }


}
