using Logix.Application.DTOs.BCM.Pro;
using Logix.Domain.BCM.Pro;

namespace Logix.Application.Interfaces.IServices.BCM.Pro
{
    public interface IBcmProActivityOwnerService : IGenericQueryService<BcmProActivityOwnerDto, BcmProActivityOwner>, IGenericWriteService<BcmProActivityOwnerAddDto, BcmProActivityOwnerEditDto> //ProActivityOwner 
    {
    }

}
