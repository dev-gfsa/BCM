using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmAssetLocationService : IGenericQueryService<BcmAssetLocationDto, BcmAssetLocation>, IGenericWriteService<BcmAssetLocationAddDto, BcmAssetLocationEditDto> //AssetLocation 
    {
    }

}
