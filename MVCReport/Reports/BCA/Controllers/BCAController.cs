using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.BCM.BCA;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.BCA.DevReports;
using MVCReport.Reports.BCA.ViewModels;

namespace MVCReport.Reports.BCA.Controllers
{
	public class BCAController : Controller
	{
		private readonly IBcaServiceManager _servicesManager;

		public BCAController(IBcaServiceManager bcmBcaServiceManager)
		{
			_servicesManager = bcmBcaServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
			var improvementActionPlan = await _servicesManager.BcmBcaImprovementActionPlanService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var improvementActionPlanDetail = await _servicesManager.BcmBcaImprovementActionPlanDetailService.GetAllVW(z => z.ImprovementActionPlanId == id && z.IsDeleted == false);
			var improvementActionPlanDetailsList = improvementActionPlanDetail.Data?.ToList() ?? new List<BcmBcaImprovementActionPlanDetailsVw>();

			var improvementActionPlanReviewer = await _servicesManager.BcmBcaImprovementActionPlanReviewerService.GetAllVW(z => z.ImprovementActionPlanId == id && z.IsDeleted == false);
			var improvementActionPlanReviewersList = improvementActionPlanReviewer.Data?.ToList() ?? new List<BcmBcaImprovementActionPlanReviewersVw>();

			var correctiveActionProgressReport = await _servicesManager.BcmBcaCorrectiveActionProgressReportService.GetAllVW(z => z.ImprovementActionPlanId == id && z.IsDeleted == false);
			var correctiveActionProgressReportsList = correctiveActionProgressReport.Data?.ToList() ?? new List<BcmBcaCorrectiveActionProgressReportVw>();

			var correctiveActionsReportDetail = await _servicesManager.BcmBcaCorrectiveActionsReposrtDetialService.GetAll(z => z.Caprid == id && z.IsDeleted == false);
			var correctiveActionsReportDetailsList = correctiveActionsReportDetail.Data?.ToList() ?? new List<BcmBcaCorrectiveActionsReposrtDetialDto>();

			var bcaViewModel = new BCAVM()
			{
				ImprovementActionPlan = improvementActionPlan.Data,
				ImprovementActionPlanDetail = improvementActionPlanDetailsList,
				ImprovementActionPlanReviewer = improvementActionPlanReviewersList,
				CorrectiveActionProgressReport = correctiveActionProgressReportsList,
				CorrectiveActionsReposrtDetial = correctiveActionsReportDetailsList
			};

			BCAReport bcaReport = new BCAReport();
			bcaReport.DataSource = new List<object>() { bcaViewModel };
			ViewData["Report"] = bcaReport;
			return View("~/Views/_ReportViewer.cshtml");
		}


		[HttpGet]
		public async Task<IActionResult> CorrectiveAction(long id)
		{
			var correctiveActionForm = await _servicesManager.BcmBcaCorrectiveActionFormService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var correctiveActionFormItems = await _servicesManager.BcmBcaCorrectiveActionFormItemService.GetAllVW(z => z.CaformId == id && z.IsDeleted == false);
			var correctiveActionFormItemsList = correctiveActionFormItems.Data?.ToList() ?? new List<BcmBcaCorrectiveActionFormItemsVw>();

			var correctiveActionMeetingAttendance = await _servicesManager.BcmBcaCorrectiveActionMeetingAttendanceService.GetAllVW(z => z.CaformId == id && z.IsDeleted == false);
			var correctiveActionMeetingAttendanceList = correctiveActionMeetingAttendance.Data?.ToList() ?? new List<BcmBcaCorrectiveActionMeetingAttendanceVw>();

			var correctiveActionVM = new CorrectiveActionVM()
			{
				CorrectiveActionForm = correctiveActionForm.Data,
				CorrectiveActionFormItem = correctiveActionFormItemsList,
				CorrectiveActionMeetingAttendance = correctiveActionMeetingAttendanceList,
			};

			CorrectiveActionReport correctiveActionReport = new CorrectiveActionReport();
			correctiveActionReport.DataSource = new List<object>() { correctiveActionVM };
			ViewData["Report"] = correctiveActionReport;
			return View("~/Views/_ReportViewer.cshtml");
		}

	}
}
