using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCA;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IBcaRepositoryManager
    {
        IBcmBcaImprovementActionPlanRepository BcmBcaImprovementActionPlanRepository { get; }
        IBcmBcaImprovementActionPlanDetailRepository BcmBcaImprovementActionPlanDetailRepository { get; }
        IBcmBcaImprovementActionPlanReviewerRepository BcmBcaImprovementActionPlanReviewerRepository { get; }
        IBcmBcaImprovementActionPlanPrepareRepository BcmBcaImprovementActionPlanPrepareRepository { get; }
        IBcmBcaCorrectiveActionProgressReportRepository BcmBcaCorrectiveActionProgressReportRepository { get; }
        IBcmBcaCorrectiveActionMeetingAttendanceRepository BcmBcaCorrectiveActionMeetingAttendanceRepository { get; }
        IBcmBcaCorrectiveActionFormItemRepository BcmBcaCorrectiveActionFormItemRepository { get; }
        IBcmBcaCorrectiveActionFormRepository BcmBcaCorrectiveActionFormRepository { get; }
        IBcmBcaCorrectiveActionsReposrtDetialRepository BcmBcaCorrectiveActionsReposrtDetialRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }

}
