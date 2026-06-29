using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Application.Interfaces.IServices.BCM.MTX
{
    public interface IBcmMtxCallTreeService : IGenericQueryService<BcmMtxCallTreeDto, BcmMtxCallTree>, IGenericWriteService<BcmMtxCallTreeDto, BcmMtxCallTreeEditDto>
    {
    }
}

