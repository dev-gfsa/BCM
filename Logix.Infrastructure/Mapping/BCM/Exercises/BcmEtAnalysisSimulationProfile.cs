using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtAnalysisSimulationProfile : Profile

    {
        public BcmEtAnalysisSimulationProfile()
        {
            CreateMap<BcmEtAnalysisSimulationDto, BcmEtAnalysisSimulation>().ReverseMap();

            CreateMap<BcmEtAnalysisSimulationAddDto, BcmEtAnalysisSimulation>().ReverseMap();

            CreateMap<BcmEtAnalysisSimulationEditDto, BcmEtAnalysisSimulation>().ReverseMap();


        }

    }


}
