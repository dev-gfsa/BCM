using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.IAP;

namespace Logix.Infrastructure.Repositories.BCM.IAP
{
    public class BcmIApRepositoryManager : IBcmIAPRepositoryManager
    {
        private readonly IBcmIapAuditScheduleAuthorRepository bcmIapAuditScheduleAuthorRepository;
        private readonly IBcmIapAuditScheduleDateRepository bcmIapAuditScheduleDateRepository;
        private readonly IBcmIapAuditTrainingAttendRepository bcmIapAuditTrainingAttendRepository;
        private readonly IBcmIapAuditCheckListRepository bcmIapAuditCheckListRepository;
        private readonly IBcmIapAuditDateRepository bcmIapAuditDateRepository;
        private readonly IBcmIapAuditPlanRepository bcmIapAuditPlanRepository;
        private readonly IBcmIapAuditscheduleRepository bcmIapAuditscheduleRepository;
        private readonly IBcmIapInternalauditorRepository bcmIapInternalauditorRepository;
        private readonly IBcmIapNcrauditorRepository bcmIapNcrauditorRepository;
        private readonly IBcmIapNonConfirmityRootCauseRepository bcmIapNonConfirmityRootCauseRepository;
        private readonly IBcmIapNonConfirmityReportRepository bcmIapNonConfirmityReportRepository;
        private readonly IBcmIapNonConfirmityCorrectiveActionRepository bcmIapNonConfirmityCorrectiveActionRepository;
        private readonly IBcmIapNonConfirmityClosingNcRepository bcmIapNonConfirmityClosingNcRepository;
        private readonly IBcmIapNcrauditorsClosingRepository bcmIapNcrauditorsClosingRepository;
        private readonly IBcmIapTrainingscheduleRepository bcmIapTrainingscheduleRepository;
        private readonly IBcmIapAuditPlanDepartmentRepository bcmIapAuditPlanDepartmentRepository;
        private readonly IBcmIapAuditPlanFunctionRepository bcmIapAuditPlanFunctionRepository;
        private readonly IBcmIapFunctionDepartmentRepository bcmIapFunctionDepartmentRepository;

        private readonly IUnitOfWork unitOfWork;

