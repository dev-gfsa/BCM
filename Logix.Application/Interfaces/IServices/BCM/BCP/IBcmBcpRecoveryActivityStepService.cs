using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpRecoveryActivityStepService : IGenericQueryService<BcmBcpRecoveryActivityStepDto, BcmBcpRecoveryActivityStepsVw>, IGenericWriteService<BcmBcpRecoveryActivityStepAddDto, BcmBcpRecoveryActivityStepEditDto> //BcpRecoveryActivityStep 
    {
    }

}
