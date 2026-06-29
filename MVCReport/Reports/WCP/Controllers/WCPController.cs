using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.Risk;
using Logix.Domain.BCM.WCP;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.Risk.DevReports;
using MVCReport.Reports.Risk.ViewModels;
using MVCReport.Reports.WCP.DevReports;
using MVCReport.Reports.WCP.ViewModels;

namespace MVCReport.Reports.WCP.Controllers
{
	public class WCPController : Controller
	{
		private readonly IBCMWCPServiceManager _SrviesManager;

		public WCPController(IBCMWCPServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
			var Wcplan = await _SrviesManager.BcmWcpWcplanService.GetOne(z => z.Id == id && z.IsDeleted == false);

			var RelatedPlan = await _SrviesManager.BcmWcpRelatedPlanService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var RelatedPlans = RelatedPlan.Data?.ToList() ?? new List<BcmWcpRelatedPlansVw>();


			var RelatedDocuement = await _SrviesManager.BcmWcpRelatedDocuementService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var RelatedDocuements = RelatedDocuement.Data?.ToList() ?? new List<BcmWcpRelatedDocuementsVw>();


			var CommunicationMap = await _SrviesManager.BcmWcpCommunicationMapService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var CommunicationMaps = CommunicationMap.Data?.ToList() ?? new List<BcmWcpCommunicationMapsVw>();


			var CommMapsFact = await _SrviesManager.BcmWcpCommMapsFactService.GetAllVW(z => z.CommMapId == id && z.IsDeleted == false);
			var CommMapsFacts = CommMapsFact.Data?.ToList() ?? new List<BcmWcpCommMapsFactsVw>();


			var CommMapsSubFact = await _SrviesManager.BcmWcpCommMapsSubFactService.GetAllVW(z => z.FactId == id && z.IsDeleted == false);
			var CommMapsSubFacts = CommMapsSubFact.Data?.ToList() ?? new List<BcmWcpCommMapsSubFactsVw>();


			var ExternalCommunication = await _SrviesManager.BcmWcpExternalCommunicationService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var ExternalCommunications = ExternalCommunication.Data?.ToList() ?? new List<BcmWcpExternalCommunicationVw>();


			var RecordsDoc = await _SrviesManager.BcmWcpRecordsDocService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var RecordsDocs = RecordsDoc.Data?.ToList() ?? new List<BcmWcpRecordsDocsVw>();


			var CommunicationStructure = await _SrviesManager.BcmWcpCommunicationStructureService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var CommunicationStructures = CommunicationStructure.Data?.ToList() ?? new List<BcmWcpCommunicationStructureVw>();


			var EmployeeCommunicationDuringCrise = await _SrviesManager.BcmWcpEmployeeCommunicationDuringCrisesService.GetAllVW(z => z.WcplanId == id);
			var EmployeeCommunicationDuringCrises = EmployeeCommunicationDuringCrise.Data?.ToList() ?? new List<BcmWcpEmployeeCommunicationDuringCrisesVw>();



			var MediaCommunicationDuringCrise = await _SrviesManager.BcmWcpMediaCommunicationDuringCrisesService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var MediaCommunicationDuringCrises = MediaCommunicationDuringCrise.Data?.ToList() ?? new List<BcmWcpMediaCommunicationDuringCrisesVw>();


			var SocialMediaCommunicationDuringCrise = await _SrviesManager.BcmWcpSocialMediaCommunicationDuringCrisesService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var SocialMediaCommunicationDuringCrises = SocialMediaCommunicationDuringCrise.Data?.ToList() ?? new List<BcmWcpSocialMediaCommunicationDuringCrisesVw>();


			var ExternalStakeholdersCommDuringCrise = await _SrviesManager.BcmWcpExternalStakeholdersCommDuringCrisesService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var ExternalStakeholdersCommDuringCrises = ExternalStakeholdersCommDuringCrise.Data?.ToList() ?? new List<BcmWcpExternalStakeholdersCommDuringCrisesVw>();

			var ExternalStakeholdersCommAfterCrise = await _SrviesManager.BcmWcpExternalStakeholdersCommAfterCrisesService.GetAllVW(z => z.WcplanId == id && z.IsDeleted == false);
			var ExternalStakeholdersCommAfterCrises = ExternalStakeholdersCommAfterCrise.Data?.ToList() ?? new List<BcmWcpExternalStakeholdersCommAfterCrisesVw>();

			var wcpViewModel = new WCPViewModel()
			{
				Wcplan = Wcplan.Data,
				RelatedPlan = RelatedPlans,
				RelatedDocuement = RelatedDocuements,
				CommunicationMap = CommunicationMaps,
				CommMapsFact = CommMapsFacts,
				CommMapsSubFact = CommMapsSubFacts,
				ExternalCommunication = ExternalCommunications,
				RecordsDoc = RecordsDocs,
				CommunicationStructure = CommunicationStructures,
				EmployeeCommunicationDuringCrise = EmployeeCommunicationDuringCrises,
				MediaCommunicationDuringCrise = MediaCommunicationDuringCrises,
				SocialMediaCommunicationDuringCrise = SocialMediaCommunicationDuringCrises,
				ExternalStakeholdersCommDuringCrise = ExternalStakeholdersCommDuringCrises,
				ExternalStakeholdersCommAfterCrise = ExternalStakeholdersCommAfterCrises
			};

			WCPReport wcpReport = new WCPReport();
			wcpReport.DataSource = new List<object>() { wcpViewModel };
			ViewData["Report"] = wcpReport;

			return View("~/Views/_ReportViewer.cshtml");


			//RiskManagement riskReport = new RiskManagement();
			//riskReport.DataSource = new List<RiskManagementVM>() { riskViewModel };

			//ViewData["RiskManagement"] = riskReport;

			//return View("~/Views/_ReportViewer.cshtml");

		}
	}
}
