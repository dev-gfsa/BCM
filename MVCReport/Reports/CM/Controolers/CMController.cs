using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.BCA;
using Logix.Domain.BCM.CM;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.BCA.DevReports;
using MVCReport.Reports.BCA.ViewModels;
using MVCReport.Reports.CM.DevReports;
using MVCReport.Reports.CM.ViewModels;

namespace MVCReport.Reports.CM.Controolers
{
	public class CMController : Controller
	{
		private readonly IBCMChangeManagemntServiceManager _servicesManager;

	  public CMController(IBCMChangeManagemntServiceManager bcmBcaServiceManager)
		{
			_servicesManager = bcmBcaServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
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

			var cmViewModel = new CMViewModel()
			{
				Request = Request.Data,
				RequiredActionPlan = BcmCmRequiredActionPlans,
				ChangeExecutionRecord = ChangeExecutionRecords,
				ActionPlanDetail = ActionPlanDetails,
				AffectedDocument = AffectedDocuments,
				ChangeRequestImpactAnalysis = ChangeRequestImpactAnalysiss,
				//Approval = Approvals
			};

			CMReport cmReport = new CMReport();
			cmReport.DataSource = new List<object>() { cmViewModel };
			ViewData["Report"] = cmReport;
			return View("~/Views/_ReportViewer.cshtml");
		}

	}
}
