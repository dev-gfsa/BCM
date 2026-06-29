using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaAssessmentService : IGenericQueryService<BcmBiaAssessmentDto, BcmBiaAssessment>, IGenericWriteService<BcmBiaAssessmentAddDto, BcmBiaAssessmentEditDto> //BiaAssessment 
    {
        Task<IResult<IEnumerable<BIAStateGraphs>>> BIAStateGraphs(CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<BIAClassGraphs>>> BIAClassGraphs(CancellationToken cancellationToken = default);

        Task<IResult<IEnumerable<BIACategoryGraphs>>> BIACategoryGraphs(CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<BIADepartmentGraphs>>> BIADepartmentGraphs(CancellationToken cancellationToken = default);


    }

}
