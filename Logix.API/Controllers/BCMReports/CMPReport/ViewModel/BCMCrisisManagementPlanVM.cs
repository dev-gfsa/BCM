using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.API.Controllers.BCMReports.CMPReport.ViewModel
{
	public class BCMCrisisManagementPlanVM
	{
		public BcmCmpCrisisManagementPlanVw? CrisisManagementPlan { get; set; }
		public List<CommandCenter?> CommandCenters { get; set; }

		public List<BcmCmpTestsExercisesVw?> TestsExercisesVw { get; set; }

		public List<BcmCmpWarningandCommunicatioPlanVw> WarningandCommunicatioPlanVws { get; set; }

		public List<CommunicationChannel?> CommunicationChannel { get; set; }

		public List<BcmCmpOtherRequiredPlansActivatedPlanVw?> CmpOtherRequiredPlansActivatedPlanVw { get; set; }

		public List<BcmCmpPlanTeamVw> PlanTeams { get; set; }
	}
}
