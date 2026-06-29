using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskAssessmentService : IGenericQueryService<BcmRiskAssessmentDto, BcmRiskAssessment>, IGenericWriteService<BcmRiskAssessmentDto, BcmRiskAssessmentEditDto>
    {
        Task<IResult> UpdateStatus(long Id, string status, CancellationToken cancellationToken = default);
    }
}
