using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpRecoveryTeamService : IGenericQueryService<BcmFrpRecoveryTeamDto, BcmFrpRecoveryTeamsVw>, IGenericWriteService<BcmFrpRecoveryTeamDto, BcmFrpRecoveryTeamEditDto> //BcmFrpRecoveryTeam 
    {

    }
}
