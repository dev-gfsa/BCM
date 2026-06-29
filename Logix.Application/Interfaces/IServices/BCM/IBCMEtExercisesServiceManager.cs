using Logix.Application.Interfaces.IServices.BCM.Excersise;
using Logix.Application.Interfaces.IServices.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMEtExercisesServiceManager // ET
    {
        IBcmEtExerciseService BcmEtExerciseService { get; }
        IBcmEtTestsTypeService BcmEtTestsTypeService { get; }
        IBcmEtParticipanetsVendorService BcmEtParticipanetsVendorService { get; }
        IBcmEtExercisesSuccessCriterionService BcmEtExercisesSuccessCriterionService { get; }
        IBcmEtRelatedBcpService BcmEtRelatedBcpService { get; }
        IBcmEtExercisesReportService BcmEtExercisesReportService { get; }
        IBcmEtExercisesRecordService BcmEtExercisesRecordService { get; }
        IBcmEtTableTopTestMethodService BcmEtTableTopTestMethodService { get; }
        IBcmEtTableTopPersonsInvolvedService BcmEtTableTopPersonsInvolvedService { get; }
        IBcmEtExercisesTestCalenderService BcmEtExercisesTestCalenderService { get; }
        IBcmEtTableTopMethodDeficiencyService BcmEtTableTopMethodDeficiencyService { get; }
        IBcmEtTableTopMethodVerificationService BcmEtTableTopMethodVerificationService { get; }

        IBcmEtTableTopMethodReviewCommentService BcmEtTableTopMethodReviewCommentService { get; }
        IBcmEtTableTopRecoveryPlanService BcmEtTableTopRecoveryPlanService { get; }

        IBcmEtSimulationTestMethodService BcmEtSimulationTestMethodService { get; }
        IBcmEtRolePlayOutTeamService BcmEtRolePlayOutTeamService { get; }
        IBcmEtControlActionTeamService BcmEtControlActionTeamService { get; }
        IBcmEtRecoveryTeamService BcmEtRecoveryTeamService { get; }
        IBcmEtExternalDependencyService BcmEtExternalDependencyService { get; }
        IBcmEtSequenceActionSimulationService BcmEtSequenceActionSimulationService { get; }
        IBcmEtAnalysisSimulationService BcmEtAnalysisSimulationService { get; }
        IBcmEtLessonsLearnedService BcmEtLessonsLearnedService { get; }
        IBcmEtSimTestChangeRecommendationService BcmEtSimTestChangeRecommendationService { get; }
        IBcmEtSimtestReviewCommentService BcmEtSimtestReviewCommentService { get; }

        IBcmEtCheckListExerciseMethodService BcmEtCheckListExerciseMethodService { get; }
        IBcmEtCheckListItemService BcmEtCheckListItemService { get; }
        IBcmEtCheckListExerciseChangeRecommendationService BcmEtCheckListExerciseChangeRecommendationService { get; }
        IBcmEtCheckListExerciseReviewCommentService BcmEtCheckListExerciseReviewCommentService { get; }

        IBcmEtCallTreeExerciseMethodService BcmEtCallTreeExerciseMethodService { get; }
        IBcmEtCallTreeExerciseListumService BcmEtCallTreeExerciseListumService { get; }
        IBcmEtCallTreeExerciseListBService BcmEtCallTreeExerciseListBService { get; }
        IBcmEtCallTreeReviewCommentService BcmEtCallTreeReviewCommentService { get; }

        IBcmEtCalenderYearService BcmEtCalenderYearService { get; }

    }
}
