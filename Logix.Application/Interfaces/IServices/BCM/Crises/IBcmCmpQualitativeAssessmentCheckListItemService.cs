using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpQualitativeAssessmentCheckListItemService : IGenericQueryService<BcmCmpQualitativeAssessmentCheckListItemDto, BcmCmpQualitativeAssessmentCheckListItem>, IGenericWriteService<BcmCmpQualitativeAssessmentCheckListItemAddDto, BcmCmpQualitativeAssessmentCheckListItemEditDto>
    {
        //Task<IResult> IsActive(long Id, CancellationToken cancellationToken = default);

    }
}
