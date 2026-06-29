using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrPlanMapService : IGenericQueryService<BcmCrPlanMapDto, BcmCrPlanMapsVw>, IGenericWriteService<BcmCrPlanMapAddDto, BcmCrPlanMapEditDto> //BcmCrPlanMap 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
