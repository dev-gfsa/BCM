using Logix.Application.DTOs.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaImprovementActionPlanPrepareService : IGenericQueryService<BcmBcaImprovementActionPlanPrepareDto, BcmBcaImprovementActionPlanPrepareVw>, IGenericWriteService<BcmBcaImprovementActionPlanPrepareDto, BcmBcaImprovementActionPlanPrepareEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
