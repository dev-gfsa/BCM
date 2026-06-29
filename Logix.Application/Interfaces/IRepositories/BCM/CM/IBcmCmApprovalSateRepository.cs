using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IRepositories.BCM.CM
{
    public interface IBcmCmApprovalSateRepository : IGenericRepository<BcmCmApprovalSate> //BcmCmApprovalSate
    {
        Task<IEnumerable<BcmCmApprovalSateRepo>> BCM_CM_ApprovalSateReport();
    }
}
