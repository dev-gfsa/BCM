using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpPeriodicRecoverTestService : IGenericQueryService<BcmItdrpPeriodicRecoverTestDto, BcmItdrPeriodicRecoverTestsVw>, IGenericWriteService<BcmItdrpPeriodicRecoverTestDto, BcmItdrpPeriodicRecoverTestEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
