using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaCorrectiveActionFormItemService : IGenericQueryService<BcmBcaCorrectiveActionFormItemDto, BcmBcaCorrectiveActionFormItemsVw>, IGenericWriteService<BcmBcaCorrectiveActionFormItemDto, BcmBcaCorrectiveActionFormItemEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
