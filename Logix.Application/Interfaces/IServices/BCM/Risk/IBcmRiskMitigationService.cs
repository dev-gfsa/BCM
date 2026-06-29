using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskMitigationService : IGenericQueryService<BcmRiskMitigationDto, BcmRiskMitigationVw>, IGenericWriteService<BcmRiskMitigationDto, BcmRiskMitigationEditDto>
    {
        Task<IResult> UpdateStatus(long Id, string status, CancellationToken cancellationToken = default);
    }
}
