using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaApprovalService : IGenericQueryService<BcmBiaApprovalDto, BcmBiaApproval>, IGenericWriteService<BcmBiaApprovalAddDto, BcmBiaApprovalEditDto> //BiaApproval 
    {
    }

}
