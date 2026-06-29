using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM.CM
{
    public interface IBcmCmApprovalService : IGenericQueryService<BcmCmApprovalDto, BcmCmApprovalVw>, IGenericWriteService<BcmCmApprovalAddDto, BcmCmApprovalEditDto>
    {
    }
}
