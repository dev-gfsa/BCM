using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpCrisisEventManagementPlanService : IGenericQueryService<BcmCmpCrisisEventManagementPlanDto, BcmCmpCrisisEventManagementPlansVw>, IGenericWriteService<BcmCmpCrisisEventManagementPlanAddDto, BcmCmpCrisisEventManagementPlanEditDto>
    {
    }
}
