using Logix.API.Controllers.BCM.CM;
using Logix.API.Controllers.BCMReports.CMReport.DevReport;
using Logix.API.Controllers.BCMReports.CMReport.ViewModel;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.CM;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.CMReport.Controller
{
	public class BCMCMController : BaseBCMChangeManagementController
	{
		private readonly IBCMChangeManagemntServiceManager _servicesManager;

		public BCMCMController(IBCMChangeManagemntServiceManager bcmBcaServiceManager)
		{
			_servicesManager = bcmBcaServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try { 
			var Request = await _servicesManager.BcmCmRequestService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var ChangeRequestImpactAnalysis = await _servicesManager.BcmCmChangeRequestImpactAnalysisService.GetAllVW(z => z.ChgRequestId == id && z.IsDeleted == false);
			var ChangeRequestImpactAnalysiss = ChangeRequestImpactAnalysis.Data?.ToList() ?? new List<BcmCmChangeRequestImpactAnalysisVw>();

			var AffectedDocument = await _servicesManager.BcmCmAffectedDocumentService.GetAllVW(z => z.ChgRequestId == id && z.IsDeleted == false);
			var AffectedDocuments = AffectedDocument.Data?.ToList() ?? new List<BcmCmAffectedDocumentVw>();

			var ActionPlanDetail = await _servicesManager.BcmCmActionPlanDetailService.GetAll(z => z.BcmCmActionPlanId == id && z.IsDeleted == false);
			var ActionPlanDetails = ActionPlanDetail.Data?.ToList() ?? new List<BcmCmActionPlanDetailDto>();

			//var RequestDetail = await _servicesManager.det.GetAllVW(z => z.ImprovementActionPlanId == id && z.IsDeleted == false);
			//var RequestDetails = RequestDetail.Data?.ToList() ?? new List<RequestDetailsVw>();

			var ChangeExecutionRecord = await _servicesManager.BcmCmChangeExecutionRecordService.GetAllVW(z => z.ChgRequestId == id && z.IsDeleted == false);
			var ChangeExecutionRecords = ChangeExecutionRecord.Data?.ToList() ?? new List<BcmCmChangeExecutionRecordVw>();

			var BcmCmRequiredActionPlan = await _servicesManager.BcmCmRequiredActionPlanService.GetAll(z => z.RequestId == id && z.IsDeleted == false);
			var BcmCmRequiredActionPlans = BcmCmRequiredActionPlan.Data?.ToList() ?? new List<BcmCmRequiredActionPlanDto>();

			//var Approval = await _servicesManager.BcmCmApprovalSateService.GetAllVW(z => z.Id == id && z.IsDeleted == false);
			//var Approvals = Approval.Data?.ToList() ?? new List<BcmCmApprovalVw>();

			var cmViewModel = new BCMCMVM()
			{
				Request = Request.Data,
				RequiredActionPlan = BcmCmRequiredActionPlans,
				ChangeExecutionRecord = ChangeExecutionRecords,
				ActionPlanDetail = ActionPlanDetails,
				AffectedDocument = AffectedDocuments,
				ChangeRequestImpactAnalysis = ChangeRequestImpactAnalysiss,
				//Approval = Approvals
			};

			BCMCMReport cmReport = new BCMCMReport();
			cmReport.DataSource = new List<object>() { cmViewModel };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				cmReport.ExportToPdf(reportStream);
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
	}
}
