using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace MVCReport.Reports.IAP.ViewModels
{
	public class IAPVM
	{
		public BcmIapAuditPlansDepartmentFunctionVw AuditPlan { get; set; }
		public List<BcmIapAuditDateDto> AuditDate { get; set; }
		public List<BcmIapAuditCheckListDto> AuditCheckList { get; set; }
		public List<BcmIapTrainingscheduleDto> Trainingschedule { get; set; }


		public List<BcmIapAuditschedulevw> Auditschedule { get; set; }
		public List<BcmIapAuditScheduleAuthorsVw> AuditScheduleAuthor { get; set; }
		public List<BcmIapAuditScheduleDateDto> AuditScheduleDate { get; set; }


		public List<BcmIapNonConfirmityReportVw> NonConfirmityReport { get; set; }
		public List<BcmIapNonConfirmityRootCauseDto> NonConfirmityRootCause { get; set; }
		public List<BcmIapNonConfirmityCorrectiveActionsVw> NonConfirmityCorrectiveAction { get; set; }
		public List<BcmIapNcrauditorsVw> Ncrauditor { get; set; }
		public List<BcmIapNonConfirmityClosingNcvw> NonConfirmityClosingNc { get; set; }
	}
}
