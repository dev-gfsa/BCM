using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpOtherRequiredPlansActivatedPlanService : IGenericQueryService<BcmCmpOtherRequiredPlansActivatedPlanDto, BcmCmpOtherRequiredPlansActivatedPlanVw>, IGenericWriteService<BcmCmpOtherRequiredPlansActivatedPlanAddDto, BcmCmpOtherRequiredPlansActivatedPlanEditDto>
    {
    }
}
