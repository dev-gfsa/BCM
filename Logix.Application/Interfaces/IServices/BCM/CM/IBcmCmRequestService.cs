using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM.CM
{
    public interface IBcmCmRequestService : IGenericQueryService<BcmCmRequestDto, BcmCmRequestVw>, IGenericWriteService<BcmCmRequestAddDto, BcmCmRequestEditDto>
    {
        Task<IResult<string>> changerequest(RequestAddDto objec, CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<BcmCmApprovalSateCharts>>> BcmCmApprovalSateCharts(CancellationToken cancellationToken = default);
        Task<IResult<IEnumerable<BcmCmStagesRequesCharts>>> BcmCmStagesRequesCharts(CancellationToken cancellationToken = default);
        Task<IResult<Boolean>> StateApproval(BcmCmStateApproval ob, CancellationToken cancellationToken = default);
        Task<IResult<RequestDetailsVw>> GetRequestDetails(long requestId, CancellationToken cancellationToken = default);
       

        Task<IResult<IEnumerable<BcmCmApprovalVw>>> GetApprovalVw(long id);

        Task<IResult<BcmCmRequestEditDto>> StateUpdate(long requsetId, long stateId,CancellationToken cancellationToken = default);
    }

}
