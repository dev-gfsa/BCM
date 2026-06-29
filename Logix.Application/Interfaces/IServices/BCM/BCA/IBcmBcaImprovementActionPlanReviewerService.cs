using Logix.Application.DTOs.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaImprovementActionPlanReviewerService : IGenericQueryService<BcmBcaImprovementActionPlanReviewerDto, BcmBcaImprovementActionPlanReviewersVw>, IGenericWriteService<BcmBcaImprovementActionPlanReviewerDto, BcmBcaImprovementActionPlanReviewerEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
