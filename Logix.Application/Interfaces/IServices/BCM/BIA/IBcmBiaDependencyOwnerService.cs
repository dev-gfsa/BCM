using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaDependencyOwnerService : IGenericQueryService<BcmBiaDependencyOwnerDto, BcmBiaDependencyOwner>, IGenericWriteService<BcmBiaDependencyOwnerAddDto, BcmBiaDependencyOwnerEditDto> //BiaDependencyOwner 
    {
    }

}
