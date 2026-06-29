using Logix.Application.DTOs.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaCorrectiveActionProgressReportService : IGenericQueryService<BcmBcaCorrectiveActionProgressReportDto, BcmBcaCorrectiveActionProgressReportVw>, IGenericWriteService<BcmBcaCorrectiveActionProgressReportDto, BcmBcaCorrectiveActionProgressReportEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
