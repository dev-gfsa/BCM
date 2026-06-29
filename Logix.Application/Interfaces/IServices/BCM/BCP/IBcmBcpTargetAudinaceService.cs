using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpTargetAudinaceService : IGenericQueryService<BcmBcpTargetAudinaceDto, BcmBcpTargetAudinaceVw>, IGenericWriteService<BcmBcpTargetAudinaceDto, BcmBcpTargetAudinaceEditDto> //BcmBcpTargetAudinace 
    {
    }

}