        public BcmIApRepositoryManager(
             IBcmIapAuditScheduleAuthorRepository bcmIapAuditScheduleAuthorRepository,
             IBcmIapAuditScheduleDateRepository bcmIapAuditScheduleDateRepository,
             IBcmIapAuditTrainingAttendRepository bcmIapAuditTrainingAttendRepository,
             IBcmIapAuditCheckListRepository bcmIapAuditCheckListRepository,
             IBcmIapAuditDateRepository bcmIapAuditDateRepository,
             IBcmIapAuditPlanRepository bcmIapAuditPlanRepository,
             IBcmIapAuditscheduleRepository bcmIapAuditscheduleRepository,
             IBcmIapInternalauditorRepository bcmIapInternalauditorRepository,
             IBcmIapNcrauditorRepository bcmIapNcrauditorRepository,
             IBcmIapNonConfirmityRootCauseRepository bcmIapNonConfirmityRootCauseRepository,
             IBcmIapNonConfirmityReportRepository bcmIapNonConfirmityReportRepository,
             IBcmIapNonConfirmityCorrectiveActionRepository bcmIapNonConfirmityCorrectiveActionRepository,
             IBcmIapNonConfirmityClosingNcRepository bcmIapNonConfirmityClosingNcRepository,
             IBcmIapNcrauditorsClosingRepository bcmIapNcrauditorsClosingRepository,
             IBcmIapTrainingscheduleRepository bcmIapTrainingscheduleRepository,
             IBcmIapAuditPlanDepartmentRepository bcmIapAuditPlanDepartmentRepository,
             IBcmIapAuditPlanFunctionRepository bcmIapAuditPlanFunctionRepository,
             IBcmIapFunctionDepartmentRepository bcmIapFunctionDepartmentRepository,
             IUnitOfWork unitOfWork
            )
        {
            this.bcmIapAuditScheduleAuthorRepository = bcmIapAuditScheduleAuthorRepository;
            this.bcmIapAuditScheduleDateRepository = bcmIapAuditScheduleDateRepository;
            this.bcmIapAuditTrainingAttendRepository = bcmIapAuditTrainingAttendRepository;
            this.bcmIapAuditCheckListRepository = bcmIapAuditCheckListRepository;
            this.bcmIapAuditDateRepository = bcmIapAuditDateRepository;
            this.bcmIapAuditPlanRepository = bcmIapAuditPlanRepository;
            this.bcmIapAuditscheduleRepository = bcmIapAuditscheduleRepository;
            this.bcmIapInternalauditorRepository = bcmIapInternalauditorRepository;
            this.bcmIapNcrauditorRepository = bcmIapNcrauditorRepository;
            this.bcmIapNonConfirmityRootCauseRepository = bcmIapNonConfirmityRootCauseRepository;
            this.bcmIapNonConfirmityReportRepository = bcmIapNonConfirmityReportRepository;
            this.bcmIapNonConfirmityCorrectiveActionRepository = bcmIapNonConfirmityCorrectiveActionRepository;
            this.bcmIapNonConfirmityClosingNcRepository = bcmIapNonConfirmityClosingNcRepository;
            this.bcmIapNcrauditorsClosingRepository = bcmIapNcrauditorsClosingRepository;
            this.bcmIapTrainingscheduleRepository = bcmIapTrainingscheduleRepository;
            this.bcmIapAuditPlanDepartmentRepository = bcmIapAuditPlanDepartmentRepository;
            this.bcmIapAuditPlanFunctionRepository = bcmIapAuditPlanFunctionRepository;
            this.bcmIapFunctionDepartmentRepository = bcmIapFunctionDepartmentRepository;
            this.unitOfWork = unitOfWork;
        }
        public IBcmIapAuditScheduleAuthorRepository BcmIapAuditScheduleAuthorRepository => bcmIapAuditScheduleAuthorRepository;
        public IBcmIapAuditScheduleDateRepository BcmIapAuditScheduleDateRepository => bcmIapAuditScheduleDateRepository;
        public IBcmIapAuditTrainingAttendRepository BcmIapAuditTrainingAttendRepository => bcmIapAuditTrainingAttendRepository;
        public IBcmIapAuditCheckListRepository BcmIapAuditCheckListRepository => bcmIapAuditCheckListRepository;
        public IBcmIapAuditDateRepository BcmIapAuditDateRepository => bcmIapAuditDateRepository;
        public IBcmIapAuditPlanRepository BcmIapAuditPlanRepository => bcmIapAuditPlanRepository;
        public IBcmIapAuditscheduleRepository BcmIapAuditscheduleRepository => bcmIapAuditscheduleRepository;
        public IBcmIapInternalauditorRepository BcmIapInternalauditorRepository => bcmIapInternalauditorRepository;
        public IBcmIapNcrauditorRepository BcmIapNcrauditorRepository => bcmIapNcrauditorRepository;
        public IBcmIapNonConfirmityRootCauseRepository BcmIapNonConfirmityRootCauseRepository => bcmIapNonConfirmityRootCauseRepository;
        public IBcmIapNonConfirmityReportRepository BcmIapNonConfirmityReportRepository => bcmIapNonConfirmityReportRepository;
        public IBcmIapNonConfirmityCorrectiveActionRepository BcmIapNonConfirmityCorrectiveActionRepository => bcmIapNonConfirmityCorrectiveActionRepository;
        public IBcmIapNonConfirmityClosingNcRepository BcmIapNonConfirmityClosingNcRepository => bcmIapNonConfirmityClosingNcRepository;
        public IBcmIapNcrauditorsClosingRepository BcmIapNcrauditorsClosingRepository => bcmIapNcrauditorsClosingRepository;
        public IBcmIapTrainingscheduleRepository BcmIapTrainingscheduleRepository => bcmIapTrainingscheduleRepository;
        public IBcmIapAuditPlanDepartmentRepository BcmIapAuditPlanDepartmentRepository => bcmIapAuditPlanDepartmentRepository;
        public IBcmIapAuditPlanFunctionRepository BcmIapAuditPlanFunctionRepository => bcmIapAuditPlanFunctionRepository;
        public IBcmIapFunctionDepartmentRepository BcmIapFunctionDepartmentRepository => bcmIapFunctionDepartmentRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;
    }

}


