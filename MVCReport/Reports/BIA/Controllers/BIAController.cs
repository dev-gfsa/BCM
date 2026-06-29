using DevExpress.XtraReports;
using DevExpress.XtraReports.UI;
using Logix.Application.DTOs.BCM.BIA;

using Logix.Application.Interfaces.IServices.BCM;


using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.BIA.DevReports;
using MVCReport.Reports.BIA.ViewModels;
using Org.BouncyCastle.Crypto;

namespace MVCReport.Reports.BIA.Controllers
{
    public class BIAController : Controller
    {
        private readonly IBCMBIAServiceManager _SrviesManager;
        private readonly string[] _includesReviewer = { nameof(BcmBiaReviewerDto.BcmEmployee)};
        private readonly string[] _includesResourcesRequired = { nameof(BcmBiaResourcesRequiredDto.BcmApplication), nameof(BcmBiaResourcesRequiredDto.BcmLocation), nameof(BcmBiaResourcesRequiredDto.BcmVendor) };
        private readonly string[] _includesAuthor = { nameof(BcmBiaAuthorDto.BcmEmployee)};
        private readonly string[] _includesApproval = { nameof(BcmBiaApprovalDto.BcmEmployee) };
        private readonly string[] _includesInterRelatedActivity = { nameof(BcmBiaInterRelatedActivityDto.BcmProActivity) };
        private readonly string[] _includesMMR = { nameof(BcmBiaMMRDto.TimeLine) };
        private readonly string[] _includesAssessmen = { nameof(BcmBiaAssessmentDto.ProcessClassification), nameof(BcmBiaAssessmentDto.BcmProActivity)
            , nameof(BcmBiaAssessmentDto.BcmEmployee) , nameof(BcmBiaAssessmentDto.BcmDepartment) , nameof(BcmBiaAssessmentDto.BIAState) , nameof(BcmBiaAssessmentDto.BIACategory)  };
        private readonly string[] _includesDependencyOwner = { nameof(BcmBiaDependencyOwnerDto.BcmBiaDependency) };
        private readonly string _includesBcmBiaBFCategories =  nameof(BcmBiaBFCategoryDto.OptionList) ;



        public BIAController(IBCMBIAServiceManager bCMBIAServiceManager) 
        {
            _SrviesManager = bCMBIAServiceManager;
        }

        [HttpGet]
        public  async  Task<IActionResult> Index()
        {

            var bia = await _SrviesManager.BcmBiaAssessmentService.GetOne(z => z.Id == 2);
            var recoveriesActivities = await _SrviesManager.BcmBiaInterRelatedActivityService.GetAll(z => z.BcmBiaAssessmentId == 2);
            var recoveriesActivitieList = recoveriesActivities.Data?.ToList() ?? new List<BcmBiaInterRelatedActivityDto>();
            var assessmentvw = new BIABiaAssessmentVW()
            {
                Assessment = bia.Data,
                RecoveriesActivities = recoveriesActivitieList,
                //Approvals=null,
                //Reviewers=null,
                //Authors=null,
                //ResourcesRequired=null,
                //RPO=null

            };

            Assessment biareport = new Assessment();
            biareport.DataSource = new List<BIABiaAssessmentVW>() { assessmentvw };
           

            //myReport = biareport;


            //var name ="BiaAssessmentReport";
            ViewData["Report"] = biareport;

            return View("~/Views/_ReportViewer.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GenertReport(long id)
        {
            try
            {



                var bia = await _SrviesManager.BcmBiaAssessmentService.GetOne(z => z.Id == id && z.IsDeleted==false, _includesAssessmen);
                if (!bia.Succeeded) {
                    ViewData["RptException"] = bia.Status.message;

                    return View("~/Views/_ReportViewerError.cshtml");

                }
                var recoveriesActivities = await _SrviesManager.BcmBiaInterRelatedActivityService.GetAll(z => z.BcmBiaAssessmentId == id, _includesInterRelatedActivity);
                var recoveriesActivitieList = recoveriesActivities.Data?.ToList() ?? new List<BcmBiaInterRelatedActivityDto>();

                var Dependency = await _SrviesManager.BcmBiaDependencyService.GetAllDependency(id);
                var Depenedencys = Dependency.Data?.ToList() ?? new List<BcmBiaDependencyDto>();

                var BFCategorie = await _SrviesManager.BcmBiaBFCategoryService.GetAllBFCategory(x => x.BcmBiaAssessmentId == id && x.IsDeleted == false, _includesBcmBiaBFCategories);
                var BFCategories = BFCategorie.Data?.ToList() ?? new List<BcmBiaBFCategoryVW> { };

                var MMR = await _SrviesManager.BcmBiaMMRService.GetAll(x => x.BcmBiaAssessmentId == id && x.IsDeleted == false, _includesMMR);
                var MMRS = MMR?.Data?.ToList() ?? new List<BcmBiaMMRDto>();

                var aprrove = await _SrviesManager.BcmBiaApprovalService.GetAll(x => x.BcmBiaAssessmentId == id && x.IsDeleted == false, _includesApproval);
                var approves = aprrove.Data?.ToList() ?? new List<BcmBiaApprovalDto>();

                var Author = await _SrviesManager.BcmBiaAuthorService.GetAll(x => x.BcmBiaAssessmentId == id && x.IsDeleted == false, _includesAuthor);
                var Authors = Author.Data?.ToList() ?? new List<BcmBiaAuthorDto>();

                var Reviewer = await _SrviesManager.BcmBiaReviewerService.GetAll(x => x.BcmBiaAssessmentId == id && x.IsDeleted == false, _includesReviewer);
                var Reviews = Reviewer.Data?.ToList() ?? new List<BcmBiaReviewerDto>();

                var RPO = await _SrviesManager.BcmBiaRPOService.GetAll(x => x.BcmBiaAssessmentId == id && x.IsDeleted == false);
                var RPOs = RPO.Data?.ToList() ?? new List<BcmBiaRPODto>();
               
               
                var ResourcesRequired = await _SrviesManager.BcmBiaResourcesRequiredService.GetAll(x => x.BcmBiaAssessmentId == id && x.IsDeleted == false, _includesResourcesRequired);
                var Resources = ResourcesRequired.Data?.ToList() ?? new List<BcmBiaResourcesRequiredDto>();
                var assessmentvw = new BIABiaAssessmentVW()
                {
                    Assessment = bia.Data,
                    RecoveriesActivities = recoveriesActivitieList,
                    Approvals = approves,
                    Reviewers = Reviews,
                    Authors = Authors,
                    ResourcesRequired = Resources,
                    RPO = RPOs,
                    MMRs = MMRS,
                    Dependencys = Depenedencys,
                    BFCategories = BFCategories,
                  

                };

                Assessment1 biareport = new Assessment1();
                biareport.DataSource = new List<BIABiaAssessmentVW>() { assessmentvw };


                //myReport = biareport;


                //var name ="BiaAssessmentReport";
                ViewData["Report"] = biareport;

                return View("~/Views/_ReportViewer.cshtml");

            }
            catch (Exception ex)
            {
                ViewData["RptException"] = ex;

                return View("~/Views/_ReportViewerError.cshtml");
            }
        }
    }
}
