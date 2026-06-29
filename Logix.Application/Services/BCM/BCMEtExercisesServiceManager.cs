using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.Excersise;
using Logix.Application.Interfaces.IServices.BCM.Exercises;

namespace Logix.Application.Services.BCM
{
    public class BCMEtExercisesServiceManager : IBCMEtExercisesServiceManager
    {
        private readonly IBcmEtExerciseService _bcmEtExerciseService;
        private readonly IBcmEtTestsTypeService _bcmEtTestsTypeService;
        private readonly IBcmEtParticipanetsVendorService _bcmEtParticipanetsVendorService;
        private readonly IBcmEtExercisesSuccessCriterionService _bcmEtExercisesSuccessCriterionService;
        private readonly IBcmEtRelatedBcpService _bcmEtRelatedBcpService;
        private readonly IBcmEtExercisesReportService _bcmEtExercisesReportService;
        private readonly IBcmEtExercisesRecordService _bcmEtExercisesRecordService;
        private readonly IBcmEtTableTopTestMethodService _bcmEtTableTopTestMethodService;
        private readonly IBcmEtTableTopPersonsInvolvedService _bcmEtTableTopPersonsInvolvedService;
        private readonly IBcmEtTableTopRecoveryPlanService _bcmEtTableTopRecoveryPlanService;
        private readonly IBcmEtExercisesTestCalenderService _bcmEtExercisesTestCalenderService;
        private readonly IBcmEtTableTopMethodDeficiencyService _bcmEtTableTopMethodDeficiencyService;
        private readonly IBcmEtTableTopMethodVerificationService _bcmEtTableTopMethodVerificationService;
        private readonly IBcmEtTableTopMethodReviewCommentService _bcmEtTableTopMethodReviewCommentService;
        private readonly IBcmEtSimulationTestMethodService _bcmEtSimulationTestMethodService;
        private readonly IBcmEtRolePlayOutTeamService _bcmEtRolePlayOutTeamService;
        private readonly IBcmEtControlActionTeamService _bcmEtControlActionTeamService;
        private readonly IBcmEtRecoveryTeamService _bcmEtRecoveryTeamService;
        private readonly IBcmEtExternalDependencyService _bcmEtExternalDependencyService;
        private readonly IBcmEtSequenceActionSimulationService _bcmEtSequenceActionSimulationService;
        private readonly IBcmEtAnalysisSimulationService _bcmEtAnalysisSimulationService;
        private readonly IBcmEtLessonsLearnedService _bcmEtLessonsLearnedService;
        private readonly IBcmEtSimTestChangeRecommendationService _bcmEtSimTestChangeRecommendationService;
        private readonly IBcmEtSimtestReviewCommentService _bcmEtSimtestReviewCommentService;
        private readonly IBcmEtCheckListExerciseMethodService _bcmEtCheckListExerciseMethodService;
        private readonly IBcmEtCheckListItemService _bcmEtCheckListItemService;
        private readonly IBcmEtCheckListExerciseChangeRecommendationService _bcmEtCheckListExerciseChangeRecommendationService;
        private readonly IBcmEtCheckListExerciseReviewCommentService _bcmEtCheckListExerciseReviewCommentService;
        private readonly IBcmEtCallTreeExerciseMethodService _bcmEtCallTreeExerciseMethodService;
        private readonly IBcmEtCallTreeExerciseListumService _bcmEtCallTreeExerciseListumService;
        private readonly IBcmEtCallTreeExerciseListBService _bcmEtCallTreeExerciseListBService;
        private readonly IBcmEtCallTreeReviewCommentService _bcmEtCallTreeReviewCommentService;
        private readonly IBcmEtCalenderYearService _bcmEtCalenderYearService;


