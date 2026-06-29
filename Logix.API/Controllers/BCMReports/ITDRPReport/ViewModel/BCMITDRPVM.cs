using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.API.Controllers.BCMReports.ITDRPReport.ViewModel
{
	public class BCMITDRPVM
	{
		public BcmItdrpPlanVw ItdrpPlan { get; set; }
		public List<BcmItdrLocationsVw> Location { get; set; }
		public List<BcmItdrApproversVw> Approver { get; set; }
		public List<BcmItdrDocumentsVw> Document { get; set; }
		public List<BcmItdrReviewersVw> Reviewer { get; set; }
		public List<BcmItdrVendorsVw> Vendor { get; set; }
		public List<BcmItdrRelatedPlanVw> RelatedPlan { get; set; }
		public List<BcmItdrpRecoveryStepDto> RecoveryStep { get; set; }
		public List<BcmItdrPeriodicRecoverTestsVw> PeriodicRecoverTest { get; set; }
		public List<BcmItdrTestPlanScheduleVw> TestPlanSchedule { get; set; }
		public List<BcmItdrRecoveryTeamContactVw> RecoveryTeamContact { get; set; }

		public List<BcmItdrpServicesandAppDto> ServicesandApp { get; set; }
		public List<BcmItdrpServicesAttributeDto> ServicesAttribute { get; set; }
	}
}
