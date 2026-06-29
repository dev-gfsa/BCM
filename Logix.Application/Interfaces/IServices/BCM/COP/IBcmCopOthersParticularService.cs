using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;

namespace Logix.Application.Interfaces.IServices.BCM.COP
{
    public interface IBcmCopOthersParticularService : IGenericQueryService<BcmCopOthersParticularDto, BcmCopOthersParticular>, IGenericWriteService<BcmCopOthersParticularDto, BcmCopOthersParticularEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
