using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;

namespace Logix.Infrastructure.Repositories.BCM.Exercises
{
    public class BCMExercisesManagerRepository : IBCMExercisesManagerRepository
    {
        private readonly IBcmEtExerciseRepository _bcmEtExerciseRepository;
        private readonly IBcmEtTestsTypeRepository _bcmEtTestsTypeRepository;
        private readonly IBcmEtParticipanetsVendorRepository _bcmEtParticipanetsVendorRepository;
        private readonly IBcmEtExercisesSuccessCriterionRepository _bcmEtExercisesSuccessCriterionRepository;
        private readonly IBcmEtRelatedBcpRepository _bcmEtRelatedBcpRepository;
        private readonly IBcmEtExercisesReportRepository _bcmEtExercisesReportRepository;
        private readonly IBcmEtExercisesRecordRepository _bcmEtExercisesRecordRepository;
        private readonly IBcmEtTableTopTestMethodRepository _bcmEtTableTopTestMethodRepository;
        private readonly IBcmEtTableTopPersonsInvolvedRepository _bcmEtTableTopPersonsInvolvedRepository;
        private readonly IBcmEtExercisesTestCalenderRepository _bcmEtExercisesTestCalenderRepository;
        private readonly IBcmEtTimeExercisesTestCalenderRepository _bcmEtTimeExercisesTestCalenderRepository;
        private readonly IBcmEtTableTopMethodDeficiencyRepository _bcmEtTableTopMethodDeficiencyRepository;
        private readonly IBcmEtTableTopMethodVerificationRepository _bcmEtTableTopMethodVerificationRepository;
        private readonly IBcmEtTableTopMethodReviewCommentRepository _bcmEtTableTopMethodReviewCommentRepository;
        private readonly IBcmEtTableTopRecoveryPlanRepository _bcmEtTableTopRecoveryPlanRepository;
        private readonly IBcmEtSimulationTestMethodRepository _bcmEtSimulationTestMethodRepository;
        private readonly IBcmEtRolePlayOutTeamRepository _bcmEtRolePlayOutTeamRepository;
        private readonly IBcmEtControlActionTeamRepository _bcmEtControlActionTeamRepository;
        private readonly IBcmEtRecoveryTeamRepository _bcmEtRecoveryTeamRepository;
        private readonly IBcmEtExternalDependencyRepository _bcmEtExternalDependencyRepository;
        private readonly IBcmEtSequenceActionSimulationRepository _bcmEtSequenceActionSimulationRepository;
        private readonly IBcmEtAnalysisSimulationRepository _bcmEtAnalysisSimulationRepository;
        private readonly IBcmEtLessonsLearnedRepository _bcmEtLessonsLearnedRepository;
        private readonly IBcmEtSimTestChangeRecommendationRepository _bcmEtSimTestChangeRecommendationRepository;
        private readonly IBcmEtSimtestReviewCommentRepository _bcmEtSimtestReviewCommentRepository;
        private readonly IBcmEtCheckListExerciseMethodRepository _bcmEtCheckListExerciseMethodRepository;
        private readonly IBcmEtCheckListItemRepository _bcmEtCheckListItemRepository;
        private readonly IBcmEtCheckListExerciseChangeRecommendationRepository _bcmEtCheckListExerciseChangeRecommendationRepository;
        private readonly IBcmEtCheckListExerciseReviewCommentRepository _bcmEtCheckListExerciseReviewCommentRepository;
        private readonly IBcmEtCallTreeExerciseMethodRepository _bcmEtCallTreeExerciseMethodRepository;
        private readonly IBcmEtCallTreeExerciseListumRepository _bcmEtCallTreeExerciseListumRepository;
        private readonly IBcmEtCallTreeExerciseListBRepository _bcmEtCallTreeExerciseListBRepository;
        private readonly IBcmEtCallTreeReviewCommentRepository _bcmEtCallTreeReviewCommentRepository;
        private readonly IBcmEtCalenderYearRepository _bcmEtCalenderYearRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BCMExercisesManagerRepository(IUnitOfWork unitOfWork,
            IBcmEtExerciseRepository bcmEtExerciseRepository
            , IBcmEtTestsTypeRepository bcmEtTestsTypeRepository
            , IBcmEtParticipanetsVendorRepository bcmEtParticipanetsVendorRepository
            , IBcmEtExercisesSuccessCriterionRepository bcmEtExercisesSuccessCriterionRepository
            , IBcmEtRelatedBcpRepository bcmEtRelatedBcpRepository
            , IBcmEtExercisesReportRepository bcmEtExercisesReportRepository
            , IBcmEtExercisesRecordRepository bcmEtExercisesRecordRepository
            , IBcmEtTableTopTestMethodRepository bcmEtTableTopTestMethodRepository
            , IBcmEtTableTopPersonsInvolvedRepository bcmEtTableTopPersonsInvolvedRepository
            , IBcmEtExercisesTestCalenderRepository bcmEtExercisesTestCalenderRepository
            , IBcmEtTimeExercisesTestCalenderRepository bcmEtTimeExercisesTestCalenderRepository,
            IBcmEtTableTopMethodDeficiencyRepository bcmEtTableTopMethodDeficiencyRepository,
            IBcmEtTableTopMethodVerificationRepository bcmEtTableTopMethodVerificationRepository,
            IBcmEtTableTopMethodReviewCommentRepository bcmEtTableTopMethodReviewCommentRepository,
            IBcmEtTableTopRecoveryPlanRepository bcmEtTableTopRecoveryPlanRepository,
            IBcmEtSimulationTestMethodRepository bcmEtSimulationTestMethodRepository,
            IBcmEtRolePlayOutTeamRepository bcmEtRolePlayOutTeamRepository,
            IBcmEtControlActionTeamRepository bcmEtControlActionTeamRepository,
            IBcmEtRecoveryTeamRepository bcmEtRecoveryTeamRepository,
            IBcmEtExternalDependencyRepository bcmEtExternalDependencyRepository,
            IBcmEtSequenceActionSimulationRepository bcmEtSequenceActionSimulationRepository,
            IBcmEtAnalysisSimulationRepository bcmEtAnalysisSimulationRepository,
            IBcmEtLessonsLearnedRepository bcmEtLessonsLearnedRepository,
            IBcmEtSimTestChangeRecommendationRepository bcmEtSimTestChangeRecommendationRepository,
            IBcmEtSimtestReviewCommentRepository bcmEtSimtestReviewCommentRepository,
            IBcmEtCheckListExerciseMethodRepository bcmEtCheckListExerciseMethodRepository,
            IBcmEtCheckListItemRepository bcmEtCheckListItemRepository,
            IBcmEtCheckListExerciseChangeRecommendationRepository bcmEtCheckListExerciseChangeRecommendationRepository,
            IBcmEtCheckListExerciseReviewCommentRepository bcmEtCheckListExerciseReviewCommentRepository,
            IBcmEtCallTreeExerciseMethodRepository bcmEtCallTreeExerciseMethodRepository,
            IBcmEtCallTreeExerciseListumRepository bcmEtCallTreeExerciseListumRepository,
            IBcmEtCallTreeExerciseListBRepository bcmEtCallTreeExerciseListBRepository,
            IBcmEtCallTreeReviewCommentRepository bcmEtCallTreeReviewCommentRepository,
            IBcmEtCalenderYearRepository bcmEtCalenderYearRepository)
        {
            this._unitOfWork = unitOfWork;
            this._bcmEtExerciseRepository = bcmEtExerciseRepository;
            this._bcmEtTestsTypeRepository = bcmEtTestsTypeRepository;
            this._bcmEtParticipanetsVendorRepository = bcmEtParticipanetsVendorRepository;
            this._bcmEtExercisesSuccessCriterionRepository = bcmEtExercisesSuccessCriterionRepository;
            this._bcmEtRelatedBcpRepository = bcmEtRelatedBcpRepository;
            this._bcmEtExercisesReportRepository = bcmEtExercisesReportRepository;
            this._bcmEtExercisesRecordRepository = bcmEtExercisesRecordRepository;
            this._bcmEtTableTopTestMethodRepository = bcmEtTableTopTestMethodRepository;
            this._bcmEtTableTopPersonsInvolvedRepository = bcmEtTableTopPersonsInvolvedRepository;
            this._bcmEtExercisesTestCalenderRepository = bcmEtExercisesTestCalenderRepository;
            this._bcmEtTimeExercisesTestCalenderRepository = bcmEtTimeExercisesTestCalenderRepository;
            this._bcmEtTableTopMethodDeficiencyRepository = bcmEtTableTopMethodDeficiencyRepository;
            this._bcmEtTableTopMethodVerificationRepository = bcmEtTableTopMethodVerificationRepository;
            this._bcmEtTableTopMethodReviewCommentRepository = bcmEtTableTopMethodReviewCommentRepository;
            this._bcmEtTableTopRecoveryPlanRepository = bcmEtTableTopRecoveryPlanRepository;
            this._bcmEtSimulationTestMethodRepository = bcmEtSimulationTestMethodRepository;
            this._bcmEtRolePlayOutTeamRepository = bcmEtRolePlayOutTeamRepository;
            this._bcmEtControlActionTeamRepository = bcmEtControlActionTeamRepository;
            this._bcmEtRecoveryTeamRepository = bcmEtRecoveryTeamRepository;
            this._bcmEtExternalDependencyRepository = bcmEtExternalDependencyRepository;
            this._bcmEtSequenceActionSimulationRepository = bcmEtSequenceActionSimulationRepository;
            this._bcmEtAnalysisSimulationRepository = bcmEtAnalysisSimulationRepository;
            this._bcmEtLessonsLearnedRepository = bcmEtLessonsLearnedRepository;
            this._bcmEtSimTestChangeRecommendationRepository = bcmEtSimTestChangeRecommendationRepository;
            this._bcmEtSimtestReviewCommentRepository = bcmEtSimtestReviewCommentRepository;
            this._bcmEtCheckListExerciseMethodRepository = bcmEtCheckListExerciseMethodRepository;
            this._bcmEtCheckListItemRepository = bcmEtCheckListItemRepository;
            this._bcmEtCheckListExerciseChangeRecommendationRepository = bcmEtCheckListExerciseChangeRecommendationRepository;
            this._bcmEtCheckListExerciseReviewCommentRepository = bcmEtCheckListExerciseReviewCommentRepository;
            this._bcmEtCallTreeExerciseMethodRepository = bcmEtCallTreeExerciseMethodRepository;
            this._bcmEtCallTreeExerciseListumRepository = bcmEtCallTreeExerciseListumRepository;
            this._bcmEtCallTreeExerciseListBRepository = bcmEtCallTreeExerciseListBRepository;
            this._bcmEtCallTreeReviewCommentRepository = bcmEtCallTreeReviewCommentRepository;
            _bcmEtCalenderYearRepository = bcmEtCalenderYearRepository;
        }

