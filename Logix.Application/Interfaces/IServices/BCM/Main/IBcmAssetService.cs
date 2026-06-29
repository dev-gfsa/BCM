using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmAssetService : IGenericQueryService<BcmAssetDto, BcmAsset>, IGenericWriteService<BcmAssetAddDto, BcmAssetEditDto> //BcmAsset 
    {
    }

}
