using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpApproverService : IGenericQueryService<BcmItdrpApproverDto, BcmItdrApproversVw>, IGenericWriteService<BcmItdrpApproverDto, BcmItdrpApproverEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
