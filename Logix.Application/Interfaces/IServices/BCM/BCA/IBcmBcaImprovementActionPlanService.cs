using Logix.Application.DTOs.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaImprovementActionPlanService : IGenericQueryService<BcmBcaImprovementActionPlanDto, BcmBcaImprovementActionPlanVw>, IGenericWriteService<BcmBcaImprovementActionPlanDto, BcmBcaImprovementActionPlanEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
