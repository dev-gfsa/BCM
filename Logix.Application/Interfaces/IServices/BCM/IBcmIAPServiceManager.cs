using Logix.Application.Interfaces.IServices.BCM.IAP;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBcmIAPServiceManager
    {
        IBcmIapAuditScheduleAuthorService BcmIapAuditScheduleAuthorService { get; }
        IBcmIapAuditScheduleDateService BcmIapAuditScheduleDateService { get; }
        IBcmIapAuditTrainingAttendService BcmIapAuditTrainingAttendService { get; }
        IBcmIapAuditCheckListService BcmIapAuditCheckListService { get; }
        IBcmIapAuditDateService BcmIapAuditDateService { get; }
        IBcmIapAuditPlanService BcmIapAuditPlanService { get; }
        IBcmIapAuditscheduleService BcmIapAuditscheduleService { get; }
        IBcmIapInternalauditorService BcmIapInternalauditorService { get; }
        IBcmIapNcrauditorService BcmIapNcrauditorService { get; }
        IBcmIapNonConfirmityCorrectiveActionService BcmIapNonConfirmityCorrectiveActionService { get; }
        IBcmIapNonConfirmityReportService BcmIapNonConfirmityReportService { get; }
        IBcmIapNonConfirmityRootCauseService BcmIapNonConfirmityRootCauseService { get; }
        IBcmIapNonConfirmityClosingNcService BcmIapNonConfirmityClosingNcService { get; }
        IBcmIapNcrauditorsClosingService BcmIapNcrauditorsClosingService { get; }
        IBcmIapTrainingscheduleService BcmIapTrainingscheduleService { get; }
        IBcmIapAuditPlanDepartmentService BcmIapAuditPlanDepartmentService { get; }
        IBcmIapAuditPlanFunctionService BcmIapAuditPlanFunctionService { get; }
        IBcmIapFunctionDepartmentService BcmIapFunctionDepartmentService { get; }

    }
}