        public IBcmEtExerciseRepository BcmEtExerciseRepository => _bcmEtExerciseRepository;

        public IUnitOfWork UnitOfWork => _unitOfWork;

        public IBcmEtTestsTypeRepository BcmEtTestsTypeRepository => _bcmEtTestsTypeRepository;

        public IBcmEtParticipanetsVendorRepository BcmEtParticipanetsVendorRepository => _bcmEtParticipanetsVendorRepository;

        public IBcmEtExercisesSuccessCriterionRepository BcmEtExercisesSuccessCriterionRepository => _bcmEtExercisesSuccessCriterionRepository;

        public IBcmEtRelatedBcpRepository BcmEtRelatedBcpRepository => _bcmEtRelatedBcpRepository;

        public IBcmEtExercisesReportRepository BcmEtExercisesReportRepository => _bcmEtExercisesReportRepository;

        public IBcmEtExercisesRecordRepository BcmEtExercisesRecordRepository => _bcmEtExercisesRecordRepository;

        public IBcmEtTableTopTestMethodRepository BcmEtTableTopTestMethodRepository => _bcmEtTableTopTestMethodRepository;

        public IBcmEtTableTopPersonsInvolvedRepository BcmEtTableTopPersonsInvolvedRepository => _bcmEtTableTopPersonsInvolvedRepository;

