using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskTreatmentService : IGenericQueryService<BcmRiskTreatmentDto, BcmRiskTreatmentVw>, IGenericWriteService<BcmRiskTreatmentDto, BcmRiskTreatmentEditDto>
    {
        Task<IResult> UpdateStatus(long Id, string ApprovalState, CancellationToken cancellationToken = default);
    }
}
