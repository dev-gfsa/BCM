using Logix.Application.DTOs.BCM.FRP;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.FRP;
using Logix.Domain.BCM.IAP;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.FRP.DevReports;
using MVCReport.Reports.FRP.ViewModels;
using MVCReport.Reports.IAP.DevReports;
using MVCReport.Reports.IAP.ViewModels;

namespace MVCReport.Reports.IAP.Controllers
{
	public class IAPController : Controller
	{
		private readonly IBcmIAPServiceManager _SrviesManager;

		public IAPController(IBcmIAPServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
			var AuditPlan = await _SrviesManager.BcmIapAuditPlanService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var AuditDate = await _SrviesManager.BcmIapAuditDateService.GetAll(z => z.AuditPlanId == id && z.IsDeleted == false);
			var AuditDates = AuditDate.Data?.ToList() ?? new List<BcmIapAuditDateDto>();


			var AuditCheckList = await _SrviesManager.BcmIapAuditCheckListService.GetAll(z => z.AuditPlanId == id && z.IsDeleted == false);
			var AuditCheckLists = AuditCheckList.Data?.ToList() ?? new List<BcmIapAuditCheckListDto>();


			var Trainingschedule = await _SrviesManager.BcmIapTrainingscheduleService.GetAll(z => z.AuditPlanId == id && z.IsDeleted == false);
			var Trainingschedules = Trainingschedule.Data?.ToList() ?? new List<BcmIapTrainingscheduleDto>();


			var Auditschedule = await _SrviesManager.BcmIapAuditscheduleService.GetAllVW(z => z.AuditPlanId == id && z.IsDeleted == false);
			var Auditschedules = Auditschedule.Data?.ToList() ?? new List<BcmIapAuditschedulevw>();


			var AuditScheduleAuthor = await _SrviesManager.BcmIapAuditScheduleAuthorService.GetAllVW(z => z.ScheduleId == id && z.IsDeleted == false);
			var AuditScheduleAuthors = AuditScheduleAuthor.Data?.ToList() ?? new List<BcmIapAuditScheduleAuthorsVw>();


			var AuditScheduleDate = await _SrviesManager.BcmIapAuditScheduleDateService.GetAll(z => z.ScheduleId == id && z.IsDeleted == false);
			var AuditScheduleDates = AuditScheduleDate.Data?.ToList() ?? new List<BcmIapAuditScheduleDateDto>();


			var NonConfirmityReport = await _SrviesManager.BcmIapNonConfirmityReportService.GetAllVW(z => z.AuditPlanId == id && z.IsDeleted == false);
			var NonConfirmityReports = NonConfirmityReport.Data?.ToList() ?? new List<BcmIapNonConfirmityReportVw>();


			var NonConfirmityRootCause = await _SrviesManager.BcmIapNonConfirmityRootCauseService.GetAll(z => z.Ncrid == id && z.IsDeleted == false);
			var NonConfirmityRootCauses = NonConfirmityRootCause.Data?.ToList() ?? new List<BcmIapNonConfirmityRootCauseDto>();


			var NonConfirmityCorrectiveAction = await _SrviesManager.BcmIapNonConfirmityCorrectiveActionService.GetAllVW(z => z.Ncrid == id && z.IsDeleted == false);
			var NonConfirmityCorrectiveActions = NonConfirmityCorrectiveAction.Data?.ToList() ?? new List<BcmIapNonConfirmityCorrectiveActionsVw>();



			var Ncrauditor = await _SrviesManager.BcmIapNcrauditorService.GetAllVW(z => z.Ncrid == id && z.IsDeleted == false);
			var Ncrauditors = Ncrauditor.Data?.ToList() ?? new List<BcmIapNcrauditorsVw>();


			var NonConfirmityClosingNc = await _SrviesManager.BcmIapNonConfirmityClosingNcService.GetAllVW(z => z.Ncrid == id && z.IsDeleted == false);
			var NonConfirmityClosingNcs = NonConfirmityClosingNc.Data?.ToList() ?? new List<BcmIapNonConfirmityClosingNcvw>();


			var iapVm = new IAPVM()
			{
				AuditPlan = AuditPlan.Data,
				AuditDate = AuditDates,
				AuditCheckList = AuditCheckLists,
				Trainingschedule = Trainingschedules,
				Auditschedule = Auditschedules,
				AuditScheduleAuthor = AuditScheduleAuthors,
				AuditScheduleDate = AuditScheduleDates,
				NonConfirmityReport = NonConfirmityReports,
				NonConfirmityRootCause = NonConfirmityRootCauses,
				NonConfirmityCorrectiveAction = NonConfirmityCorrectiveActions,
				Ncrauditor = Ncrauditors,
				NonConfirmityClosingNc = NonConfirmityClosingNcs,
			};

			IAPReport iapReport = new IAPReport();
			iapReport.DataSource = new List<object>() { iapVm };
			ViewData["Report"] = iapReport;

			return View("~/Views/_ReportViewer.cshtml");

		}
	}
}
