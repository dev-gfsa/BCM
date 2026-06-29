using Logix.API.Controllers.BCM.Excersise;
using Logix.API.Controllers.BCMReports.ExercisesReport.DevReport;
using Logix.API.Controllers.BCMReports.ExercisesReport.ViewModel;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.ExercisesReport.Controller
{
	public class BCMExercisesController : BaseBCMExercisesApiController
	{
		private readonly IBCMEtExercisesServiceManager _SrviesManager;

		public BCMExercisesController(IBCMEtExercisesServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try { 
			var Exercises = await _SrviesManager.BcmEtExerciseService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var ParticipanetsVendor = await _SrviesManager.BcmEtParticipanetsVendorService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var ParticipanetsVendors = ParticipanetsVendor.Data?.ToList() ?? new List<BcmEtParticipanetsVendorsVw>();


			var RelatedBcp = await _SrviesManager.BcmEtRelatedBcpService.GetAllVW(z => z.EtExerciseId == id && z.IsDeleted == false);
			var RelatedBcps = RelatedBcp.Data?.ToList() ?? new List<BcmEtRelatedBcpVw>();


			var ExercisesSuccessCriteria = await _SrviesManager.BcmEtExercisesSuccessCriterionService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var ExercisesSuccessCriterias = ExercisesSuccessCriteria.Data?.ToList() ?? new List<BcmEtExercisesSuccessCriteriaVw>();


			var ExercisesTestCalender = await _SrviesManager.BcmEtExercisesTestCalenderService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var ExercisesTestCalenders = ExercisesTestCalender.Data?.ToList() ?? new List<BcmEtExercisesTestCalenderVw>();


			var ExercisesRecord = await _SrviesManager.BcmEtExercisesRecordService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var ExercisesRecords = ExercisesRecord.Data?.ToList() ?? new List<BcmEtExercisesRecordVw>();


			var ExercisesReport = await _SrviesManager.BcmEtExercisesReportService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var ExercisesReports = ExercisesReport.Data?.ToList() ?? new List<BcmEtExercisesReportVw>();


			var TableTopTestMethod = await _SrviesManager.BcmEtTableTopTestMethodService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var TableTopTestMethods = TableTopTestMethod.Data?.ToList() ?? new List<BcmEtTableTopTestMethodVw>();


			var TableTopPersonsInvolved = await _SrviesManager.BcmEtTableTopPersonsInvolvedService.GetAllVW(z => z.TopTestMethodId == id && z.IsDeleted == false);
			var TableTopPersonsInvolveds = TableTopPersonsInvolved.Data?.ToList() ?? new List<BcmEtTableTopPersonsInvolvedVw>();


			var TableTopRecoveryPlan = await _SrviesManager.BcmEtTableTopRecoveryPlanService.GetAllVW(z => z.TopTestMethodId == id && z.IsDeleted == false);
			var TableTopRecoveryPlans = TableTopRecoveryPlan.Data?.ToList() ?? new List<BcmEtTableTopRecoveryPlanVw>();



			var TableTopMethodDeficiencie = await _SrviesManager.BcmEtTableTopMethodDeficiencyService.GetAllVW(z => z.TopTestMethodId == id && z.IsDeleted == false);
			var TableTopMethodDeficiencies = TableTopMethodDeficiencie.Data?.ToList() ?? new List<BcmEtTableTopMethodDeficiencieVw>();


			var TableTopMethodVerification = await _SrviesManager.BcmEtTableTopMethodVerificationService.GetAllVW(z => z.TopTestMethodId == id && z.IsDeleted == false);
			var TableTopMethodVerifications = TableTopMethodVerification.Data?.ToList() ?? new List<BcmEtTableTopMethodVerificationVw>();


			var TableTopMethodReviewComment = await _SrviesManager.BcmEtTableTopMethodReviewCommentService.GetAllVW(z => z.TopTestMethodId == id && z.IsDeleted == false);
			var TableTopMethodReviewComments = TableTopMethodReviewComment.Data?.ToList() ?? new List<BcmEtTableTopMethodReviewCommentVw>();



			var SimulationTestMethod = await _SrviesManager.BcmEtSimulationTestMethodService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var SimulationTestMethods = SimulationTestMethod.Data?.ToList() ?? new List<BcmEtSimulationTestMethodVw>();


			var RolePlayOutTeam = await _SrviesManager.BcmEtRolePlayOutTeamService.GetAllVW(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var RolePlayOutTeams = RolePlayOutTeam.Data?.ToList() ?? new List<BcmEtRolePlayOutTeamVw>();


			var ControlActionTeam = await _SrviesManager.BcmEtControlActionTeamService.GetAllVW(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var ControlActionTeams = ControlActionTeam.Data?.ToList() ?? new List<BcmEtControlActionTeamVw>();


			var ExternalDependencie = await _SrviesManager.BcmEtExternalDependencyService.GetAllVW(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var ExternalDependencies = ExternalDependencie.Data?.ToList() ?? new List<BcmEtExternalDependenciesVw>();


			var RecoveryTeam = await _SrviesManager.BcmEtRecoveryTeamService.GetAllVW(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var RecoveryTeams = RecoveryTeam.Data?.ToList() ?? new List<BcmEtRecoveryTeamVw>();


			var SequenceActionSimulation = await _SrviesManager.BcmEtSequenceActionSimulationService.GetAll(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var SequenceActionSimulations = SequenceActionSimulation.Data?.ToList() ?? new List<BcmEtSequenceActionSimulationDto>();


			var AnalysisSimulation = await _SrviesManager.BcmEtAnalysisSimulationService.GetAll(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var AnalysisSimulations = AnalysisSimulation.Data?.ToList() ?? new List<BcmEtAnalysisSimulationDto>();


			var SimTestChangeRecommendation = await _SrviesManager.BcmEtSimTestChangeRecommendationService.GetAll(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var SimTestChangeRecommendations = SimTestChangeRecommendation.Data?.ToList() ?? new List<BcmEtSimTestChangeRecommendationDto>();


			var SimtestReviewComment = await _SrviesManager.BcmEtSimtestReviewCommentService.GetAllVW(z => z.SimTestMethodId == id && z.IsDeleted == false);
			var SimtestReviewComments = SimtestReviewComment.Data?.ToList() ?? new List<BcmEtSimtestReviewCommentVw>();



			var CheckListExerciseMethod = await _SrviesManager.BcmEtCheckListExerciseMethodService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var CheckListExerciseMethods = CheckListExerciseMethod.Data?.ToList() ?? new List<BcmEtCheckListExerciseMethodVw>();


			var CheckListItem = await _SrviesManager.BcmEtCheckListItemService.GetAll(z => z.ChlistExerciseMethodId == id && z.IsDeleted == false);
			var CheckListItems = CheckListItem.Data?.ToList() ?? new List<BcmEtCheckListItemDto>();


			var CheckListExerciseChangeRecommendation = await _SrviesManager.BcmEtCheckListExerciseChangeRecommendationService.GetAll(z => z.ChlistExerciseMethodId == id && z.IsDeleted == false);
			var CheckListExerciseChangeRecommendations = CheckListExerciseChangeRecommendation.Data?.ToList() ?? new List<BcmEtCheckListExerciseChangeRecommendationDto>();



			var CheckListExerciseReviewComment = await _SrviesManager.BcmEtCheckListExerciseReviewCommentService.GetAllVW(z => z.ChlistExerciseMethodId == id && z.IsDeleted == false);
			var CheckListExerciseReviewComments = CheckListExerciseReviewComment.Data?.ToList() ?? new List<BcmEtCheckListExerciseReviewCommentVw>();


			var CallTreeExerciseMethod = await _SrviesManager.BcmEtCallTreeExerciseMethodService.GetAllVW(z => z.ExerciseId == id && z.IsDeleted == false);
			var CallTreeExerciseMethods = CallTreeExerciseMethod.Data?.ToList() ?? new List<BcmEtCallTreeExerciseMethodVw>();

			var CallTreeExerciseListB = await _SrviesManager.BcmEtCallTreeExerciseListBService.GetAllVW(z => z.CallTreeExerciseMethodId == id && z.IsDeleted == false);
			var CallTreeExerciseListBs = CallTreeExerciseListB.Data?.ToList() ?? new List<BcmEtCallTreeExerciseListBVw>();

			var CallTreeReviewComment = await _SrviesManager.BcmEtCallTreeReviewCommentService.GetAllVW(z => z.CallTreeExerciseMethodId == id && z.IsDeleted == false);
			var CallTreeReviewComments = CallTreeReviewComment.Data?.ToList() ?? new List<BcmEtCallTreeReviewCommentVw>();


			var exercisesViewModel = new BCMExercisesVM()
			{
				Exercises = Exercises.Data,
				ParticipanetsVendor = ParticipanetsVendors,
				RelatedBcp = RelatedBcps,
				ExercisesSuccessCriteria = ExercisesSuccessCriterias,
				ExercisesTestCalender = ExercisesTestCalenders,
				ExercisesRecord = ExercisesRecords,
				ExercisesReport = ExercisesReports,
				TableTopTestMethod = TableTopTestMethods,
				TableTopPersonsInvolved = TableTopPersonsInvolveds,
				TableTopRecoveryPlan = TableTopRecoveryPlans,
				TableTopMethodDeficiencie = TableTopMethodDeficiencies,
				TableTopMethodVerification = TableTopMethodVerifications,
				TableTopMethodReviewComment = TableTopMethodReviewComments,

				SimulationTestMethod = SimulationTestMethods,
				RolePlayOutTeam = RolePlayOutTeams,
				ControlActionTeam = ControlActionTeams,
				RecoveryTeam = RecoveryTeams,
				ExternalDependencie = ExternalDependencies,
				SequenceActionSimulation = SequenceActionSimulations,
				AnalysisSimulation = AnalysisSimulations,
				SimTestChangeRecommendation = SimTestChangeRecommendations,
				SimtestReviewComment = SimtestReviewComments,


				CheckListExerciseMethod = CheckListExerciseMethods,
				CheckListItem = CheckListItems,
				CheckListExerciseChangeRecommendation = CheckListExerciseChangeRecommendations,
				CheckListExerciseReviewComment = CheckListExerciseReviewComments,
				CallTreeExerciseMethod = CallTreeExerciseMethods,
				CallTreeExerciseListB = CallTreeExerciseListBs,
				CallTreeReviewComment = CallTreeReviewComments,
			};
			//ExercisesReport
			BCMExercisesReport exercisesReport = new BCMExercisesReport();
			exercisesReport.DataSource = new List<object>() { exercisesViewModel };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				exercisesReport.ExportToPdf(reportStream);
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
