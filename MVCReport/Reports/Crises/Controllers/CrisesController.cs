using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.Crises;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.Crises.DevReports;
using MVCReport.Reports.Crises.ViewModels;
using MVCReport.Reports.Exercises.ViewModels;

namespace MVCReport.Reports.Crises.Controllers
{
	public class CrisesController : Controller
	{
		private readonly IBCMCrisesServiceManager _SrviesManager;
		public CrisesController(IBCMCrisesServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
			var CriseEvent = await _SrviesManager.BcmCmpCriseEventService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var ImpcatedLocationsByEvent = await _SrviesManager.BcmCmpImpcatedLocationsByEventService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var ImpcatedLocationsByEvents = ImpcatedLocationsByEvent.Data?.ToList() ?? new List<BcmCmpImpcatedLocationsByEventVw>();


			var ImpcatedProcessesByEvent = await _SrviesManager.BcmCmpImpcatedProcessesByEventService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var ImpcatedProcessesByEvents = ImpcatedProcessesByEvent.Data?.ToList() ?? new List<BcmCmpImpcatedProcessesByEventVw>();


			var ImpcatedVendorsByEvent = await _SrviesManager.BcmCmpImpcatedVendorsByEventService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var ImpcatedVendorsByEvents = ImpcatedVendorsByEvent.Data?.ToList() ?? new List<BcmCmpImpcatedVendorsByEventVw>();


			var ImpcatedEmpByEvent = await _SrviesManager.BcmCmpImpcatedEmpByEventService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var ImpcatedEmpByEvents = ImpcatedEmpByEvent.Data?.ToList() ?? new List<BcmCmpImpcatedEmpByEventVw>();


			var ImpcatedApplication = await _SrviesManager.BcmCmpImpcatedApplicationService.GetAllVW(z => z.BcmCmpCrisesEventId == id && z.IsDeleted == false);
			var ImpcatedApplications = ImpcatedApplication.Data?.ToList() ?? new List<BcmCmpImpcatedApplicationsVw>();


			var CrisisManagementPlan = await _SrviesManager.BcmCmpCrisisManagementPlanService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var CrisisManagementPlans = CrisisManagementPlan.Data?.ToList() ?? new List<BcmCmpCrisisManagementPlanVw>();


			var PlanTeam = await _SrviesManager.BcmCmpPlanTeamService.GetAllVW(z => z.BcmCmpPlanId == id && z.IsDeleted == false);
			var PlanTeams = PlanTeam.Data?.ToList() ?? new List<BcmCmpPlanTeamVw>();


			var CommandCenter = await _SrviesManager.BcmCmpCommandCenterService.GetAllVW(z => z.PlanId == id && z.IsDeleted == false);
			var CommandCenters = CommandCenter.Data?.ToList() ?? new List<BcmCmpCommandCenterVw>();


			var SetupCommandCenter = await _SrviesManager.BcmCmpSetupCommandCenterService.GetAllVW(z => z.CommandCenterId == id && z.IsDeleted == false);
			var SetupCommandCenters = SetupCommandCenter.Data?.ToList() ?? new List<BcmCmpSetupCommandCenterVw>();



			var CommunicationChannel = await _SrviesManager.BcmCmpCommunicationChannelService.GetAllVW(z => z.PlanId == id && z.IsDeleted == false);
			var CommunicationChannels = CommunicationChannel.Data?.ToList() ?? new List<BcmCmpCommunicationChannelsVw>();


			var WarningandCommunicatioPlan = await _SrviesManager.BcmCmpWarningandCommunicatioPlanService.GetAllVW(z => z.WcpanId == id && z.IsDeleted == false);
			var WarningandCommunicatioPlans = WarningandCommunicatioPlan.Data?.ToList() ?? new List<BcmCmpWarningandCommunicatioPlanVw>();


			var OtherRequiredPlansActivatedPlan = await _SrviesManager.BcmCmpOtherRequiredPlansActivatedPlanService.GetAllVW(z => z.PlanId == id && z.IsDeleted == false);
			var OtherRequiredPlansActivatedPlans = OtherRequiredPlansActivatedPlan.Data?.ToList() ?? new List<BcmCmpOtherRequiredPlansActivatedPlanVw>();



			var DamageAssetAssessment = await _SrviesManager.BcmCmpDamageAssetAssessmentService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var DamageAssetAssessments = DamageAssetAssessment.Data?.ToList() ?? new List<BcmCmpDamageAssetAssessmentVw>();


			var DamagedAssetsDetail = await _SrviesManager.BcmCmpDamagedAssetsDetailService.GetAllVW(z => z.DamageAssetId == id && z.IsDeleted == false);
			var DamagedAssetsDetails = DamagedAssetsDetail.Data?.ToList() ?? new List<BcmCmpDamagedAssetsDetailVw>();


			var QualitativeAssessmentCheckList = await _SrviesManager.BcmCmpQualitativeAssessmentCheckListService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var QualitativeAssessmentCheckLists = QualitativeAssessmentCheckList.Data?.ToList() ?? new List<BcmCmpQualitativeAssessmentCheckListVw>();


			var QualitativeAssessmentCheckListItem = await _SrviesManager.BcmCmpQualitativeAssessmentCheckListItemService.GetAll(z => z.CheckListId == id && z.IsDeleted == false);
			var QualitativeAssessmentCheckListItems = QualitativeAssessmentCheckListItem.Data?.ToList() ?? new List<BcmCmpQualitativeAssessmentCheckListItemDto>();


			var CrisesImproveRecomendation = await _SrviesManager.BcmCmpCrisesImproveRecomendationService.GetAllVW(z => z.BcmCrisesEventId == id && z.IsDeleted == false);
			var CrisesImproveRecomendations = CrisesImproveRecomendation.Data?.ToList() ?? new List<BcmCmpCrisesImproveRecomendationVw>();


			var TestsExercise = await _SrviesManager.BcmCmpTestsExerciseService.GetAllVW(z => z.BcmCmpPlanId == id && z.IsDeleted == false);
			var TestsExercises = TestsExercise.Data?.ToList() ?? new List<BcmCmpTestsExercisesVw>();


			var RelatedComuncationPlan = await _SrviesManager.BcmCmpRelatedComuncationPlanService.GetAll(z => z.BcmRelatedPlanId == id && z.IsDeleted == false);
			var RelatedComuncationPlans = RelatedComuncationPlan.Data?.ToList() ?? new List<BcmCmpRelatedComuncationPlanDto>();


			var ExternalVendorCommuncation = await _SrviesManager.BcmCmpExternalVendorCommuncationService.GetAllVW(z => z.BcmCrisesEventId == id && z.IsDeleted == false);
			var ExternalVendorCommuncations = ExternalVendorCommuncation.Data?.ToList() ?? new List<BcmCmpExternalVendorCommuncationVw>();


			var CrisisEventManagementPlan = await _SrviesManager.BcmCmpCrisisEventManagementPlanService.GetAllVW(z => z.CrisesEventId == id && z.IsDeleted == false);
			var CrisisEventManagementPlans = CrisisEventManagementPlan.Data?.ToList() ?? new List<BcmCmpCrisisEventManagementPlansVw>();



			var CrisesEventTeam = await _SrviesManager.BcmCmpCrisesEventTeamService.GetAllVW(z => z.BcmCrisesEventId == id && z.IsDeleted == false);
			var CrisesEventTeams = CrisesEventTeam.Data?.ToList() ?? new List<BcmCmpCrisesEventTeamVw>();


			var CommunicationChannelsTargetAudianceType = await _SrviesManager.BcmCmpCommunicationChannelsTargetAudianceTypeService.GetAllVW(z => z.CommunicationChanneId == id && z.IsDeleted == false);
			var CommunicationChannelsTargetAudianceTypes = CommunicationChannelsTargetAudianceType.Data?.ToList() ?? new List<BcmCmpCommunicationChannelsTargetAudianceTypeVw>();


			var CommandCenterPland = await _SrviesManager.BcmCmpCommandCenterPlandService.GetAllVW(z => z.BcmCommandCenterId == id && z.IsDeleted == false);
			var CommandCenterPlands = CommandCenterPland.Data?.ToList() ?? new List<BcmCmpCommandCenterPlandVw>();



			var CmpCasue = await _SrviesManager.BcmCmpCasueService.GetAllVW(z => z.BcmCmpCriseTypeId == id && z.IsDeleted == false);
			var CmpCasues = CmpCasue.Data?.ToList() ?? new List<BcmCmpBcmCmpCasueVw>();

			var criseViewModel = new CriseViewModel()
			{
				CriseEvent = CriseEvent.Data,
				ImpcatedLocationsByEvent = ImpcatedLocationsByEvents,
				ImpcatedProcessesByEvent = ImpcatedProcessesByEvents,
				ImpcatedVendorsByEvent = ImpcatedVendorsByEvents,
				ImpcatedEmpByEvent = ImpcatedEmpByEvents,
				ImpcatedApplication = ImpcatedApplications,

				CrisisManagementPlan = CrisisManagementPlans,
				PlanTeam = PlanTeams,
				CommandCenter = CommandCenters,
				SetupCommandCenter = SetupCommandCenters,
				CommunicationChannel = CommunicationChannels,
				WarningandCommunicatioPlan = WarningandCommunicatioPlans,
				OtherRequiredPlansActivatedPlan = OtherRequiredPlansActivatedPlans,

				DamageAssetAssessment = DamageAssetAssessments,
				DamagedAssetsDetail = DamagedAssetsDetails,
				QualitativeAssessmentCheckList = QualitativeAssessmentCheckLists,
				QualitativeAssessmentCheckListItem = QualitativeAssessmentCheckListItems,
				CrisesImproveRecomendation = CrisesImproveRecomendations,
				//RelatedPlan = RelatedPlans,
				TestsExercise = TestsExercises,
				RelatedComuncationPlan = RelatedComuncationPlans,



				ExternalVendorCommuncation = ExternalVendorCommuncations,
				CrisisEventManagementPlan = CrisisEventManagementPlans,
				CrisesEventTeam = CrisesEventTeams,
				CommunicationChannelsTargetAudianceType = CommunicationChannelsTargetAudianceTypes,
				CommandCenterPland = CommandCenterPlands,
				CmpCasue = CmpCasues,
			};
			//ExercisesReport
			CrisesReport crisesReport = new CrisesReport();
			crisesReport.DataSource = new List<object>() { criseViewModel };
			ViewData["Report"] = crisesReport;

			return View("~/Views/_ReportViewer.cshtml");

		}
	}
}
