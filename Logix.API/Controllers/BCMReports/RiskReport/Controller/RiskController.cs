using Logix.API.Controllers.BCM.Risk;
using Logix.API.Controllers.BCMReports.BCAReport.DevReport;
using Logix.API.Controllers.BCMReports.RiskReport.DevReport;
using Logix.API.Controllers.BCMReports.RiskReport.ViewModel;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.Risk;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.RiskReport.Controller
{
	public class RiskController : BaseRiskApiController
	{
		private readonly IBcmRiskServiceManager _SrviesManager;

		public RiskController(IBcmRiskServiceManager bCMRiskServiceManager)
		{
			_SrviesManager = bCMRiskServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try { 
			var risk = await _SrviesManager.BcmRiskService.GetOneVW(z => z.Id == id && z.IsDeleted == false);
			var riskRating = await _SrviesManager.BcmRiskRatingService.GetAll();
			var riskRatings = riskRating.Data?.ToList() ?? new List<BcmRiskRatingDto>();

			var riskAssessment = await _SrviesManager.BcmRiskAssessmentService.GetAll(z => z.Risksid == id && z.IsDeleted == false);
			var riskAssessments = riskAssessment.Data?.ToList() ?? new List<BcmRiskAssessmentDto>();


			var riskMitigation = await _SrviesManager.BcmRiskMitigationService.GetAllVW(z => z.Risksid == id && z.IsDeleted == false);
			var riskMitigations = riskMitigation.Data?.ToList() ?? new List<BcmRiskMitigationVw>();


			var riskRelatedProcess = await _SrviesManager.BcmRiskRelatedProcessService.GetAllVW(z => z.Risksid == id && z.IsDeleted == false);
			var riskRelatedProces = riskRelatedProcess.Data?.ToList() ?? new List<BcmRiskRelatedProcessVw>();


			var riskRelatedPolicy = await _SrviesManager.BcmRiskRelatedPolicyService.GetAllVW(z => z.Risksid == id && z.IsDeleted == false);
			var riskRelatedPolicys = riskRelatedPolicy.Data?.ToList() ?? new List<BcmRiskRelatedPolicyVw>();


			var riskRelatedDocument = await _SrviesManager.BcmRiskRelatedDocumentService.GetAllVW(z => z.Risksid == id && z.IsDeleted == false);
			var riskRelatedDocuments = riskRelatedDocument.Data?.ToList() ?? new List<BcmRiskRelatedDocumentsVw>();


			var riskDepartment = await _SrviesManager.BcmRiskDepartmentOwnerService.GetAllVW(z => z.Risksid == id && z.IsDeleted == false);
			var riskDepartments = riskDepartment.Data?.ToList() ?? new List<BcmRiskDepartmentOwnerVw>();


			var riskTreatment = await _SrviesManager.BcmRiskTreatmentService.GetAllVW(z => z.Risksid == id && z.IsDeleted == false);
			var riskTreatments = riskTreatment.Data?.ToList() ?? new List<BcmRiskTreatmentVw>();


			var treatmentSupportingDoc = await _SrviesManager.BcmRiskTreatmentSupportingDocService.GetAll(z => z.RiskTreatmentId == id && z.IsDeleted == false);
			var treatmentSupportingDocs = treatmentSupportingDoc.Data?.ToList() ?? new List<BcmRiskTreatmentSupportingDocDto>();


			var treatmentFollowDoc = await _SrviesManager.BcmRiskTreatmentFollowUpService.GetAll(z => z.RiskTreatmentId == id && z.IsDeleted == false);
			var treatmentFollowDocs = treatmentFollowDoc.Data?.ToList() ?? new List<BcmRiskTreatmentFollowUpDto>();

			var riskVM = new RiskVM()
			{
				Risk = risk.Data,
				RiskAssessment = riskAssessments,
				RiskMitigation = riskMitigations,
				RiskRelatedProcess = riskRelatedProces,
				RiskRelatedPolicy = riskRelatedPolicys,
				RiskRelatedDocument = riskRelatedDocuments,
				RiskDepartment = riskDepartments,
				RiskTreatment = riskTreatments,
				TreatmentSupportingDoc = treatmentSupportingDocs,
				TreatmentFollowDoc = treatmentFollowDocs,
				riskRating = riskRatings,
			};

				RiskBcmRep riskReport = new RiskBcmRep(riskVM);
			riskReport.DataSource = new List<object>() { riskVM };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				riskReport.ExportToPdf(reportStream);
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
