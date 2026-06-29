using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrCrisisResponsePlanService : IGenericQueryService<BcmCrCrisisResponsePlanDto, BcmCrCrisisResponsePlan>, IGenericWriteService<BcmCrCrisisResponsePlanAddDto, BcmCrCrisisResponsePlanEditDto> //BcmCrCrisisResponsePlan 
    {

    }
}
