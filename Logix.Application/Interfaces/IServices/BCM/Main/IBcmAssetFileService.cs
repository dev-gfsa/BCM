using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmAssetFileService : IGenericQueryService<BcmAssetFileDto, BcmAssetFile>, IGenericWriteService<BcmAssetFileAddDto, BcmAssetFileEditDto> //AssetFile 
    {
    }

}
