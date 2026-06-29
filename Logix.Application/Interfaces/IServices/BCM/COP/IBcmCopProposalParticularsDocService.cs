using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;

namespace Logix.Application.Interfaces.IServices.BCM.COP
{
    public interface IBcmCopProposalParticularsDocService : IGenericQueryService<BcmCopProposalParticularsDocDto, BcmCopProposalParticularsDocVw>, IGenericWriteService<BcmCopProposalParticularsDocDto, BcmCopProposalParticularsDocEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
