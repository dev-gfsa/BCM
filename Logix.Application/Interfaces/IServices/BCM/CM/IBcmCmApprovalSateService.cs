using Logix.Application.DTOs.BCM.CM;

using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM.CM
{
    public interface IBcmCmApprovalSateService : IGenericQueryService<BcmCmApprovalSateDto, BcmCmApprovalSate>, IGenericWriteService<BcmCmApprovalSateAddDto, BcmCmApprovalSateEditDto>
    {


        Task<IResult<IEnumerable<BcmCmApprovalSateRepo>>> BCM_CM_ApprovalSateReport(CancellationToken cancellationToken = default);

    }
}
