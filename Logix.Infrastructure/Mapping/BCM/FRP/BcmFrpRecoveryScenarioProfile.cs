using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpRecoveryScenarioProfile : Profile //BcmFrpRecoveryScenario 
    {
        public BcmFrpRecoveryScenarioProfile()
        {
            CreateMap<BcmFrpRecoveryScenarioDto, BcmFrpRecoveryScenario>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpRecoveryScenarioDto, BcmFrpRecoveryScenario>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpRecoveryScenarioEditDto, BcmFrpRecoveryScenario>().ReverseMap();
        }
    }

}

