using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;

namespace Logix.Application.Interfaces.IServices.BCM.COP
{
    public interface IBcmCopProposalParticularService : IGenericQueryService<BcmCopProposalParticularDto, BcmCopProposalParticular>, IGenericWriteService<BcmCopProposalParticularDto, BcmCopProposalParticularEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
