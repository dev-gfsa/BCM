using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Application.Interfaces.IServices.BCM.IAP
{
    public interface IBcmIapNcrauditorService : IGenericQueryService<BcmIapNcrauditorDto, BcmIapNcrauditorsVw>, IGenericWriteService<BcmIapNcrauditorDto, BcmIapNcrauditorEditDto>
    {
    }
}
