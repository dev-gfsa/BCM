using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpRecoveryStepTeamService : IGenericQueryService<BcmBcpRecoveryStepTeamDto, BcmBcpRecoveryStepTeamsVw>, IGenericWriteService<BcmBcpRecoveryStepTeamAddDto, BcmBcpRecoveryStepTeamEditDto> //BcpRecoveryStepTeam 
    {
    }

}
