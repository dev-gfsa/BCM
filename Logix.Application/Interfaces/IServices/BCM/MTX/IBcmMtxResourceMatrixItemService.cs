using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Application.Interfaces.IServices.BCM.MTX
{
    public interface IBcmMtxResourceMatrixItemService : IGenericQueryService<BcmMtxResourceMatrixItemDto, BcmMtxResourceMatrixItem>, IGenericWriteService<BcmMtxResourceMatrixItemDto, BcmMtxResourceMatrixItemEditDto>
    {
    }
}

