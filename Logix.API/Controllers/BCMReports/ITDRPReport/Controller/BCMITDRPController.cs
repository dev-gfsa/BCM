using Logix.API.Controllers.BCM.ITDRP;
using Logix.API.Controllers.BCMReports.ITDRPReport.DevReport;
using Logix.API.Controllers.BCMReports.ITDRPReport.ViewModel;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.ITDRP;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.ITDRPReport.Controller
{
	public class BCMITDRPController : BaseITDRPApiController
	{
		private readonly IBCMItdrpServiceManager _SrviesManager;

		public BCMITDRPController(IBCMItdrpServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try
			{
			var ItdrpPlan = await _SrviesManager.BcmItdrpPlanService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var Location = await _SrviesManager.BcmItdrpItlocationService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var Locations = Location.Data?.ToList() ?? new List<BcmItdrLocationsVw>();


			var Approver = await _SrviesManager.BcmItdrpApproverService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var Approvers = Approver.Data?.ToList() ?? new List<BcmItdrApproversVw>();


			var Document = await _SrviesManager.BcmItdrpRelatedDocumentService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var Documents = Document.Data?.ToList() ?? new List<BcmItdrDocumentsVw>();


			var Reviewer = await _SrviesManager.BcmItdrpReviewerService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var Reviewers = Reviewer.Data?.ToList() ?? new List<BcmItdrReviewersVw>();


			var Vendor = await _SrviesManager.BcmItdrpVendorService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var Vendors = Vendor.Data?.ToList() ?? new List<BcmItdrVendorsVw>();


			var RelatedPlan = await _SrviesManager.BcmItdrpRelatedPlanService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var RelatedPlans = RelatedPlan.Data?.ToList() ?? new List<BcmItdrRelatedPlanVw>();


			var RecoveryStep = await _SrviesManager.BcmItdrpRecoveryStepService.GetAll(z => z.ItdrplanId == id && z.IsDeleted == false);
			var RecoverySteps = RecoveryStep.Data?.ToList() ?? new List<BcmItdrpRecoveryStepDto>();


			var PeriodicRecoverTest = await _SrviesManager.BcmItdrpPeriodicRecoverTestService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var PeriodicRecoverTests = PeriodicRecoverTest.Data?.ToList() ?? new List<BcmItdrPeriodicRecoverTestsVw>();


			var TestPlanSchedule = await _SrviesManager.BcmItdrpTestPlanScheduleService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var TestPlanSchedules = TestPlanSchedule.Data?.ToList() ?? new List<BcmItdrTestPlanScheduleVw>();



			var RecoveryTeamContact = await _SrviesManager.BcmItdrpRecoveryTeamContactService.GetAllVW(z => z.ItdrplanId == id && z.IsDeleted == false);
			var RecoveryTeamContacts = RecoveryTeamContact.Data?.ToList() ?? new List<BcmItdrRecoveryTeamContactVw>();


			var ServicesandApp = await _SrviesManager.BcmItdrpServicesandAppService.GetAll(z => z.ItdrplanId == id && z.IsDeleted == false);
			var ServicesandApps = ServicesandApp.Data?.ToList() ?? new List<BcmItdrpServicesandAppDto>();


			var ServicesAttribute = await _SrviesManager.BcmItdrpServicesAttributeService.GetAll(z => z.ItserviceId == id && z.IsDeleted == false);
			var ServicesAttributes = ServicesAttribute.Data?.ToList() ?? new List<BcmItdrpServicesAttributeDto>();

			var itrdpViewModel = new BCMITDRPVM()
			{
				ItdrpPlan = ItdrpPlan.Data,
				Location = Locations,
				Approver = Approvers,
				Document = Documents,
				Reviewer = Reviewers,
				Vendor = Vendors,
				RelatedPlan = RelatedPlans,
				RecoveryStep = RecoverySteps,
				PeriodicRecoverTest = PeriodicRecoverTests,
				TestPlanSchedule = TestPlanSchedules,
				RecoveryTeamContact = RecoveryTeamContacts,
				ServicesandApp = ServicesandApps,
				ServicesAttribute = ServicesAttributes,
			};

			BCMITDRPReport itdrpReport = new BCMITDRPReport();
			itdrpReport.DataSource = new List<object>() { itrdpViewModel };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				itdrpReport.ExportToPdf(reportStream);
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
