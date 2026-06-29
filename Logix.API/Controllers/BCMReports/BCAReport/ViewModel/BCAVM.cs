using Logix.Application.DTOs.BCM.BCA;
using Logix.Domain.BCM.BCA;

namespace Logix.API.Controllers.BCMReports.BCAReport.ViewModel
{
	public class BCAVM
	{
		public BcmBcaImprovementActionPlanVw ImprovementActionPlan { get; set; }
		public List<BcmBcaImprovementActionPlanDetailsVw> ImprovementActionPlanDetail { get; set; }
		public List<BcmBcaImprovementActionPlanReviewersVw> ImprovementActionPlanReviewer { get; set; }

		public List<BcmBcaCorrectiveActionProgressReportVw> CorrectiveActionProgressReport { get; set; }
		public List<BcmBcaCorrectiveActionsReposrtDetialDto> CorrectiveActionsReposrtDetial { get; set; }
	}
	public class CorrectiveActionVM
	{
		public BcmBcaCorrectiveActionFormVw CorrectiveActionForm { get; set; }
		public List<BcmBcaCorrectiveActionFormItemsVw> CorrectiveActionFormItem { get; set; }
		public List<BcmBcaCorrectiveActionMeetingAttendanceVw> CorrectiveActionMeetingAttendance { get; set; }

	}
}
