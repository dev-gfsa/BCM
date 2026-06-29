using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrThreatsScenarioProfile : Profile //BcmCrThreatsScenario 
    {
        public BcmCrThreatsScenarioProfile()
        {
            CreateMap<BcmCrThreatsScenarioDto, BcmCrThreatsScenario>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrThreatsScenarioAddDto, BcmCrThreatsScenario>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrThreatsScenarioEditDto, BcmCrThreatsScenario>().ReverseMap();
        }
    }
}
