using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.Application.Interfaces.IServices.BCM.COP
{
    public interface IBcmCopOutsourcingproposalService : IGenericQueryService<BcmCopOutsourcingproposalDto, BcmCopOutsourcingproposalVw>, IGenericWriteService<BcmCopOutsourcingproposalDto, BcmCopOutsourcingproposalEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
