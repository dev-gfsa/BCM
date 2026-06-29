using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IRepositories.BCM.CM
{
    public interface IBcmCmRequestRepository : IGenericRepository<BcmCmRequest> //BcmCmRequest
    {
        Task<IEnumerable<BcmCmApprovalVw>> GetApproval(long requestId);

   

    }
}
