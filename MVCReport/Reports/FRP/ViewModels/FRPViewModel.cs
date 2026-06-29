using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace MVCReport.Reports.FRP.ViewModels
{
	public class FRPViewModel
	{
		public BcmFrpRecoverPlanVw RecoverPlan { get; set; }
		public List<BcmFrpInternalContactListVw> InternalContactList { get; set; }
		public List<BcmFrpExternalContactListVw> ExternalContactList { get; set; }
		public List<BcmFrpFunctionsContactVw> FunctionsContact { get; set; }
		public List<BcmFrpInternalDependencyVw> InternalDependency { get; set; }
		public List<BcmFrpExternalDependencyVw> ExternalDependency { get; set; }
		public List<BcmFrpResourcesRequiredVw> ResourcesRequired { get; set; }
		public List<BcmFrpRegulatoryReportDto> RegulatoryReport { get; set; }
		public List<BcmFrpRecoveryTeamsVw> RecoveryTeam { get; set; }
		public List<BcmFrpRecoveryLocationsVw> RecoveryLocation { get; set; }
		public List<BcmFrpReuqiredDocumentsVw> ReuqiredDocument { get; set; }
		public List<BcmFrpRecordsFilesVw> RecordsFile { get; set; }
		public List<BcmFrpRecoveryScenariosVw> RecoveryScenario { get; set; }
		public List<BcmFrpScenarioActivitiesVw> ScenarioActivitie { get; set; }
		public List<BcmFrpPreRequisiteChecklistVw> PreRequisiteChecklist { get; set; }
	}
}
