using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.BCM.BCA;
using Logix.Domain.BCM.Crises;
using Microsoft.AspNetCore.Mvc;
using Logix.API.Controllers.BCM.Crises;
using Logix.API.Controllers.BCMReports.CMPReport.ViewModel;
using Logix.API.Controllers.BCMReports.CMPReport.DevReport;
using Serilog;
using System.Numerics;

namespace Logix.API.Controllers.BCMReports.CMPReport.Controller
{
	public class BCMCMPController : BaseBCMCrisesApiController
	{
		private readonly IBCMCrisesServiceManager _CrisesServiceManager;
		private readonly IBcaServiceManager bcaServiceManager;

		public BCMCMPController(IBCMCrisesServiceManager crisesServiceManager, IBcaServiceManager bcaServiceManager)
		{
			_CrisesServiceManager = crisesServiceManager;
			this.bcaServiceManager = bcaServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long Id)
		{
			try
			{
				var Crises = await _CrisesServiceManager.BcmCmpCriseEventService.GetOneVW(x => x.Id == Id && x.IsDeleted == false);
				//if (!Crises.Succeeded)
				//{
				//	return Ok(Crises.Status.message);
				//}


				var Loction = await _CrisesServiceManager.BcmCmpImpcatedLocationsByEventService.GetAllVW(x => x.CrisesEventId == Id && x.IsDeleted == false);
				var Loctions = Loction.Data.ToList() ?? new List<BcmCmpImpcatedLocationsByEventVw>();

				var Employee = await _CrisesServiceManager.BcmCmpImpcatedEmpByEventService.GetAllVW(x => x.CrisesEventId == Id && x.IsDeleted == false);
				var Employees = Employee.Data.ToList() ?? new List<BcmCmpImpcatedEmpByEventVw>();

				var prosess = await _CrisesServiceManager.BcmCmpImpcatedProcessesByEventService.GetAllVW(x => x.CrisesEventId == Id && x.IsDeleted == false);
				var processes = prosess.Data.ToList() ?? new List<BcmCmpImpcatedProcessesByEventVw>();

				var Vendor = await _CrisesServiceManager.BcmCmpImpcatedVendorsByEventService.GetAllVW(x => x.CrisesEventId == Id && x.IsDeleted == false);
				var Vendors = Vendor.Data.ToList() ?? new List<BcmCmpImpcatedVendorsByEventVw>();

				var Applaction = await _CrisesServiceManager.BcmCmpImpcatedApplicationService.GetAllVW(x => x.BcmCmpCrisesEventId == Id && x.IsDeleted == false);
				var Applactions = Applaction.Data.ToList() ?? new List<BcmCmpImpcatedApplicationsVw>();

				var Improvement = await _CrisesServiceManager.BcmCmpCrisesImproveRecomendationService.GetAll(x => x.BcmCrisesEventId == Id && x.IsDeleted == false);
				var Improvements = Improvement.Data.ToList() ?? new List<BcmCmpCrisesImproveRecomendationDto>();

				var QualitativeAssessmentCheckList = await _CrisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetQualitativeAssessment(Id);
				var QualitativeAssessmentCheckLists = QualitativeAssessmentCheckList.Data.ToList() ?? new List<BcmCmpQualitativeAssessmentCheckListDto>();



				List<BCMDamageAssessment> assessments = new List<BCMDamageAssessment>();

				var Assment = await _CrisesServiceManager.BcmCmpDamageAssetAssessmentService.GetAllVW(x => x.IsDeleted == false && x.CrisesEventId == Id);

				var detail = await _CrisesServiceManager.BcmCmpDamagedAssetsDetailService.GetAllVW(x => x.IsDeleted == false);
				var list = detail.Data.AsQueryable();

				if (Assment.Data.Count() > 0)
				{

					foreach (var item in Assment.Data)
					{
						var Assessment = new BCMDamageAssessment();
						Assessment.DamageAssetAssessment = item;
						Assessment.DamagedAssetsDetailVws = list.Where(x => x.DamageAssetId == item.Id).ToList();

						assessments.Add(Assessment);

					}
				}

				var CrisisManagementPlan = await _CrisesServiceManager.BcmCmpCrisisManagementPlanService.GetAllVW(x => x.CrisesEventId == Id && x.IsDeleted == false);
				var CrisisManagementPlans = CrisisManagementPlan.Data.ToList() ?? new List<BcmCmpCrisisManagementPlanVw>();

				var ImprovementActionPlan = await bcaServiceManager.BcmBcaImprovementActionPlanService.GetAllVW(x => x.EeventCriseId == Id && x.IsDeleted == false);
				var ImprovementActionPlans = ImprovementActionPlan.Data.ToList() ?? new List<BcmBcaImprovementActionPlanVw>();

				var CrisesEventTeam = await _CrisesServiceManager.BcmCmpCrisesEventTeamService.GetAllVW(x => x.BcmCrisesEventId == Id && x.IsDeleted == false);
				var CrisesEventTeams = CrisesEventTeam.Data.ToList() ?? new List<BcmCmpCrisesEventTeamVw>();

				var CrisesEvent = new BCMCrisesEventVM
				{
					CriseEvent = Crises.Data,
					ImpcatedLocationsByEvents = Loctions,
					ImpcatedEmpByEvents = Employees,
					ImpcatedApplications = Applactions,
					ImpcatedVendorsByEventVws = Vendors,
					ImpcatedProcessesByEventVws = processes,
					damageAssessments = assessments,
					CrisesImproveRecomendationDtos = Improvements,
					QualitativeAssessmentCheckList = QualitativeAssessmentCheckLists,
					bcmBcaImprovementActionPlans = ImprovementActionPlans,
					CrisisManagementPlans = CrisisManagementPlans,
					CrisesEventTeam = CrisesEventTeams

				};


				BCMCrisesEventReport myreport = new BCMCrisesEventReport();
				myreport.DataSource = new List<object>() { CrisesEvent };

				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				myreport.ExportToPdf(reportStream);
				reportStream.Position = 0;

				// إرجاع الملف كـ PDF
				return File(reportStream, "application/pdf", $"Report_{Id}.pdf");
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return StatusCode(500, "Internal server error");
			}
		}


