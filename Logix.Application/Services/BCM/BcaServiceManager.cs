using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCA;

namespace Logix.Application.Services
{
    public class BcaServiceManager : IBcaServiceManager
    {
        private readonly IBcmBcaImprovementActionPlanService bcmBcaImprovementActionPlanService;
        private readonly IBcmBcaImprovementActionPlanDetailService bcmBcaImprovementActionPlanDetailService;
        private readonly IBcmBcaImprovementActionPlanReviewerService bcmBcaImprovementActionPlanReviewerService;
        private readonly IBcmBcaImprovementActionPlanPrepareService bcmBcaImprovementActionPlanPrepareService;
        private readonly IBcmBcaCorrectiveActionProgressReportService bcmBcaCorrectiveActionProgressReportService;
        private readonly IBcmBcaCorrectiveActionMeetingAttendanceService bcmBcaCorrectiveActionMeetingAttendanceService;
        private readonly IBcmBcaCorrectiveActionFormItemService bcmBcaCorrectiveActionFormItemService;
        private readonly IBcmBcaCorrectiveActionFormService bcmBcaCorrectiveActionFormService;
        private readonly IBcmBcaCorrectiveActionsReposrtDetialService bcmBcaCorrectiveActionsReposrtDetialService;


        public BcaServiceManager(
           IBcmBcaImprovementActionPlanService bcmBcaImprovementActionPlanService,
           IBcmBcaImprovementActionPlanDetailService bcmBcaImprovementActionPlanDetailService,
           IBcmBcaImprovementActionPlanReviewerService bcmBcaImprovementActionPlanReviewerService,
           IBcmBcaImprovementActionPlanPrepareService bcmBcaImprovementActionPlanPrepareService,
           IBcmBcaCorrectiveActionProgressReportService bcmBcaCorrectiveActionProgressReportService,
           IBcmBcaCorrectiveActionMeetingAttendanceService bcmBcaCorrectiveActionMeetingAttendanceService,
           IBcmBcaCorrectiveActionFormItemService bcmBcaCorrectiveActionFormItemService,
           IBcmBcaCorrectiveActionFormService bcmBcaCorrectiveActionFormService,
           IBcmBcaCorrectiveActionsReposrtDetialService bcmBcaCorrectiveActionsReposrtDetialService



         )
        {
            this.bcmBcaImprovementActionPlanService = bcmBcaImprovementActionPlanService;
            this.bcmBcaImprovementActionPlanDetailService = bcmBcaImprovementActionPlanDetailService;
            this.bcmBcaImprovementActionPlanReviewerService = bcmBcaImprovementActionPlanReviewerService;
            this.bcmBcaImprovementActionPlanPrepareService = bcmBcaImprovementActionPlanPrepareService;
            this.bcmBcaCorrectiveActionProgressReportService = bcmBcaCorrectiveActionProgressReportService;
            this.bcmBcaCorrectiveActionMeetingAttendanceService = bcmBcaCorrectiveActionMeetingAttendanceService;
            this.bcmBcaCorrectiveActionFormItemService = bcmBcaCorrectiveActionFormItemService;
            this.bcmBcaCorrectiveActionFormService = bcmBcaCorrectiveActionFormService;
            this.bcmBcaCorrectiveActionsReposrtDetialService = bcmBcaCorrectiveActionsReposrtDetialService;

        }
        public IBcmBcaImprovementActionPlanService BcmBcaImprovementActionPlanService => bcmBcaImprovementActionPlanService;
        public IBcmBcaImprovementActionPlanDetailService BcmBcaImprovementActionPlanDetailService => bcmBcaImprovementActionPlanDetailService;
        public IBcmBcaImprovementActionPlanReviewerService BcmBcaImprovementActionPlanReviewerService => bcmBcaImprovementActionPlanReviewerService;
        public IBcmBcaImprovementActionPlanPrepareService BcmBcaImprovementActionPlanPrepareService => bcmBcaImprovementActionPlanPrepareService;
        public IBcmBcaCorrectiveActionProgressReportService BcmBcaCorrectiveActionProgressReportService => bcmBcaCorrectiveActionProgressReportService;
        public IBcmBcaCorrectiveActionMeetingAttendanceService BcmBcaCorrectiveActionMeetingAttendanceService => bcmBcaCorrectiveActionMeetingAttendanceService;
        public IBcmBcaCorrectiveActionFormItemService BcmBcaCorrectiveActionFormItemService => bcmBcaCorrectiveActionFormItemService;
        public IBcmBcaCorrectiveActionFormService BcmBcaCorrectiveActionFormService => bcmBcaCorrectiveActionFormService;
        public IBcmBcaCorrectiveActionsReposrtDetialService BcmBcaCorrectiveActionsReposrtDetialService => bcmBcaCorrectiveActionsReposrtDetialService;

    }

}
