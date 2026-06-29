using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCA;

namespace Logix.Infrastructure.Repositories
{
    public class BcaRepositoryManager : IBcaRepositoryManager
    {
        private readonly IBcmBcaImprovementActionPlanRepository bcmBcaImprovementActionPlanRepository;
        private readonly IBcmBcaImprovementActionPlanDetailRepository bcmBcaImprovementActionPlanDetailRepository;
        private readonly IBcmBcaImprovementActionPlanReviewerRepository bcmBcaImprovementActionPlanReviewerRepository;
        private readonly IBcmBcaImprovementActionPlanPrepareRepository bcmBcaImprovementActionPlanPrepareRepository;
        private readonly IBcmBcaCorrectiveActionProgressReportRepository bcmBcaCorrectiveActionProgressReportRepository;
        private readonly IBcmBcaCorrectiveActionMeetingAttendanceRepository bcmBcaCorrectiveActionMeetingAttendanceRepository;
        private readonly IBcmBcaCorrectiveActionFormItemRepository bcmBcaCorrectiveActionFormItemRepository;
        private readonly IBcmBcaCorrectiveActionFormRepository bcmBcaCorrectiveActionFormRepository;
        private readonly IBcmBcaCorrectiveActionsReposrtDetialRepository bcmBcaCorrectiveActionsReposrtDetialRepository;

        private readonly IUnitOfWork unitOfWork;

        public BcaRepositoryManager(
             IBcmBcaImprovementActionPlanRepository bcmBcaImprovementActionPlanRepository,
             IBcmBcaImprovementActionPlanDetailRepository bcmBcaImprovementActionPlanDetailRepository,
             IBcmBcaImprovementActionPlanReviewerRepository bcmBcaImprovementActionPlanReviewerRepository,
             IBcmBcaImprovementActionPlanPrepareRepository bcmBcaImprovementActionPlanPrepareRepository,
             IBcmBcaCorrectiveActionProgressReportRepository bcmBcaCorrectiveActionProgressReportRepository,
             IBcmBcaCorrectiveActionMeetingAttendanceRepository bcmBcaCorrectiveActionMeetingAttendanceRepository,
             IBcmBcaCorrectiveActionFormItemRepository bcmBcaCorrectiveActionFormItemRepository,
             IBcmBcaCorrectiveActionFormRepository bcmBcaCorrectiveActionFormRepository,
             IBcmBcaCorrectiveActionsReposrtDetialRepository bcmBcaCorrectiveActionsReposrtDetialRepository,
             IUnitOfWork unitOfWork
            )
        {
            this.bcmBcaImprovementActionPlanRepository = bcmBcaImprovementActionPlanRepository;
            this.bcmBcaImprovementActionPlanDetailRepository = bcmBcaImprovementActionPlanDetailRepository;
            this.bcmBcaImprovementActionPlanReviewerRepository = bcmBcaImprovementActionPlanReviewerRepository;
            this.bcmBcaImprovementActionPlanPrepareRepository = bcmBcaImprovementActionPlanPrepareRepository;
            this.bcmBcaCorrectiveActionProgressReportRepository = bcmBcaCorrectiveActionProgressReportRepository;
            this.bcmBcaCorrectiveActionMeetingAttendanceRepository = bcmBcaCorrectiveActionMeetingAttendanceRepository;
            this.bcmBcaCorrectiveActionFormItemRepository = bcmBcaCorrectiveActionFormItemRepository;
            this.bcmBcaCorrectiveActionFormRepository = bcmBcaCorrectiveActionFormRepository;
            this.bcmBcaCorrectiveActionsReposrtDetialRepository = bcmBcaCorrectiveActionsReposrtDetialRepository;
            this.unitOfWork = unitOfWork;
        }
        public IBcmBcaImprovementActionPlanRepository BcmBcaImprovementActionPlanRepository => bcmBcaImprovementActionPlanRepository;
        public IBcmBcaImprovementActionPlanDetailRepository BcmBcaImprovementActionPlanDetailRepository => bcmBcaImprovementActionPlanDetailRepository;
        public IBcmBcaImprovementActionPlanReviewerRepository BcmBcaImprovementActionPlanReviewerRepository => bcmBcaImprovementActionPlanReviewerRepository;
        public IBcmBcaImprovementActionPlanPrepareRepository BcmBcaImprovementActionPlanPrepareRepository => bcmBcaImprovementActionPlanPrepareRepository;
        public IBcmBcaCorrectiveActionProgressReportRepository BcmBcaCorrectiveActionProgressReportRepository => bcmBcaCorrectiveActionProgressReportRepository;
        public IBcmBcaCorrectiveActionMeetingAttendanceRepository BcmBcaCorrectiveActionMeetingAttendanceRepository => bcmBcaCorrectiveActionMeetingAttendanceRepository;
        public IBcmBcaCorrectiveActionFormItemRepository BcmBcaCorrectiveActionFormItemRepository => bcmBcaCorrectiveActionFormItemRepository;
        public IBcmBcaCorrectiveActionFormRepository BcmBcaCorrectiveActionFormRepository => bcmBcaCorrectiveActionFormRepository;
        public IBcmBcaCorrectiveActionsReposrtDetialRepository BcmBcaCorrectiveActionsReposrtDetialRepository => bcmBcaCorrectiveActionsReposrtDetialRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;
    }


}
