using Logix.API.Controllers.BCM.ViewModels;
using Logix.API.Controllers.BCMReports.BCAReport.ViewModel;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.BCM.BCA;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.BCA
{
	public class BCAReportController : BaseBCAApiController
	{
		private readonly IBcaServiceManager _servicesManager;

		public BCAReportController(IBcaServiceManager bcmBcaServiceManager)
		{
			_servicesManager = bcmBcaServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try
			{
				var improvementActionPlanTask = _servicesManager.BcmBcaImprovementActionPlanService.GetOneVW(z => z.Id == id && z.IsDeleted == false);
				var improvementActionPlanDetailTask = _servicesManager.BcmBcaImprovementActionPlanDetailService.GetAllVW(z => z.ImprovementActionPlanId == id && z.IsDeleted == false);
				var improvementActionPlanReviewerTask = _servicesManager.BcmBcaImprovementActionPlanReviewerService.GetAllVW(z => z.ImprovementActionPlanId == id && z.IsDeleted == false);
				var correctiveActionProgressReportTask = _servicesManager.BcmBcaCorrectiveActionProgressReportService.GetAllVW(z => z.ImprovementActionPlanId == id && z.IsDeleted == false);
				var correctiveActionsReportDetailTask = _servicesManager.BcmBcaCorrectiveActionsReposrtDetialService.GetAll(z => z.Caprid == id && z.IsDeleted == false);

				await Task.WhenAll(improvementActionPlanTask, improvementActionPlanDetailTask, improvementActionPlanReviewerTask, correctiveActionProgressReportTask, correctiveActionsReportDetailTask);

				var bcaViewModel = new BCAReport()
				{
					ImprovementActionPlan = improvementActionPlanTask.Result.Data,
					ImprovementActionPlanDetail = improvementActionPlanDetailTask.Result.Data?.ToList() ?? new List<BcmBcaImprovementActionPlanDetailsVw>(),
					ImprovementActionPlanReviewer = improvementActionPlanReviewerTask.Result.Data?.ToList() ?? new List<BcmBcaImprovementActionPlanReviewersVw>(),
					CorrectiveActionProgressReport = correctiveActionProgressReportTask.Result.Data?.ToList() ?? new List<BcmBcaCorrectiveActionProgressReportVw>(),
					CorrectiveActionsReposrtDetial = correctiveActionsReportDetailTask.Result.Data?.ToList() ?? new List<BcmBcaCorrectiveActionsReposrtDetialDto>()
				};
				return Ok(bcaViewModel);
			}
			catch (Exception ex)
			{
				return StatusCode(500, "Internal server error: " + ex.Message);
			}
		}

		[HttpGet("GetReport/{id}")]
		public async Task<IActionResult> GetReport(long id)
		{
			try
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

				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				//bcaReport.ExportToPdf(reportStream);
				reportStream.Position = 0;

				// إرجاع الملف كـ PDF
				return File(reportStream, "application/pdf", $"Report_{id}.pdf");
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return StatusCode(500, "Internal server error");
			}
		}


		[HttpGet("CorrectiveAction")]
		public async Task<IActionResult> CorrectiveAction(long id)
		{
			try
			{
				var correctiveActionFormTask = _servicesManager.BcmBcaCorrectiveActionFormService.GetOneVW(z => z.Id == id && z.IsDeleted == false);
				var correctiveActionFormItemsTask = _servicesManager.BcmBcaCorrectiveActionFormItemService.GetAllVW(z => z.CaformId == id && z.IsDeleted == false);
				var correctiveActionMeetingAttendanceTask = _servicesManager.BcmBcaCorrectiveActionMeetingAttendanceService.GetAllVW(z => z.CaformId == id && z.IsDeleted == false);

				await Task.WhenAll(correctiveActionFormTask, correctiveActionFormItemsTask, correctiveActionMeetingAttendanceTask);

				var correctiveActionVM = new BCMReports.BCAReport.ViewModel.CorrectiveActionVM()
				{
					CorrectiveActionForm = correctiveActionFormTask.Result.Data,
					CorrectiveActionFormItem = correctiveActionFormItemsTask.Result.Data?.ToList() ?? new List<BcmBcaCorrectiveActionFormItemsVw>(),
					CorrectiveActionMeetingAttendance = correctiveActionMeetingAttendanceTask.Result.Data?.ToList() ?? new List<BcmBcaCorrectiveActionMeetingAttendanceVw>(),
				};
				return Ok(correctiveActionVM);
			}
			catch (Exception ex)
			{
				return StatusCode(500, "Internal server error: " + ex.Message);
			}
		}
	}
}
