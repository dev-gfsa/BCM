using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Application.Interfaces.IServices.BCM.MTX
{
    public interface IBcmMtxOthersResourceMatrixService : IGenericQueryService<BcmMtxOthersResourceMatrixDto, BcmMtxOthersResourceMatrix>, IGenericWriteService<BcmMtxOthersResourceMatrixDto, BcmMtxOthersResourceMatrixEditDto>
    {
    }
}

