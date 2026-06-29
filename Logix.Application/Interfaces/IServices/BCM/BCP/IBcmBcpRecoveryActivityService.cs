using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpRecoveryActivityService : IGenericQueryService<BcmBcpRecoveryActivityDto, BcmBcpRecoveryActivity>, IGenericWriteService<BcmBcpRecoveryActivityAddDto, BcmBcpRecoveryActivityEditDto> //BcpRecoveryActivity 
    {
    }

}
