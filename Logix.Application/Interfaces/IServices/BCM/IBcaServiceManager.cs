using Logix.Application.Interfaces.IServices.BCA;

namespace Logix.Application.Interfaces.IServices
{
    public interface IBcaServiceManager
    {
        IBcmBcaImprovementActionPlanService BcmBcaImprovementActionPlanService { get; }
        IBcmBcaImprovementActionPlanDetailService BcmBcaImprovementActionPlanDetailService { get; }
        IBcmBcaImprovementActionPlanReviewerService BcmBcaImprovementActionPlanReviewerService { get; }
        IBcmBcaImprovementActionPlanPrepareService BcmBcaImprovementActionPlanPrepareService { get; }
        IBcmBcaCorrectiveActionProgressReportService BcmBcaCorrectiveActionProgressReportService { get; }
        IBcmBcaCorrectiveActionMeetingAttendanceService BcmBcaCorrectiveActionMeetingAttendanceService { get; }
        IBcmBcaCorrectiveActionFormItemService BcmBcaCorrectiveActionFormItemService { get; }
        IBcmBcaCorrectiveActionFormService BcmBcaCorrectiveActionFormService { get; }
        IBcmBcaCorrectiveActionsReposrtDetialService BcmBcaCorrectiveActionsReposrtDetialService { get; }

    }

}
