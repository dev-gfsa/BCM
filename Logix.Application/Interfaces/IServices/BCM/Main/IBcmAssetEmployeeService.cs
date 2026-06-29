using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Interfaces.IServices.BCM.Main
{
    public interface IBcmAssetEmployeeService : IGenericQueryService<BcmAssetEmployeeDto, BcmAssetEmployee>, IGenericWriteService<BcmAssetEmployeeAddDto, BcmAssetEmployeeEditDto> //AssetEmployee 
    {
    }

}
