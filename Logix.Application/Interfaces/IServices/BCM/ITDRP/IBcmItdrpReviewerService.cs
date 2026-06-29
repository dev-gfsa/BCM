using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpReviewerService : IGenericQueryService<BcmItdrpReviewerDto, BcmItdrReviewersVw>, IGenericWriteService<BcmItdrpReviewerDto, BcmItdrpReviewerEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
