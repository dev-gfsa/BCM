using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.Application.Interfaces.IServices.BCA
{
    public interface IBcmBcaCorrectiveActionMeetingAttendanceService : IGenericQueryService<BcmBcaCorrectiveActionMeetingAttendanceDto, BcmBcaCorrectiveActionMeetingAttendanceVw>, IGenericWriteService<BcmBcaCorrectiveActionMeetingAttendanceDto, BcmBcaCorrectiveActionMeetingAttendanceEditDto>
    {
        //Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default);

    }
}
