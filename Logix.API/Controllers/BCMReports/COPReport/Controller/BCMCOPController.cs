using Logix.API.Controllers.BCM.COP;
using Logix.API.Controllers.BCMReports.BCAReport.DevReport;
using Logix.API.Controllers.BCMReports.COPReport.DevReport;
using Logix.API.Controllers.BCMReports.COPReport.ViewModel;
using Logix.Application.DTOs.BCM.COP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.COP;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.COPReport.Controller
{
	public class BCMCOPController : BaseCopApiController
	{
		private readonly ICopServiceManager _SrviesManager;

		public BCMCOPController(ICopServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try { 
			var Outsourcingproposal = await _SrviesManager.BcmCopOutsourcingproposalService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var ProposalParticular = await _SrviesManager.BcmCopProposalParticularService.GetAll(z => z.ProposalId == id && z.IsDeleted == false);
			var ProposalParticulars = ProposalParticular.Data?.ToList() ?? new List<BcmCopProposalParticularDto>();
			var ProposalParticularsDoc = await _SrviesManager.BcmCopProposalParticularsDocService.GetAllVW(z => z.ProposalId == id && z.IsDeleted == false);
			var ProposalParticularsDocs = ProposalParticularsDoc.Data?.ToList() ?? new List<BcmCopProposalParticularsDocVw>();
			var OthersParticular = await _SrviesManager.BcmCopOthersParticularService.GetAll(z => z.ProposalId == id && z.IsDeleted == false);
			var OthersParticulars = OthersParticular.Data?.ToList() ?? new List<BcmCopOthersParticularDto>();

			var ExternalServiceProvider = await _SrviesManager.BcmCopExternalServiceProviderService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var copViewModel = new BCMCOPVM()
			{
				Outsourcingproposal = Outsourcingproposal.Data,
				ProposalParticular = ProposalParticulars,
				OthersParticular = OthersParticulars,
				ProposalParticularsDoc = ProposalParticularsDocs,
				ExternalServiceProvider = ExternalServiceProvider.Data
			};

			BCMCOPReport copReport = new BCMCOPReport();
			copReport.DataSource = new List<object>() { copViewModel };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				copReport.ExportToPdf(reportStream);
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

		[HttpGet("ProviderAssessment")]
		public async Task<IActionResult> ProviderAssessment(long id)
		{
			try { 
			var ServiceProviderAssessmentChecklist = await _SrviesManager.BcmCopServiceProviderAssessmentChecklistService.GetOneVW(z => z.Id == id && z.IsDeleted == false);
			var ServiceProviderBcpassessmentChecklist = await _SrviesManager.BcmCopServiceProviderBcpassessmentChecklistService.GetAll(z => z.Chklistid == id && z.IsDeleted == false);
			var ServiceProviderBcpassessmentChecklists = ServiceProviderBcpassessmentChecklist.Data?.ToList() ?? new List<BcmCopServiceProviderBcpassessmentChecklistDto>();

			var providerAssessmentVM = new BCMProviderAssessmentVM()
			{
				ServiceProviderAssessmentChecklist = ServiceProviderAssessmentChecklist.Data,
				ServiceProviderBcpassessmentChecklist = ServiceProviderBcpassessmentChecklists,
			};

			BCMProviderAssessmentReport providerAssessmentReport = new BCMProviderAssessmentReport();
			providerAssessmentReport.DataSource = new List<object>() { providerAssessmentVM };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				providerAssessmentReport.ExportToPdf(reportStream);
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
