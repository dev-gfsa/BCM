using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpDamagedAssetsDetailService : IGenericQueryService<BcmCmpDamagedAssetsDetailDto, BcmCmpDamagedAssetsDetailVw>, IGenericWriteService<BcmCmpDamagedAssetsDetailAddDto, BcmCmpDamagedAssetsDetailEditDto>
    {
    }
}
