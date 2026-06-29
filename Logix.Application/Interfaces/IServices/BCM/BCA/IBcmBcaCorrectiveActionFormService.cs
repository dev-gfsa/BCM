using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaCorrectiveActionFormService : IGenericQueryService<BcmBcaCorrectiveActionFormDto, BcmBcaCorrectiveActionFormVw>, IGenericWriteService<BcmBcaCorrectiveActionFormDto, BcmBcaCorrectiveActionFormEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
