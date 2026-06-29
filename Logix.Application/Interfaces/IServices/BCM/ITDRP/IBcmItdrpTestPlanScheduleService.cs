using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpTestPlanScheduleService : IGenericQueryService<BcmItdrpTestPlanScheduleDto, BcmItdrTestPlanScheduleVw>, IGenericWriteService<BcmItdrpTestPlanScheduleDto, BcmItdrpTestPlanScheduleEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
