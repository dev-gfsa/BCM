using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskMatrixService : IGenericQueryService<BcmRiskMatrixDto, BcmRiskMatrixVw>, IGenericWriteService<BcmRiskMatrixDto, BcmRiskMatrixEditDto>
    {
        Task<IResult<IEnumerable<dynamic>>> GetRiskAssessmentMatrixAfter();
        Task<IResult<IEnumerable<dynamic>>> GetRiskRiskSummery();
    }
}

