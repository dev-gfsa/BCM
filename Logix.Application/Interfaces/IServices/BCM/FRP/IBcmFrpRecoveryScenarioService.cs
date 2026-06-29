using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM.FRP

{
    public interface IBcmFrpRecoveryScenarioService : IGenericQueryService<BcmFrpRecoveryScenarioDto, BcmFrpRecoveryScenariosVw>, IGenericWriteService<BcmFrpRecoveryScenarioDto, BcmFrpRecoveryScenarioEditDto> //BcmFrpRecoveryScenario 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