        public IBcmEtExercisesTestCalenderRepository BcmEtExercisesTestCalenderRepository => _bcmEtExercisesTestCalenderRepository;

        public IBcmEtTimeExercisesTestCalenderRepository BcmEtTimeExercisesTestCalenderRepository => _bcmEtTimeExercisesTestCalenderRepository;

        public IBcmEtTableTopMethodDeficiencyRepository BcmEtTableTopMethodDeficiencyRepository => _bcmEtTableTopMethodDeficiencyRepository;

        public IBcmEtTableTopMethodVerificationRepository BcmEtTableTopMethodVerificationRepository => _bcmEtTableTopMethodVerificationRepository;

        public IBcmEtTableTopMethodReviewCommentRepository BcmEtTableTopMethodReviewCommentRepository => _bcmEtTableTopMethodReviewCommentRepository;

        public IBcmEtTableTopRecoveryPlanRepository BcmEtTableTopRecoveryPlanRepository => _bcmEtTableTopRecoveryPlanRepository;

        public IBcmEtSimulationTestMethodRepository BcmEtSimulationTestMethodRepository => _bcmEtSimulationTestMethodRepository;

        public IBcmEtRolePlayOutTeamRepository BcmEtRolePlayOutTeamRepository => _bcmEtRolePlayOutTeamRepository;

