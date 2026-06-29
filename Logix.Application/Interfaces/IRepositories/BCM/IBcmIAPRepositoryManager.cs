using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.IAP;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBcmIAPRepositoryManager
    {
        IBcmIapAuditScheduleAuthorRepository BcmIapAuditScheduleAuthorRepository { get; }
        IBcmIapAuditScheduleDateRepository BcmIapAuditScheduleDateRepository { get; }
        IBcmIapAuditTrainingAttendRepository BcmIapAuditTrainingAttendRepository { get; }
        IBcmIapAuditCheckListRepository BcmIapAuditCheckListRepository { get; }
        IBcmIapAuditDateRepository BcmIapAuditDateRepository { get; }
        IBcmIapAuditPlanRepository BcmIapAuditPlanRepository { get; }
        IBcmIapAuditscheduleRepository BcmIapAuditscheduleRepository { get; }
        IBcmIapInternalauditorRepository BcmIapInternalauditorRepository { get; }
        IBcmIapNcrauditorRepository BcmIapNcrauditorRepository { get; }
        IBcmIapNonConfirmityRootCauseRepository BcmIapNonConfirmityRootCauseRepository { get; }
        IBcmIapNonConfirmityReportRepository BcmIapNonConfirmityReportRepository { get; }
        IBcmIapNonConfirmityCorrectiveActionRepository BcmIapNonConfirmityCorrectiveActionRepository { get; }
        IBcmIapNonConfirmityClosingNcRepository BcmIapNonConfirmityClosingNcRepository { get; }
        IBcmIapNcrauditorsClosingRepository BcmIapNcrauditorsClosingRepository { get; }
        IBcmIapTrainingscheduleRepository BcmIapTrainingscheduleRepository { get; }
        IBcmIapAuditPlanDepartmentRepository BcmIapAuditPlanDepartmentRepository { get; }
        IBcmIapAuditPlanFunctionRepository BcmIapAuditPlanFunctionRepository { get; }
        IBcmIapFunctionDepartmentRepository BcmIapFunctionDepartmentRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }

}
