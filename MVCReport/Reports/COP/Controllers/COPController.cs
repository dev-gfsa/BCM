using Logix.Application.DTOs.BCM.COP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.COP;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.COP.DevReports;
using MVCReport.Reports.COP.ViewModels;

namespace MVCReport.Reports.COP.Controllers
{
	public class COPController : Controller
	{
		private readonly ICopServiceManager _SrviesManager;

		public COPController(ICopServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
			var Outsourcingproposal = await _SrviesManager.BcmCopOutsourcingproposalService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var ProposalParticular = await _SrviesManager.BcmCopProposalParticularService.GetAll(z => z.ProposalId == id && z.IsDeleted == false);
			var ProposalParticulars = ProposalParticular.Data?.ToList() ?? new List<BcmCopProposalParticularDto>();
			var ProposalParticularsDoc = await _SrviesManager.BcmCopProposalParticularsDocService.GetAllVW(z => z.ProposalId == id && z.IsDeleted == false);
			var ProposalParticularsDocs = ProposalParticularsDoc.Data?.ToList() ?? new List<BcmCopProposalParticularsDocVw>();
			var OthersParticular = await _SrviesManager.BcmCopOthersParticularService.GetAll(z => z.ProposalId == id && z.IsDeleted == false);
			var OthersParticulars = OthersParticular.Data?.ToList() ?? new List<BcmCopOthersParticularDto>();

			var ExternalServiceProvider = await _SrviesManager.BcmCopExternalServiceProviderService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var copViewModel = new COPViewModels()
			{
				Outsourcingproposal = Outsourcingproposal.Data,
				ProposalParticular = ProposalParticulars,
				OthersParticular = OthersParticulars,
				ProposalParticularsDoc = ProposalParticularsDocs,
				ExternalServiceProvider = ExternalServiceProvider.Data
			};

			COPReport copReport = new COPReport();
			copReport.DataSource = new List<object>() { copViewModel };
			ViewData["Report"] = copReport;

			return View("~/Views/_ReportViewer.cshtml");
		}


		public async Task<IActionResult> ProviderAssessment(long id)
		{
			var ServiceProviderAssessmentChecklist = await _SrviesManager.BcmCopServiceProviderAssessmentChecklistService.GetOneVW(z => z.Id == id && z.IsDeleted == false);
			var ServiceProviderBcpassessmentChecklist = await _SrviesManager.BcmCopServiceProviderBcpassessmentChecklistService.GetAll(z => z.Chklistid == id && z.IsDeleted == false);
			var ServiceProviderBcpassessmentChecklists = ServiceProviderBcpassessmentChecklist.Data?.ToList() ?? new List<BcmCopServiceProviderBcpassessmentChecklistDto>();

			var providerAssessmentVM = new ProviderAssessmentVM()
			{
				ServiceProviderAssessmentChecklist = ServiceProviderAssessmentChecklist.Data,
				ServiceProviderBcpassessmentChecklist = ServiceProviderBcpassessmentChecklists,
			};

			ProviderAssessmentReport providerAssessmentReport = new ProviderAssessmentReport();
			providerAssessmentReport.DataSource = new List<object>() { providerAssessmentVM };
			ViewData["Report"] = providerAssessmentReport;

			return View("~/Views/_ReportViewer.cshtml");
		}
	}
}
