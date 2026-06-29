using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM.ITDRP
{
    public interface IBcmItdrpRecoveryTeamContactService : IGenericQueryService<BcmItdrpRecoveryTeamContactDto, BcmItdrRecoveryTeamContactVw>, IGenericWriteService<BcmItdrpRecoveryTeamContactDto, BcmItdrpRecoveryTeamContactEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
