using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP


{
    public interface IBcmWcpRelatedPlanService : IGenericQueryService<BcmWcpRelatedPlanDto, BcmWcpRelatedPlansVw>, IGenericWriteService<BcmWcpRelatedPlanDto, BcmWcpRelatedPlanEditDto> //BcmWcpRelatedPlan 
    {


    }

}
