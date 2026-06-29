using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM.CM
{
    public interface IBcmCmStagesRequestService : IGenericQueryService<BcmCmStagesRequestDto, BcmCmStagesRequest>, IGenericWriteService<BcmCmStagesRequestAddDto, BcmCmStagesRequestEditeDto>
    {
        Task<IResult<IEnumerable<BcmCmStagesRequestRepoer>>> BcmCmStagesRequestReport(CancellationToken cancellationToken = default);
    }
}
