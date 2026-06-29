using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpRelatedPlanService : IGenericQueryService<BcmItdrpRelatedPlanDto, BcmItdrRelatedPlanVw>, IGenericWriteService<BcmItdrpRelatedPlanDto, BcmItdrpRelatedPlanEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
