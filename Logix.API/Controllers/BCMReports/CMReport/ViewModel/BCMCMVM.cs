using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.API.Controllers.BCMReports.CMReport.ViewModel
{
	public class BCMCMVM
	{
		public BcmCmRequestVw Request { get; set; }
		public List<BcmCmChangeRequestImpactAnalysisVw> ChangeRequestImpactAnalysis { get; set; }
		public List<BcmCmAffectedDocumentVw> AffectedDocument { get; set; }
		public List<BcmCmActionPlanDetailDto> ActionPlanDetail { get; set; }
		public List<BcmCmChangeExecutionRecordVw> ChangeExecutionRecord { get; set; }
		public List<BcmCmRequiredActionPlanDto> RequiredActionPlan { get; set; }
		public List<BcmCmApprovalVw> Approval { get; set; }
	}
}
