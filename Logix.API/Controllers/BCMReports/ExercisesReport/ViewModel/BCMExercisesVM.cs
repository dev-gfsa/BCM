using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;

namespace Logix.API.Controllers.BCMReports.ExercisesReport.ViewModel
{
	public class BCMExercisesVM
	{
		public BcmEtExercisesVw Exercises { get; set; }
		public List<BcmEtParticipanetsVendorsVw> ParticipanetsVendor { get; set; }
		public List<BcmEtRelatedBcpVw> RelatedBcp { get; set; }
		public List<BcmEtExercisesSuccessCriteriaVw> ExercisesSuccessCriteria { get; set; }
		public List<BcmEtExercisesTestCalenderVw> ExercisesTestCalender { get; set; }
		public List<BcmEtExercisesRecordVw> ExercisesRecord { get; set; }
		public List<BcmEtExercisesReportVw> ExercisesReport { get; set; }




		public List<BcmEtTableTopTestMethodVw> TableTopTestMethod { get; set; }
		public List<BcmEtTableTopPersonsInvolvedVw> TableTopPersonsInvolved { get; set; }
		public List<BcmEtTableTopRecoveryPlanVw> TableTopRecoveryPlan { get; set; }
		public List<BcmEtTableTopMethodDeficiencieVw> TableTopMethodDeficiencie { get; set; }
		public List<BcmEtTableTopMethodVerificationVw> TableTopMethodVerification { get; set; }
		public List<BcmEtTableTopMethodReviewCommentVw> TableTopMethodReviewComment { get; set; }





		public List<BcmEtSimulationTestMethodVw> SimulationTestMethod { get; set; }
		public List<BcmEtRolePlayOutTeamVw> RolePlayOutTeam { get; set; }
		public List<BcmEtControlActionTeamVw> ControlActionTeam { get; set; }
		public List<BcmEtRecoveryTeamVw> RecoveryTeam { get; set; }
		public List<BcmEtExternalDependenciesVw> ExternalDependencie { get; set; }
		public List<BcmEtSequenceActionSimulationDto> SequenceActionSimulation { get; set; }
		public List<BcmEtAnalysisSimulationDto> AnalysisSimulation { get; set; }
		public List<BcmEtSimTestChangeRecommendationDto> SimTestChangeRecommendation { get; set; }
		public List<BcmEtSimtestReviewCommentVw> SimtestReviewComment { get; set; }




		public List<BcmEtCheckListExerciseMethodVw> CheckListExerciseMethod { get; set; }
		public List<BcmEtCheckListItemDto> CheckListItem { get; set; }
		public List<BcmEtCheckListExerciseChangeRecommendationDto> CheckListExerciseChangeRecommendation { get; set; }
		public List<BcmEtCheckListExerciseReviewCommentVw> CheckListExerciseReviewComment { get; set; }



		public List<BcmEtCallTreeExerciseMethodVw> CallTreeExerciseMethod { get; set; }
		public List<BcmEtCallTreeExerciseListBVw> CallTreeExerciseListB { get; set; }
		public List<BcmEtCallTreeReviewCommentVw> CallTreeReviewComment { get; set; }
	}
}
