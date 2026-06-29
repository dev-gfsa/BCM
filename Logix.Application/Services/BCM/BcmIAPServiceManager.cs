using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.IAP;

namespace Logix.Application.Services.BCM
{
    public class BcmIAPServiceManager : IBcmIAPServiceManager
    {
        private readonly IBcmIapAuditScheduleAuthorService bcmIapAuditScheduleAuthorService;
        private readonly IBcmIapAuditScheduleDateService bcmIapAuditScheduleDateService;
        private readonly IBcmIapAuditTrainingAttendService bcmIapAuditTrainingAttendService;
        private readonly IBcmIapAuditCheckListService bcmIapAuditCheckListService;
        private readonly IBcmIapAuditDateService bcmIapAuditDateService;
        private readonly IBcmIapAuditPlanService bcmIapAuditPlanService;
        private readonly IBcmIapAuditscheduleService bcmIapAuditscheduleService;
        private readonly IBcmIapInternalauditorService bcmIapInternalauditorService;
        private readonly IBcmIapNcrauditorService bcmIapNcrauditorService;
        private readonly IBcmIapNonConfirmityRootCauseService bcmIapNonConfirmityRootCauseService;
        private readonly IBcmIapNonConfirmityReportService bcmIapNonConfirmityReportService;
        private readonly IBcmIapNonConfirmityCorrectiveActionService bcmIapNonConfirmityCorrectiveActionService;
        private readonly IBcmIapNonConfirmityClosingNcService bcmIapNonConfirmityClosingNcService;
        private readonly IBcmIapNcrauditorsClosingService bcmIapNcrauditorsClosingService;
        private readonly IBcmIapTrainingscheduleService bcmIapTrainingscheduleService;
        private readonly IBcmIapAuditPlanDepartmentService bcmIapAuditPlanDepartmentService;
        private readonly IBcmIapAuditPlanFunctionService bcmIapAuditPlanFunctionService;
        private readonly IBcmIapFunctionDepartmentService bcmIapFunctionDepartmentService;


        public BcmIAPServiceManager(
           IBcmIapAuditScheduleAuthorService bcmIapAuditScheduleAuthorService,
           IBcmIapAuditScheduleDateService bcmIapAuditScheduleDateService,
           IBcmIapAuditTrainingAttendService bcmIapAuditTrainingAttendService,
           IBcmIapAuditCheckListService bcmIapAuditCheckListService,
           IBcmIapAuditDateService bcmIapAuditDateService,
           IBcmIapAuditPlanService bcmIapAuditPlanService,
           IBcmIapAuditscheduleService bcmIapAuditscheduleService,
           IBcmIapInternalauditorService bcmIapInternalauditorService,
           IBcmIapNcrauditorService bcmIapNcrauditorService,
           IBcmIapNonConfirmityRootCauseService bcmIapNonConfirmityRootCauseService,
           IBcmIapNonConfirmityReportService bcmIapNonConfirmityReportService,
           IBcmIapNonConfirmityCorrectiveActionService bcmIapNonConfirmityCorrectiveActionService,
           IBcmIapNonConfirmityClosingNcService bcmIapNonConfirmityClosingNcService,
           IBcmIapNcrauditorsClosingService bcmIapNcrauditorsClosingService,
           IBcmIapTrainingscheduleService bcmIapTrainingscheduleService,
           IBcmIapAuditPlanDepartmentService bcmIapAuditPlanDepartmentService,
           IBcmIapAuditPlanFunctionService bcmIapAuditPlanFunctionService,
           IBcmIapFunctionDepartmentService bcmIapFunctionDepartmentService

         )
        {
            this.bcmIapAuditScheduleAuthorService = bcmIapAuditScheduleAuthorService;
            this.bcmIapAuditScheduleDateService = bcmIapAuditScheduleDateService;
            this.bcmIapAuditTrainingAttendService = bcmIapAuditTrainingAttendService;
            this.bcmIapAuditCheckListService = bcmIapAuditCheckListService;
            this.bcmIapAuditDateService = bcmIapAuditDateService;
            this.bcmIapAuditPlanService = bcmIapAuditPlanService;
            this.bcmIapAuditscheduleService = bcmIapAuditscheduleService;
            this.bcmIapInternalauditorService = bcmIapInternalauditorService;
            this.bcmIapNcrauditorService = bcmIapNcrauditorService;
            this.bcmIapNonConfirmityRootCauseService = bcmIapNonConfirmityRootCauseService;
            this.bcmIapNonConfirmityReportService = bcmIapNonConfirmityReportService;
            this.bcmIapNonConfirmityCorrectiveActionService = bcmIapNonConfirmityCorrectiveActionService;
            this.bcmIapNonConfirmityClosingNcService = bcmIapNonConfirmityClosingNcService;
            this.bcmIapNcrauditorsClosingService = bcmIapNcrauditorsClosingService;
            this.bcmIapTrainingscheduleService = bcmIapTrainingscheduleService;
            this.bcmIapAuditPlanDepartmentService = bcmIapAuditPlanDepartmentService;
            this.bcmIapAuditPlanFunctionService = bcmIapAuditPlanFunctionService;
            this.bcmIapFunctionDepartmentService = bcmIapFunctionDepartmentService;

        }
        public IBcmIapAuditScheduleAuthorService BcmIapAuditScheduleAuthorService => bcmIapAuditScheduleAuthorService;
        public IBcmIapAuditScheduleDateService BcmIapAuditScheduleDateService => bcmIapAuditScheduleDateService;
        public IBcmIapAuditTrainingAttendService BcmIapAuditTrainingAttendService => bcmIapAuditTrainingAttendService;
        public IBcmIapAuditCheckListService BcmIapAuditCheckListService => bcmIapAuditCheckListService;
        public IBcmIapAuditDateService BcmIapAuditDateService => bcmIapAuditDateService;
        public IBcmIapAuditPlanService BcmIapAuditPlanService => bcmIapAuditPlanService;
        public IBcmIapAuditscheduleService BcmIapAuditscheduleService => bcmIapAuditscheduleService;
        public IBcmIapInternalauditorService BcmIapInternalauditorService => bcmIapInternalauditorService;
        public IBcmIapNcrauditorService BcmIapNcrauditorService => bcmIapNcrauditorService;
        public IBcmIapNonConfirmityRootCauseService BcmIapNonConfirmityRootCauseService => bcmIapNonConfirmityRootCauseService;
        public IBcmIapNonConfirmityReportService BcmIapNonConfirmityReportService => bcmIapNonConfirmityReportService;
        public IBcmIapNonConfirmityCorrectiveActionService BcmIapNonConfirmityCorrectiveActionService => bcmIapNonConfirmityCorrectiveActionService;
        public IBcmIapNonConfirmityClosingNcService BcmIapNonConfirmityClosingNcService => bcmIapNonConfirmityClosingNcService;
        public IBcmIapNcrauditorsClosingService BcmIapNcrauditorsClosingService => bcmIapNcrauditorsClosingService;
        public IBcmIapTrainingscheduleService BcmIapTrainingscheduleService => bcmIapTrainingscheduleService;
        public IBcmIapAuditPlanDepartmentService BcmIapAuditPlanDepartmentService => bcmIapAuditPlanDepartmentService;
        public IBcmIapAuditPlanFunctionService BcmIapAuditPlanFunctionService => bcmIapAuditPlanFunctionService;
        public IBcmIapFunctionDepartmentService BcmIapFunctionDepartmentService => bcmIapFunctionDepartmentService;

    }
}

