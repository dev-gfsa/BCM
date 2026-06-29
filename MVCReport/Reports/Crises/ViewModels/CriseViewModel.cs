using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace MVCReport.Reports.Crises.ViewModels
{
	public class CriseViewModel
	{
		public BcmCmpCriseEventVw CriseEvent { get; set; }
		public List<BcmCmpImpcatedLocationsByEventVw> ImpcatedLocationsByEvent { get; set; }
		public List<BcmCmpImpcatedProcessesByEventVw> ImpcatedProcessesByEvent { get; set; }
		public List<BcmCmpImpcatedVendorsByEventVw> ImpcatedVendorsByEvent { get; set; }
		public List<BcmCmpImpcatedEmpByEventVw> ImpcatedEmpByEvent { get; set; }
		public List<BcmCmpImpcatedApplicationsVw> ImpcatedApplication { get; set; }



		public List<BcmCmpCrisisManagementPlanVw> CrisisManagementPlan { get; set; }
		public List<BcmCmpPlanTeamVw> PlanTeam { get; set; }
		public List<BcmCmpCommandCenterVw> CommandCenter { get; set; }
		public List<BcmCmpSetupCommandCenterVw> SetupCommandCenter { get; set; }
		public List<BcmCmpCommunicationChannelsVw> CommunicationChannel { get; set; }
		public List<BcmCmpWarningandCommunicatioPlanVw> WarningandCommunicatioPlan { get; set; }
		public List<BcmCmpOtherRequiredPlansActivatedPlanVw> OtherRequiredPlansActivatedPlan { get; set; }



		public List<BcmCmpDamageAssetAssessmentVw> DamageAssetAssessment { get; set; }
		public List<BcmCmpDamagedAssetsDetailVw> DamagedAssetsDetail { get; set; }
		public List<BcmCmpQualitativeAssessmentCheckListVw> QualitativeAssessmentCheckList { get; set; }
		public List<BcmCmpQualitativeAssessmentCheckListItemDto> QualitativeAssessmentCheckListItem { get; set; }
		public List<BcmCmpCrisesImproveRecomendationVw> CrisesImproveRecomendation { get; set; }
		public List<BcmCmpRelatedPlanVw> RelatedPlan { get; set; }



		public List<BcmCmpTestsExercisesVw> TestsExercise { get; set; }
		public List<BcmCmpRelatedComuncationPlanDto> RelatedComuncationPlan { get; set; }
		public List<BcmCmpExternalVendorCommuncationVw> ExternalVendorCommuncation { get; set; }
		public List<BcmCmpCrisisEventManagementPlansVw> CrisisEventManagementPlan { get; set; }
		public List<BcmCmpCrisesEventTeamVw> CrisesEventTeam { get; set; }
		public List<BcmCmpCommunicationChannelsTargetAudianceTypeVw> CommunicationChannelsTargetAudianceType { get; set; }
		public List<BcmCmpCommandCenterPlandVw> CommandCenterPland { get; set; }
		public List<BcmCmpBcmCmpCasueVw> CmpCasue { get; set; }
	}
}
