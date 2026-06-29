using Logix.Application.DTOs.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaImprovementActionPlanDetailService : IGenericQueryService<BcmBcaImprovementActionPlanDetailDto, BcmBcaImprovementActionPlanDetailsVw>, IGenericWriteService<BcmBcaImprovementActionPlanDetailDto, BcmBcaImprovementActionPlanDetailEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
