using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskService : IGenericQueryService<BcmRiskDto, BcmRisksVw>, IGenericWriteService<BcmRiskDto, BcmRiskEditDto>
    {
        Task<IResult<IEnumerable<dynamic>>> GetRiskAssessmentMatrixInitial();
    }
}
