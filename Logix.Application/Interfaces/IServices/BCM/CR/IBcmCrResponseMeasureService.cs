using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Interfaces.IServices.BCM.CR
{
    public interface IBcmCrResponseMeasureService : IGenericQueryService<BcmCrResponseMeasureDto, BcmCrResponseMeasuresVw>, IGenericWriteService<BcmCrResponseMeasureAddDto, BcmCrResponseMeasureEditDto> //BcmCrResponseMeasure 
    {
        //  Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);
    }
}
