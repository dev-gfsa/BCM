using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpAssetTypeService : IGenericQueryService<BcmCmpAssetTypeDto, BcmCmpAssetType>, IGenericWriteService<BcmCmpAssetTypeAddDto, BcmCmpAssetTypeEditDto>
    {
    }
}
