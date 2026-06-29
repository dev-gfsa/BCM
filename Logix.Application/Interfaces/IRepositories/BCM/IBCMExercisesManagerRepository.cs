using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.Exercises;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMExercisesManagerRepository
    {
        IBcmEtExerciseRepository BcmEtExerciseRepository { get; }
        IBcmEtTestsTypeRepository BcmEtTestsTypeRepository { get; }
        IBcmEtParticipanetsVendorRepository BcmEtParticipanetsVendorRepository { get; }
        IBcmEtExercisesSuccessCriterionRepository BcmEtExercisesSuccessCriterionRepository { get; }
        IBcmEtRelatedBcpRepository BcmEtRelatedBcpRepository { get; }
        IBcmEtExercisesReportRepository BcmEtExercisesReportRepository { get; }
        IBcmEtExercisesRecordRepository BcmEtExercisesRecordRepository { get; }
        IBcmEtTableTopTestMethodRepository BcmEtTableTopTestMethodRepository { get; }
        IBcmEtTableTopPersonsInvolvedRepository BcmEtTableTopPersonsInvolvedRepository { get; }
        IBcmEtExercisesTestCalenderRepository BcmEtExercisesTestCalenderRepository { get; }
        IBcmEtTimeExercisesTestCalenderRepository BcmEtTimeExercisesTestCalenderRepository { get; }
        IBcmEtTableTopMethodDeficiencyRepository BcmEtTableTopMethodDeficiencyRepository { get; }
        IBcmEtTableTopMethodVerificationRepository BcmEtTableTopMethodVerificationRepository { get; }
        IBcmEtTableTopMethodReviewCommentRepository BcmEtTableTopMethodReviewCommentRepository { get; }
        IBcmEtTableTopRecoveryPlanRepository BcmEtTableTopRecoveryPlanRepository { get; }
        IBcmEtSimulationTestMethodRepository BcmEtSimulationTestMethodRepository { get; }
        IBcmEtRolePlayOutTeamRepository BcmEtRolePlayOutTeamRepository { get; }
        IBcmEtControlActionTeamRepository BcmEtControlActionTeamRepository { get; }
        IBcmEtRecoveryTeamRepository BcmEtRecoveryTeamRepository { get; }
        IBcmEtExternalDependencyRepository BcmEtExternalDependencyRepository { get; }
        IBcmEtSequenceActionSimulationRepository BcmEtSequenceActionSimulationRepository { get; }
        IBcmEtAnalysisSimulationRepository BcmEtAnalysisSimulationRepository { get; }
        IBcmEtLessonsLearnedRepository BcmEtLessonsLearnedRepository { get; }
        IBcmEtSimTestChangeRecommendationRepository BcmEtSimTestChangeRecommendationRepository { get; }
        IBcmEtSimtestReviewCommentRepository BcmEtSimtestReviewCommentRepository { get; }
        IBcmEtCheckListExerciseMethodRepository BcmEtCheckListExerciseMethodRepository { get; }
        IBcmEtCheckListItemRepository BcmEtCheckListItemRepository { get; }
        IBcmEtCheckListExerciseChangeRecommendationRepository BcmEtCheckListExerciseChangeRecommendationRepository { get; }
        IBcmEtCheckListExerciseReviewCommentRepository BcmEtCheckListExerciseReviewCommentRepository { get; }
        IBcmEtCallTreeExerciseMethodRepository BcmEtCallTreeExerciseMethodRepository { get; }
        IBcmEtCallTreeExerciseListumRepository BcmEtCallTreeExerciseListumRepository { get; }
        IBcmEtCallTreeExerciseListBRepository BcmEtCallTreeExerciseListBRepository { get; }
        IBcmEtCallTreeReviewCommentRepository bcmEtCallTreeReviewCommentRepository { get; }
        IBcmEtCalenderYearRepository BcmEtCalenderYearRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
