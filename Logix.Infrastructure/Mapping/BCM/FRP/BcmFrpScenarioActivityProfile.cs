using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpScenarioActivityProfile : Profile //BcmFrpScenarioActivity 
    {
        public BcmFrpScenarioActivityProfile()
        {
            CreateMap<BcmFrpScenarioActivityDto, BcmFrpScenarioActivity>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpScenarioActivityDto, BcmFrpScenarioActivity>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpScenarioActivityEditDto, BcmFrpScenarioActivity>().ReverseMap();
        }
    }

}

