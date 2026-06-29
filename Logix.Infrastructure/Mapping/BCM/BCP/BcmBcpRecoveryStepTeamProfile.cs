using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpRecoveryStepTeamProfile : Profile //BcpRecoveryStepTeam 
    {
        public BcmBcpRecoveryStepTeamProfile()
        {
            CreateMap<BcmBcpRecoveryStepTeamDto, BcmBcpRecoveryStepTeam>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpRecoveryStepTeamAddDto, BcmBcpRecoveryStepTeam>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpRecoveryStepTeamEditDto, BcmBcpRecoveryStepTeam>().ReverseMap();
        }
    }
}
