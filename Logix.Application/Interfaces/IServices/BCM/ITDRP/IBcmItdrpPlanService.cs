using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpPlanService : IGenericQueryService<BcmItdrpPlanDto, BcmItdrpPlanVw>, IGenericWriteService<BcmItdrpPlanDto, BcmItdrpPlanEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
