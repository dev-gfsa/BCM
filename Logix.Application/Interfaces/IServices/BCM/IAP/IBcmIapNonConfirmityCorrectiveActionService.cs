using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Application.Interfaces.IServices.BCM.IAP
{
    public interface IBcmIapNonConfirmityCorrectiveActionService : IGenericQueryService<BcmIapNonConfirmityCorrectiveActionDto, BcmIapNonConfirmityCorrectiveActionsVw>, IGenericWriteService<BcmIapNonConfirmityCorrectiveActionDto, BcmIapNonConfirmityCorrectiveActionEditDto>
    {
    }
}
