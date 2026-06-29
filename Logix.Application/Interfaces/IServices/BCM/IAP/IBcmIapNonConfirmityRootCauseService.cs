using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Application.Interfaces.IServices.BCM.IAP
{
    public interface IBcmIapNonConfirmityRootCauseService : IGenericQueryService<BcmIapNonConfirmityRootCauseDto, BcmIapNonConfirmityRootCause>, IGenericWriteService<BcmIapNonConfirmityRootCauseDto, BcmIapNonConfirmityRootCauseEditDto>
    {
    }
}
