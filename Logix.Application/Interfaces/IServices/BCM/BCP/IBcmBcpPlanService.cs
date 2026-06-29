using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpPlanService : IGenericQueryService<BcmBcpPlanDto, BcmBcpPlan>, IGenericWriteService<BcmBcpPlanAddDto, BcmBcpPlanEditDto> //BcpPlan 
    {
    }

}