        public BCMEtExercisesServiceManager(IBcmEtExerciseService bcmEtExerciseService
            , IBcmEtTestsTypeService bcmEtTestsTypeService
            , IBcmEtParticipanetsVendorService bcmEtParticipanetsVendorService
            , IBcmEtExercisesSuccessCriterionService bcmEtExercisesSuccessCriterionService,
            IBcmEtRelatedBcpService bcmEtRelatedBcpService,
            IBcmEtExercisesReportService bcmEtExercisesReportService,
            IBcmEtExercisesRecordService bcmEtExercisesRecordService,
            IBcmEtTableTopTestMethodService bcmEtTableTopTestMethodService,
            IBcmEtTableTopPersonsInvolvedService bcmEtTableTopPersonsInvolvedService,
            IBcmEtExercisesTestCalenderService bcmEtExercisesTestCalenderService,
            IBcmEtTableTopMethodDeficiencyService bcmEtTableTopMethodDeficiencyService,
            IBcmEtTableTopMethodVerificationService bcmEtTableTopMethodVerificationService,
            IBcmEtTableTopMethodReviewCommentService bcmEtTableTopMethodReviewCommentService,
            IBcmEtTableTopRecoveryPlanService bcmEtTableTopRecoveryPlanService,
            IBcmEtSimulationTestMethodService bcmEtSimulationTestMethodService,
            IBcmEtRolePlayOutTeamService bcmEtRolePlayOutTeamService,
            IBcmEtControlActionTeamService bcmEtControlActionTeamService,
            IBcmEtRecoveryTeamService bcmEtRecoveryTeamService,
            IBcmEtExternalDependencyService bcmEtExternalDependencyService,
            IBcmEtSequenceActionSimulationService bcmEtSequenceActionSimulationService,
            IBcmEtAnalysisSimulationService bcmEtAnalysisSimulationService,
            IBcmEtLessonsLearnedService bcmEtLessonsLearnedService,
            IBcmEtSimTestChangeRecommendationService bcmEtSimTestChangeRecommendationService,
            IBcmEtSimtestReviewCommentService bcmEtSimtestReviewCommentService,
            IBcmEtCheckListExerciseMethodService bcmEtCheckListExerciseMethodService,
            IBcmEtCheckListItemService bcmEtCheckListItemService,
            IBcmEtCheckListExerciseChangeRecommendationService bcmEtCheckListExerciseChangeRecommendationService,
            IBcmEtCheckListExerciseReviewCommentService bcmEtCheckListExerciseReviewCommentService,
            IBcmEtCallTreeExerciseMethodService bcmEtCallTreeExerciseMethodService,
            IBcmEtCallTreeExerciseListumService bcmEtCallTreeExerciseListumService,
            IBcmEtCallTreeExerciseListBService bcmEtCallTreeExerciseListBService,
            IBcmEtCallTreeReviewCommentService bcmEtCallTreeReviewCommentService,
            IBcmEtCalenderYearService bcmEtCalenderYearService)
        {
            this._bcmEtExerciseService = bcmEtExerciseService;
            this._bcmEtTestsTypeService = bcmEtTestsTypeService;
            this._bcmEtParticipanetsVendorService = bcmEtParticipanetsVendorService;
            this._bcmEtExercisesSuccessCriterionService = bcmEtExercisesSuccessCriterionService;
            this._bcmEtRelatedBcpService = bcmEtRelatedBcpService;
            this._bcmEtExercisesReportService = bcmEtExercisesReportService;
            this._bcmEtExercisesRecordService = bcmEtExercisesRecordService;
            this._bcmEtTableTopTestMethodService = bcmEtTableTopTestMethodService;
            this._bcmEtTableTopPersonsInvolvedService = bcmEtTableTopPersonsInvolvedService;
            this._bcmEtExercisesTestCalenderService = bcmEtExercisesTestCalenderService;
            this._bcmEtTableTopMethodDeficiencyService = bcmEtTableTopMethodDeficiencyService;
            this._bcmEtTableTopMethodVerificationService = bcmEtTableTopMethodVerificationService;
            this._bcmEtTableTopMethodReviewCommentService = bcmEtTableTopMethodReviewCommentService;
            this._bcmEtTableTopRecoveryPlanService = bcmEtTableTopRecoveryPlanService;
            this._bcmEtSimulationTestMethodService = bcmEtSimulationTestMethodService;
            this._bcmEtRolePlayOutTeamService = bcmEtRolePlayOutTeamService;
            this._bcmEtControlActionTeamService = bcmEtControlActionTeamService;
            this._bcmEtRecoveryTeamService = bcmEtRecoveryTeamService;
            this._bcmEtExternalDependencyService = bcmEtExternalDependencyService;
            this._bcmEtSequenceActionSimulationService = bcmEtSequenceActionSimulationService;
            this._bcmEtAnalysisSimulationService = bcmEtAnalysisSimulationService;
            this._bcmEtLessonsLearnedService = bcmEtLessonsLearnedService;
            this._bcmEtSimTestChangeRecommendationService = bcmEtSimTestChangeRecommendationService;
            this._bcmEtSimtestReviewCommentService = bcmEtSimtestReviewCommentService;
            this._bcmEtCheckListExerciseMethodService = bcmEtCheckListExerciseMethodService;
            this._bcmEtCheckListItemService = bcmEtCheckListItemService;
            this._bcmEtCheckListExerciseChangeRecommendationService = bcmEtCheckListExerciseChangeRecommendationService;
            this._bcmEtCheckListExerciseReviewCommentService = bcmEtCheckListExerciseReviewCommentService;
            this._bcmEtCallTreeExerciseMethodService = bcmEtCallTreeExerciseMethodService;
            this._bcmEtCallTreeExerciseListumService = bcmEtCallTreeExerciseListumService;
            this._bcmEtCallTreeExerciseListBService = bcmEtCallTreeExerciseListBService;
            this._bcmEtCallTreeReviewCommentService = bcmEtCallTreeReviewCommentService;
            _bcmEtCalenderYearService = bcmEtCalenderYearService;
        }