        public IBcmEtControlActionTeamRepository BcmEtControlActionTeamRepository => _bcmEtControlActionTeamRepository;

        public IBcmEtRecoveryTeamRepository BcmEtRecoveryTeamRepository => _bcmEtRecoveryTeamRepository;

        public IBcmEtExternalDependencyRepository BcmEtExternalDependencyRepository => _bcmEtExternalDependencyRepository;

        public IBcmEtSequenceActionSimulationRepository BcmEtSequenceActionSimulationRepository => _bcmEtSequenceActionSimulationRepository;

        public IBcmEtAnalysisSimulationRepository BcmEtAnalysisSimulationRepository => _bcmEtAnalysisSimulationRepository;

        public IBcmEtLessonsLearnedRepository BcmEtLessonsLearnedRepository => _bcmEtLessonsLearnedRepository;

        public IBcmEtSimTestChangeRecommendationRepository BcmEtSimTestChangeRecommendationRepository => _bcmEtSimTestChangeRecommendationRepository;

        public IBcmEtSimtestReviewCommentRepository BcmEtSimtestReviewCommentRepository => _bcmEtSimtestReviewCommentRepository;

        public IBcmEtCheckListExerciseMethodRepository BcmEtCheckListExerciseMethodRepository => _bcmEtCheckListExerciseMethodRepository;

        public IBcmEtCheckListItemRepository BcmEtCheckListItemRepository => _bcmEtCheckListItemRepository;

        public IBcmEtCheckListExerciseChangeRecommendationRepository BcmEtCheckListExerciseChangeRecommendationRepository => _bcmEtCheckListExerciseChangeRecommendationRepository;

        public IBcmEtCheckListExerciseReviewCommentRepository BcmEtCheckListExerciseReviewCommentRepository => _bcmEtCheckListExerciseReviewCommentRepository;

        public IBcmEtCallTreeExerciseMethodRepository BcmEtCallTreeExerciseMethodRepository => _bcmEtCallTreeExerciseMethodRepository;

        public IBcmEtCallTreeExerciseListumRepository BcmEtCallTreeExerciseListumRepository => _bcmEtCallTreeExerciseListumRepository;

        public IBcmEtCallTreeExerciseListBRepository BcmEtCallTreeExerciseListBRepository => _bcmEtCallTreeExerciseListBRepository;

        public IBcmEtCallTreeReviewCommentRepository bcmEtCallTreeReviewCommentRepository => _bcmEtCallTreeReviewCommentRepository;

        public IBcmEtCalenderYearRepository BcmEtCalenderYearRepository => _bcmEtCalenderYearRepository;
    }
}
