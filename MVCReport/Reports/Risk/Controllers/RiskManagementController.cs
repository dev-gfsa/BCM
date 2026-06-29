using DevExpress.XtraReports;
using DevExpress.XtraReports.UI;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.Risk.DevReports;
using MVCReport.Reports.Risk.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MVCReport.Reports.Risk.Controllers
{
    public class RiskManagementController : Controller
    {
        private readonly IBcmRiskServiceManager _SrviesManager;

        public RiskManagementController(IBcmRiskServiceManager bCMRiskServiceManager)
        {
            _SrviesManager = bCMRiskServiceManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(long id)
        {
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

            var riskViewModel = new RiskManagementVM()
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
				riskRating= riskRatings,
			};

            RiskManagement riskReport = new RiskManagement(riskViewModel);
            riskReport.DataSource = new List<object>() { riskViewModel };
            ViewData["Report"] = riskReport;

			return View("~/Views/_ReportViewer.cshtml");


			//RiskManagement riskReport = new RiskManagement();
			//riskReport.DataSource = new List<RiskManagementVM>() { riskViewModel };

			//ViewData["RiskManagement"] = riskReport;

			//return View("~/Views/_ReportViewer.cshtml");

		}

	}
}