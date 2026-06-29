using Logix.API.Controllers.BCM.BIA;
using Logix.API.Controllers.BCMReports.BCAReport.DevReport;
using Logix.API.Controllers.BCMReports.BIAReport.DevReport;
using Logix.API.Controllers.BCMReports.BIAReport.ViewModel;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IServices.BCM;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.BIAReport.Controllers
{
	public class BCMBIAController : BaseBCMBIAApiController
	{
		private readonly IBCMBIAServiceManager _SrviesManager;
		private readonly string[] _includesReviewer = { nameof(BcmBiaReviewerDto.BcmEmployee) };
		private readonly string[] _includesResourcesRequired = { nameof(BcmBiaResourcesRequiredDto.BcmApplication), nameof(BcmBiaResourcesRequiredDto.BcmLocation), nameof(BcmBiaResourcesRequiredDto.BcmVendor) };
		private readonly string[] _includesAuthor = { nameof(BcmBiaAuthorDto.BcmEmployee) };
		private readonly string[] _includesApproval = { nameof(BcmBiaApprovalDto.BcmEmployee) };
		private readonly string[] _includesInterRelatedActivity = { nameof(BcmBiaInterRelatedActivityDto.BcmProActivity) };
		private readonly string[] _includesMMR = { nameof(BcmBiaMMRDto.TimeLine) };
		private readonly string[] _includesAssessmen = { nameof(BcmBiaAssessmentDto.ProcessClassification), nameof(BcmBiaAssessmentDto.BcmProActivity)
			, nameof(BcmBiaAssessmentDto.BcmEmployee) , nameof(BcmBiaAssessmentDto.BcmDepartment) , nameof(BcmBiaAssessmentDto.BIAState) , nameof(BcmBiaAssessmentDto.BIACategory)  };
		private readonly string[] _includesDependencyOwner = { nameof(BcmBiaDependencyOwnerDto.BcmBiaDependency) };
		private readonly string _includesBcmBiaBFCategories = nameof(BcmBiaBFCategoryDto.OptionList);
        private readonly string[] _includes = { nameof(BcmBiaImpactDto.BcmBiaImpactCriteria), nameof(BcmBiaImpactDto.BcmBiaImpactPeriod), nameof(BcmBiaImpactDto.BcmBiaPeriodImpact), nameof(BcmBiaImpactDto.BcmBiaAssessment) };



        public BCMBIAController(IBCMBIAServiceManager bCMBIAServiceManager)
		{
			_SrviesManager = bCMBIAServiceManager;
		}

		
		[HttpGet("GenertReport")]
		public async Task<IActionResult> GenertReport(long id)
		{
			try
			{



				var bia = await _SrviesManager.BcmBiaAssessmentService.GetOne(z => z.Id == id && z.IsDeleted == false, _includesAssessmen);
				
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
				var assessmentvw = new BCMBIABiaAssessmentVW()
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

                List<DisruptionImpact> list = new List<DisruptionImpact>();
                List<DisruptionImpact> list2 = new List<DisruptionImpact>();
                var BcmBiaAssessmentId = id;
                var ImpactCriteria = await _SrviesManager.BcmBiaImpactCriteriaService.GetAll(m => m.IsDeleted == false);
                var ImpactCriterias = ImpactCriteria.Data.ToList();
                var Impactperiod = await _SrviesManager.BcmBiaImpactPeriodService.GetAll(m => m.IsDeleted == false);
                var Impactperiods = Impactperiod.Data.ToList();

                foreach (var item in ImpactCriterias)
                {
                    List<BcmBiaImpactDto> BiaImpacts = new List<BcmBiaImpactDto>();
                    DisruptionImpact Criteria = new DisruptionImpact();

                    Criteria.Id = id;
                    Criteria.Name = item.Name;
                    foreach (var period in Impactperiods)
                    {
                        var impact = await _SrviesManager.BcmBiaImpactService.GetOne(c => c.IsDeleted == false && c.BcmBiaAssessmentId == id && c.BcmBiaImpactCriteriaId == item.Id && c.BcmBiaImpactPeriodId == period.Id, _includes);
                        if (impact.Succeeded)
                        {

                            BiaImpacts.Add(impact.Data);
                        }
                        else
                        {
                            var BiaImpact = new BcmBiaImpactDto()
                            {

                                BcmBiaAssessmentId = id,
                                BcmBiaImpactPeriodId = period.Id,
                                BcmBiaImpactCriteriaId = item.Id

                            };
                            BiaImpacts.Add(BiaImpact);

                        }
                    }
                    Criteria.BcmBiaImpact = BiaImpacts;
                    list.Add(Criteria);
                }




                AssessmentReport biareport = new AssessmentReport(list, Impactperiods);
                biareport.DataSource = new List<object>() { assessmentvw };
               


                // تحويل التقرير إلى PDF
                var reportStream = new MemoryStream();
				biareport.ExportToPdf(reportStream);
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
