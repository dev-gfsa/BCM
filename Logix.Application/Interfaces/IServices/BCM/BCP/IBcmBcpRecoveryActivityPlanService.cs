using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpRecoveryActivityPlanService : IGenericQueryService<BcmBcpRecoveryActivityPlanDto, BcmBcpRecoveryActivityPlansVw>, IGenericWriteService<BcmBcpRecoveryActivityPlanAddDto, BcmBcpRecoveryActivityPlanEditDto> //BcpRecoveryActivityPlan 
    {
    }

}
