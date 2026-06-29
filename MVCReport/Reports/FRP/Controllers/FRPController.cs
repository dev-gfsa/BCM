using Logix.Application.DTOs.BCM.FRP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.FRP;
using Logix.Domain.BCM.WCP;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.FRP.DevReports;
using MVCReport.Reports.FRP.ViewModels;
using MVCReport.Reports.WCP.DevReports;
using MVCReport.Reports.WCP.ViewModels;

namespace MVCReport.Reports.FRP.Controllers
{
	public class FRPController : Controller
	{
			private readonly IBCMFRPServiceManager _SrviesManager;

			public FRPController(IBCMFRPServiceManager bCMRiskServiceManager)
			{
				_SrviesManager = bCMRiskServiceManager;
			}

			[HttpGet]
			public async Task<IActionResult> Index(long id)
			{
				var RecoverPlan = await _SrviesManager.BcmFrpRecoverPlanService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

				var InternalContactList = await _SrviesManager.BcmFrpInternalContactListService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var InternalContactLists = InternalContactList.Data?.ToList() ?? new List<BcmFrpInternalContactListVw>();


				var ExternalContactList = await _SrviesManager.BcmFrpExternalContactListService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var ExternalContactLists = ExternalContactList.Data?.ToList() ?? new List<BcmFrpExternalContactListVw>();


				var FunctionsContact = await _SrviesManager.BcmFrpFunctionsContactService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var FunctionsContacts = FunctionsContact.Data?.ToList() ?? new List<BcmFrpFunctionsContactVw>();


				var InternalDependency = await _SrviesManager.BcmFrpInternalDependencyService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var InternalDependencys = InternalDependency.Data?.ToList() ?? new List<BcmFrpInternalDependencyVw>();


				var ExternalDependency = await _SrviesManager.BcmFrpExternalDependencyService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var ExternalDependencys = ExternalDependency.Data?.ToList() ?? new List<BcmFrpExternalDependencyVw>();


				var ResourcesRequired = await _SrviesManager.BcmFrpResourcesRequiredService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var ResourcesRequireds = ResourcesRequired.Data?.ToList() ?? new List<BcmFrpResourcesRequiredVw>();


				var RegulatoryReport = await _SrviesManager.BcmFrpRegulatoryReportService.GetAll(z => z.FunctionRpid == id && z.IsDeleted == false);
				var RegulatoryReports = RegulatoryReport.Data?.ToList() ?? new List<BcmFrpRegulatoryReportDto>();


				var RecoveryTeam = await _SrviesManager.BcmFrpRecoveryTeamService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var RecoveryTeams = RecoveryTeam.Data?.ToList() ?? new List<BcmFrpRecoveryTeamsVw>();


				var RecoveryLocation = await _SrviesManager.BcmFrpRecoveryLocationService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var RecoveryLocations = RecoveryLocation.Data?.ToList() ?? new List<BcmFrpRecoveryLocationsVw>();



				var ReuqiredDocument = await _SrviesManager.BcmFrpReuqiredDocumentService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var ReuqiredDocuments = ReuqiredDocument.Data?.ToList() ?? new List<BcmFrpReuqiredDocumentsVw>();


				var RecordsFile = await _SrviesManager.BcmFrpRecordsFileService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var RecordsFiles = RecordsFile.Data?.ToList() ?? new List<BcmFrpRecordsFilesVw>();


				var RecoveryScenario = await _SrviesManager.BcmFrpRecoveryScenarioService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
				var RecoveryScenarios = RecoveryScenario.Data?.ToList() ?? new List<BcmFrpRecoveryScenariosVw>();

			var ScenarioActivitie = await _SrviesManager.BcmFrpScenarioActivityService.GetAllVW(z => z.RecoveryScenariosId == id && z.IsDeleted == false);
			var ScenarioActivities = ScenarioActivitie.Data?.ToList() ?? new List<BcmFrpScenarioActivitiesVw>();


			var PreRequisiteChecklist = await _SrviesManager.BcmFrpPreRequisiteChecklistService.GetAllVW(z => z.FunctionRpid == id && z.IsDeleted == false);
			   var PreRequisiteChecklists = PreRequisiteChecklist.Data?.ToList() ?? new List<BcmFrpPreRequisiteChecklistVw>();


			var frpViewModel = new FRPViewModel()
				{
				RecoverPlan = RecoverPlan.Data,
				InternalContactList = InternalContactLists,
				ExternalContactList = ExternalContactLists,
				FunctionsContact = FunctionsContacts,
				InternalDependency = InternalDependencys,
				ExternalDependency = ExternalDependencys,
				ResourcesRequired = ResourcesRequireds,
				RegulatoryReport = RegulatoryReports,
				RecoveryTeam = RecoveryTeams,
				RecoveryLocation = RecoveryLocations,
				ReuqiredDocument = ReuqiredDocuments,
				RecordsFile = RecordsFiles,
				RecoveryScenario = RecoveryScenarios,
				ScenarioActivitie = ScenarioActivities,
				PreRequisiteChecklist = PreRequisiteChecklists
			};

			FRPReport frpReport = new FRPReport();
			frpReport.DataSource = new List<object>() { frpViewModel };
				ViewData["Report"] = frpReport;

				return View("~/Views/_ReportViewer.cshtml");

			}
	}
}