		[HttpGet("CrisisManagementPlan")]
		public async Task<IActionResult> CrisisManagementPlan(long Id)
		{
			try
			{

				var plan = await _CrisesServiceManager.BcmCmpCrisisManagementPlanService.GetOneVW(x => x.Id == Id && x.IsDeleted == false);
				if (!plan.Succeeded)
				{
					return Ok(plan.Status.message);
				}

				var commandCenter = await _CrisesServiceManager.BcmCmpCommandCenterService.GetCommandCenter(Id);

				var CommunicationChannels = await _CrisesServiceManager.BcmCmpCommunicationChannelService.GetCommunicationChannel(Id);

				var WCP = await _CrisesServiceManager.BcmCmpWarningandCommunicatioPlanService.GetAllVW(wcp => wcp.BcmCmplanId == Id && wcp.IsDeleted == false);
				var WCPS = WCP.Data.ToList() ?? new List<BcmCmpWarningandCommunicatioPlanVw>();

				var TestsExercises = await _CrisesServiceManager.BcmCmpTestsExerciseService.GetAllVW(te => te.BcmCmpPlanId == Id && te.IsDeleted == false);
				var RelatedExercise = TestsExercises.Data.ToList() ?? new List<BcmCmpTestsExercisesVw>();


				var RelatedBCP = await _CrisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.GetAllVW(bcp => bcp.PlanId == Id && bcp.IsDeleted == false);
				var RelatedBCPs = RelatedBCP.Data.ToList() ?? new List<BcmCmpOtherRequiredPlansActivatedPlanVw>();

				var TeamPlan = await _CrisesServiceManager.BcmCmpPlanTeamService.GetAllVW(team => team.BcmCmpPlanId == Id && team.IsDeleted == false);
				var TeamPlans = TeamPlan.Data.ToList() ?? new List<BcmCmpPlanTeamVw>();
				var cmp = new BCMCrisisManagementPlanVM()
				{
					CrisisManagementPlan = plan.Data,
					CmpOtherRequiredPlansActivatedPlanVw = RelatedBCPs,
					TestsExercisesVw = RelatedExercise,
					WarningandCommunicatioPlanVws = WCPS,
					CommandCenters = commandCenter,
					CommunicationChannel = CommunicationChannels,
					PlanTeams = TeamPlans


				};

				BCMCrisisManagementPlanReport myreport = new BCMCrisisManagementPlanReport();
				myreport.DataSource = new List<BCMCrisisManagementPlanVM>() { cmp };

				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				myreport.ExportToPdf(reportStream);
				reportStream.Position = 0;

				// إرجاع الملف كـ PDF
				return File(reportStream, "application/pdf", $"Report_{Id}.pdf");
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return StatusCode(500, "Internal server error");
			}



		}
	}
}
