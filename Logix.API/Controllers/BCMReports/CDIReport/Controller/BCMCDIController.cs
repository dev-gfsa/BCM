using Logix.API.Controllers.BCM.CDI;
using Logix.API.Controllers.BCMReports.BCAReport.DevReport;
using Logix.API.Controllers.BCMReports.CDIReport.DevReport;
using Logix.API.Controllers.BCMReports.CDIReport.ViewModel;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.BCM.CDI;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.CDIReport.Controller
{
	public class BCMCDIController : BaseBCMCDIApiController
	{
		private readonly IBCMCDIServiceManager _SrviesManager;

		public BCMCDIController(IBCMCDIServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try { 
			var MasterListDocument = await _SrviesManager.BcmCdiMasterListDocumentService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var ApprovingAuthority = await _SrviesManager.BcmCdiApprovingAuthorityService.GetAllVW(z => z.MasterDocId == id && z.IsDeleted == false);
			var ApprovingAuthoritys = ApprovingAuthority.Data?.ToList() ?? new List<BcmCdiApprovingAuthorityVw>();


			var ReviewingAuthority = await _SrviesManager.BcmCdiReviewingAuthorityService.GetAllVW(z => z.MasterDocId == id && z.IsDeleted == false);
			var ReviewingAuthoritys = ReviewingAuthority.Data?.ToList() ?? new List<BcmCdiReviewingAuthorityVw>();

			var CdiMasterListofRecordsIt = await _SrviesManager.BcmCdiMasterListofRecordsItService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var cdiViewModel = new BCMCDIVM()
			{
				MasterListDocument = MasterListDocument.Data,
				ApprovingAuthority = ApprovingAuthoritys,
				ReviewingAuthority = ReviewingAuthoritys,
				CdiMasterListofRecordsIt = CdiMasterListofRecordsIt.Data
			};

			BCMCDIReport cdiReport = new BCMCDIReport();
			cdiReport.DataSource = new List<object>() { cdiViewModel };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				cdiReport.ExportToPdf(reportStream);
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


		[HttpGet("ChangeRequest")]
		public async Task<IActionResult> ChangeRequest(long id)
		{
			try { 
			var DocumentChangeRequest = await _SrviesManager.BcmCdiDocumentChangeRequestService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var EffectedDocumentsWithChange = await _SrviesManager.BcmCdiEffectedDocumentsWithChangeService.GetAllVW(z => z.ChangeReqId == id && z.IsDeleted == false);
			var EffectedDocumentsWithChanges = EffectedDocumentsWithChange.Data?.ToList() ?? new List<BcmCdiEffectedDocumentsWithChangeVw>();


			var ActionTakenbyQualityTeam = await _SrviesManager.BcmCdiActionTakenbyQualityTeamService.GetAllVW(z => z.ChangeReqId == id && z.IsDeleted == false);
			var ActionTakenbyQualityTeams = ActionTakenbyQualityTeam.Data?.ToList() ?? new List<BcmCdiActionTakenbyQualityTeamVw>();


			var changeRequestVM = new BCMChangeRequestVM()
			{
				DocumentChangeRequest = DocumentChangeRequest.Data,
				EffectedDocumentsWithChange = EffectedDocumentsWithChanges,
				ActionTakenbyQualityTeam = ActionTakenbyQualityTeams
			};

			BCMChangeRequestReport changeRequestReport = new BCMChangeRequestReport();
			changeRequestReport.DataSource = new List<object>() { changeRequestVM };
			// تحويل التقرير إلى PDF
			var reportStream = new MemoryStream();
			changeRequestReport.ExportToPdf(reportStream);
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
