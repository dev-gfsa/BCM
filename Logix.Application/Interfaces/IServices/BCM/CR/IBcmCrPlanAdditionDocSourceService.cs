using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrPlanAdditionDocSourceService : IGenericQueryService<BcmCrPlanAdditionDocSourceDto, BcmCrPlanAdditionDocSourcesVw>, IGenericWriteService<BcmCrPlanAdditionDocSourceAddDto, BcmCrPlanAdditionDocSourceEditDto> //BcmCrPlanAdditionDocSource 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
