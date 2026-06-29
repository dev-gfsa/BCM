using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpPlanLocationService : IGenericQueryService<BcmBcpPlanLocationDto, BcmBcpPlanLocation>, IGenericWriteService<BcmBcpPlanLocationAddDto, BcmBcpPlanLocationEditDto> //BcpPlanLocation 
    {
    }

}
