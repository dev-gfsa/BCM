using Logix.Application.Interfaces.IServices;
using Logix.Domain.BCM.CDI;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.CDI.DevReports;
using MVCReport.Reports.CDI.ViewModels;
using MVCReport.Reports.Risk.DevReports;

namespace MVCReport.Reports.CDI.Controllers
{
	public class CDIController : Controller
	{
		private readonly IBCMCDIServiceManager _SrviesManager;

		public CDIController(IBCMCDIServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
			var MasterListDocument = await _SrviesManager.BcmCdiMasterListDocumentService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var ApprovingAuthority = await _SrviesManager.BcmCdiApprovingAuthorityService.GetAllVW(z => z.MasterDocId == id && z.IsDeleted == false);
			var ApprovingAuthoritys = ApprovingAuthority.Data?.ToList() ?? new List<BcmCdiApprovingAuthorityVw>();


			var ReviewingAuthority = await _SrviesManager.BcmCdiReviewingAuthorityService.GetAllVW(z => z.MasterDocId == id && z.IsDeleted == false);
			var ReviewingAuthoritys = ReviewingAuthority.Data?.ToList() ?? new List<BcmCdiReviewingAuthorityVw>();

			var CdiMasterListofRecordsIt = await _SrviesManager.BcmCdiMasterListofRecordsItService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var cdiViewModel = new CDIViewModel()
			{
				MasterListDocument = MasterListDocument.Data,
				ApprovingAuthority = ApprovingAuthoritys,
				ReviewingAuthority = ReviewingAuthoritys,
				CdiMasterListofRecordsIt = CdiMasterListofRecordsIt.Data
			};

			CDIReport cdiReport = new CDIReport();
			cdiReport.DataSource = new List<object>() { cdiViewModel };
			ViewData["Report"] = cdiReport;

			return View("~/Views/_ReportViewer.cshtml");


			//RiskManagement riskReport = new RiskManagement();
			//riskReport.DataSource = new List<RiskManagementVM>() { riskViewModel };

			//ViewData["RiskManagement"] = riskReport;

			//return View("~/Views/_ReportViewer.cshtml");

		}


		[HttpGet]
		public async Task<IActionResult> ChangeRequest(long id)
		{
			var DocumentChangeRequest = await _SrviesManager.BcmCdiDocumentChangeRequestService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var EffectedDocumentsWithChange = await _SrviesManager.BcmCdiEffectedDocumentsWithChangeService.GetAllVW(z => z.ChangeReqId == id && z.IsDeleted == false);
			var EffectedDocumentsWithChanges = EffectedDocumentsWithChange.Data?.ToList() ?? new List<BcmCdiEffectedDocumentsWithChangeVw>();


			var ActionTakenbyQualityTeam = await _SrviesManager.BcmCdiActionTakenbyQualityTeamService.GetAllVW(z => z.ChangeReqId == id && z.IsDeleted == false);
			var ActionTakenbyQualityTeams = ActionTakenbyQualityTeam.Data?.ToList() ?? new List<BcmCdiActionTakenbyQualityTeamVw>();


			var changeRequestVM = new ChangeRequestVM()
			{
				DocumentChangeRequest = DocumentChangeRequest.Data,
				EffectedDocumentsWithChange = EffectedDocumentsWithChanges,
				ActionTakenbyQualityTeam = ActionTakenbyQualityTeams
			};

			ChangeRequestReport changeRequestReport = new ChangeRequestReport();
			changeRequestReport.DataSource = new List<object>() { changeRequestVM };
			ViewData["Report"] = changeRequestReport;

			return View("~/Views/_ReportViewer.cshtml");


			//RiskManagement riskReport = new RiskManagement();
			//riskReport.DataSource = new List<RiskManagementVM>() { riskViewModel };

			//ViewData["RiskManagement"] = riskReport;

			//return View("~/Views/_ReportViewer.cshtml");

		}
	}
}
