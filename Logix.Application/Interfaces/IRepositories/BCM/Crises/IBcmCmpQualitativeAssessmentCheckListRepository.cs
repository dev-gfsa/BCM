using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Interfaces.IRepositories.BCM.Crises
{
    public interface IBcmCmpQualitativeAssessmentCheckListRepository : IGenericRepository<BcmCmpQualitativeAssessmentCheckList>

    {
        Task<IEnumerable<BcmCmpQualitativeAssessmentCheckListDto>> GetQualitativeAssessment(long Crisis);

    }


}
