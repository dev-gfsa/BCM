using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpRecoveryStepService : IGenericQueryService<BcmItdrpRecoveryStepDto, BcmItdrpRecoveryStep>, IGenericWriteService<BcmItdrpRecoveryStepDto, BcmItdrpRecoveryStepEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