        public IBcmEtExerciseService BcmEtExerciseService => _bcmEtExerciseService;

        public IBcmEtTestsTypeService BcmEtTestsTypeService => _bcmEtTestsTypeService;

        public IBcmEtParticipanetsVendorService BcmEtParticipanetsVendorService => _bcmEtParticipanetsVendorService;

        public IBcmEtExercisesSuccessCriterionService BcmEtExercisesSuccessCriterionService => _bcmEtExercisesSuccessCriterionService;

        public IBcmEtRelatedBcpService BcmEtRelatedBcpService => _bcmEtRelatedBcpService;

        public IBcmEtExercisesReportService BcmEtExercisesReportService => _bcmEtExercisesReportService;

        public IBcmEtExercisesRecordService BcmEtExercisesRecordService => _bcmEtExercisesRecordService;

        public IBcmEtTableTopTestMethodService BcmEtTableTopTestMethodService => _bcmEtTableTopTestMethodService;

        public IBcmEtTableTopPersonsInvolvedService BcmEtTableTopPersonsInvolvedService => _bcmEtTableTopPersonsInvolvedService;

        public IBcmEtExercisesTestCalenderService BcmEtExercisesTestCalenderService => _bcmEtExercisesTestCalenderService;

        public IBcmEtTableTopMethodDeficiencyService BcmEtTableTopMethodDeficiencyService => _bcmEtTableTopMethodDeficiencyService;

        public IBcmEtTableTopMethodVerificationService BcmEtTableTopMethodVerificationService => _bcmEtTableTopMethodVerificationService;

        public IBcmEtTableTopMethodReviewCommentService BcmEtTableTopMethodReviewCommentService => _bcmEtTableTopMethodReviewCommentService;

        public IBcmEtTableTopRecoveryPlanService BcmEtTableTopRecoveryPlanService => _bcmEtTableTopRecoveryPlanService;

        public IBcmEtSimulationTestMethodService BcmEtSimulationTestMethodService => _bcmEtSimulationTestMethodService;

        public IBcmEtRolePlayOutTeamService BcmEtRolePlayOutTeamService => _bcmEtRolePlayOutTeamService;

        public IBcmEtControlActionTeamService BcmEtControlActionTeamService => _bcmEtControlActionTeamService;

        public IBcmEtRecoveryTeamService BcmEtRecoveryTeamService => _bcmEtRecoveryTeamService;

        public IBcmEtExternalDependencyService BcmEtExternalDependencyService => _bcmEtExternalDependencyService;

        public IBcmEtSequenceActionSimulationService BcmEtSequenceActionSimulationService => _bcmEtSequenceActionSimulationService;

        public IBcmEtAnalysisSimulationService BcmEtAnalysisSimulationService => _bcmEtAnalysisSimulationService;

        public IBcmEtLessonsLearnedService BcmEtLessonsLearnedService => _bcmEtLessonsLearnedService;

        public IBcmEtSimTestChangeRecommendationService BcmEtSimTestChangeRecommendationService => _bcmEtSimTestChangeRecommendationService;

        public IBcmEtSimtestReviewCommentService BcmEtSimtestReviewCommentService => _bcmEtSimtestReviewCommentService;

        public IBcmEtCheckListExerciseMethodService BcmEtCheckListExerciseMethodService => _bcmEtCheckListExerciseMethodService;

        public IBcmEtCheckListItemService BcmEtCheckListItemService => _bcmEtCheckListItemService;

        public IBcmEtCheckListExerciseChangeRecommendationService BcmEtCheckListExerciseChangeRecommendationService => _bcmEtCheckListExerciseChangeRecommendationService;

        public IBcmEtCheckListExerciseReviewCommentService BcmEtCheckListExerciseReviewCommentService => _bcmEtCheckListExerciseReviewCommentService;

        public IBcmEtCallTreeExerciseMethodService BcmEtCallTreeExerciseMethodService => _bcmEtCallTreeExerciseMethodService;

        public IBcmEtCallTreeExerciseListumService BcmEtCallTreeExerciseListumService => _bcmEtCallTreeExerciseListumService;

        public IBcmEtCallTreeExerciseListBService BcmEtCallTreeExerciseListBService => _bcmEtCallTreeExerciseListBService;

        public IBcmEtCallTreeReviewCommentService BcmEtCallTreeReviewCommentService => _bcmEtCallTreeReviewCommentService;

        public IBcmEtCalenderYearService BcmEtCalenderYearService => _bcmEtCalenderYearService;
    }
}
