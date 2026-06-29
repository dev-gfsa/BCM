using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaMMRService : IGenericQueryService<BcmBiaMMRDto, BcmBiaMMR>, IGenericWriteService<BcmBiaMMRAddDto, BcmBiaMMREditDto> //BiaMMR 
    {
        Task<IResult<BcmBiaMMRAddFromBiaAssessmentDto>> AddFromBiaAssessment(BcmBiaMMRAddFromBiaAssessmentDto entity, CancellationToken cancellationToken = default);

    }

}
