using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.Application.Interfaces.IServices.BCM.MTX
{
    public interface IBcmMtxCommunicationMatrixService : IGenericQueryService<BcmMtxCommunicationMatrixDto, BcmMtxCommunicationMatrixVw>, IGenericWriteService<BcmMtxCommunicationMatrixDto, BcmMtxCommunicationMatrixEditDto>
    {
    }
}

