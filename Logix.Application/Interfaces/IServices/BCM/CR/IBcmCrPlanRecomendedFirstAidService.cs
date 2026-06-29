using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrPlanRecomendedFirstAidService : IGenericQueryService<BcmCrPlanRecomendedFirstAidDto, BcmCrPlanRecomendedFirstAidVw>, IGenericWriteService<BcmCrPlanRecomendedFirstAidAddDto, BcmCrPlanRecomendedFirstAidEditDto> //BcmCrCrisisResponseMeasure 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
