using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpRecoveryTeamProfile : Profile //BcmFrpRecoveryTeam 
    {
        public BcmFrpRecoveryTeamProfile()
        {
            CreateMap<BcmFrpRecoveryTeamDto, BcmFrpRecoveryTeam>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpRecoveryTeamDto, BcmFrpRecoveryTeam>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpRecoveryTeamEditDto, BcmFrpRecoveryTeam>().ReverseMap();
        }
    }
}

