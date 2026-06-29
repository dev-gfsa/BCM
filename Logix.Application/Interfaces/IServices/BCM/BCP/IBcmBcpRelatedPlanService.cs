using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpRelatedPlanService : IGenericQueryService<BcmBcpRelatedPlanDto, BcmBcpRelatedPlansVw>, IGenericWriteService<BcmBcpRelatedPlanDto, BcmBcpRelatedPlanEditDto> //BcmBcpRelatedPlan 
    {
    }

}
