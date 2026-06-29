using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM.Crises
{
    public interface IBcmCmpQualitativeAssessmentCheckListService : IGenericQueryService<BcmCmpQualitativeAssessmentCheckListDto, BcmCmpQualitativeAssessmentCheckListVw>, IGenericWriteService<BcmCmpQualitativeAssessmentCheckListAddDto, BcmCmpQualitativeAssessmentCheckListEditDto>
    {
        //Task<IResult> IsActive(long Id, CancellationToken cancellationToken = default);

        Task<IResult<List<BcmCmpQualitativeAssessmentCheckListDto>>> GetQualitativeAssessment(long CrisesEventId, CancellationToken cancellationToken = default);

    }
}
