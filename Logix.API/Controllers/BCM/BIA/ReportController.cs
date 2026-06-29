using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.BIA
{

    public class ReportController : BaseBCMBIAApiController
    {
        private readonly IBCMBIAServiceManager bIAServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        public ReportController(IBCMBIAServiceManager bCMBIAServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.bIAServiceManager = bCMBIAServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpGet("GenerateReport")]
        public async Task<ActionResult> GenerateReport(long Id)
        {
            if (Id < 0)
            {
                return Ok(await Result.FailAsync("Fail GenerateReport"));
            }
            try
            {
                string[] _includes = { nameof(BcmBiaReviewerDto.BcmEmployee) };
                string[] _includesApproval = { nameof(BcmBiaApprovalDto.BcmEmployee)};
                string[] _includesAuthor = { nameof(BcmBiaAuthorDto.BcmEmployee)};
                string[] _includesInterRelatedActivity = { nameof(BcmBiaInterRelatedActivityDto.BcmProActivity) };
                var Bia = await bIAServiceManager.BcmBiaAssessmentService.GetOne(w => w.Id == Id);

                if(Bia.Succeeded== false)
                {
                    return Ok(await Result.FailAsync(" Not Fount Id",200));

                }
                var bia = Bia.Data;

               

                var list = await bIAServiceManager.BcmBiaAuthorService.GetAll(x => x.BcmBiaAssessmentId == Id, _includesAuthor);
                var Author = list.Data;

                var review = await bIAServiceManager.BcmBiaReviewerService.GetAll(c => c.IsDeleted == false && c.BcmBiaAssessmentId == Id, _includes);
                var reviews = review.Data;

                var approval = await bIAServiceManager.BcmBiaApprovalService.GetAll(x => x.BcmBiaAssessmentId == Id && x.IsDeleted== false, _includesApproval);
                var approvals = approval.Data;

                var dependencie = await bIAServiceManager.BcmBiaDependencyService.GetAll(x => x.BcmBiaAssessmentId == Id);
                var dependencies = dependencie.Data;
                var dependencyIds = dependencies.Select(x => x.Id).ToList();

                var allOwners = await bIAServiceManager.BcmBiaDependencyOwnerService.GetAll();
                var owner = allOwners.Data.Where(x => dependencyIds.Contains(x.BcmBiaDependencyId)).ToList();

                var MMRS = await bIAServiceManager.BcmBiaMMRService.GetAll(x => x.BcmBiaAssessmentId == Id);
                var MMRSs = MMRS.Data;

                var BiaBFCategory = await bIAServiceManager.BcmBiaBFCategoryService.GetAll(x => x.BcmBiaAssessmentId == Id && x.IsDeleted==false);
                var arry = BiaBFCategory.Data;
                var BiaBFCategoryId = arry.Select(x => x.Id).ToList();

                var FOption = await bIAServiceManager.BcmBiaBFOptionService.GetAll(x => BiaBFCategoryId.Contains(x.BcmBiaBFCategoryId));
                string[] _includesResourcesRequired = { nameof(BcmBiaResourcesRequiredDto.BcmApplication), nameof(BcmBiaResourcesRequiredDto.BcmLocation), nameof(BcmBiaResourcesRequiredDto.BcmVendor)};

                var Resource = await bIAServiceManager.BcmBiaResourcesRequiredService.GetAll(x => x.BcmBiaAssessmentId == Id,_includesResourcesRequired);
                var Resources = Resource.Data;

                string[] _includes2 = { nameof(BcmBiaInterRelatedActivityDto.BcmProActivity) };
                var Activitie = await bIAServiceManager.BcmBiaInterRelatedActivityService.GetAll(x => x.BcmBiaAssessmentId == Id && x.IsDeleted == false, _includes2);
                var acvtivies = Activitie.Data;

                // إنشاء كائن يحتوي على كل القيم المطلوبة
                var result = new
                {
                    Bia = bia,
                    Authors = Author,
                    Reviews = reviews,
                    Approvals = approvals,
                    Dependencies = dependencies,
                    Owners = owner,
                    MMRS = MMRSs,
                    BiaBFCategory = arry,
                    FOptions = FOption.Data,
                    Resources = Resources,
                    Activities = acvtivies
                };

                
                return Ok(await Result<object>.SuccessAsync(result));
            }
            catch (Exception ex)
            {

				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


    }
          
}

