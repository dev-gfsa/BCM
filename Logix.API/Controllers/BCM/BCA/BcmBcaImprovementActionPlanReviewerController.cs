using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCA;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCA;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.BCA
{
    public class BcmBcaImprovementActionPlanReviewerController : BaseBCAApiController
    {
        private readonly IBcaServiceManager bcaServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;
        private readonly int _permissionId = 24;


        public BcmBcaImprovementActionPlanReviewerController(
           IBcaServiceManager bcaServiceManager,
           IPermissionHelper permission,
           IDDListHelper listHelper,
           ILocalizationService localization,
           ISessionHelper session,
           IApiDDLHelper ddlHelper)
        {
            this.bcaServiceManager = bcaServiceManager;
            this.permission = permission;
            this.localization = localization;
            this.session = session;
            this.ddlHelper = ddlHelper;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                // return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmBcaImprovementActionPlanReviewerFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.GetAll(x =>
                    x.IsDeleted == false
                    && (filter.Id == 0 || filter.Id == x.Id)
                    && (string.IsNullOrEmpty(filter.RevieweSign) || filter.RevieweSign == x.RevieweSign)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmBcaImprovementActionPlanReviewerDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                //return Ok(await Result.FailAsync($"====== Exp in Search SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmBcaImprovementActionPlanReviewerFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var itemsAll = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.GetAllVW(X => X.ImprovementActionPlanId == request.Filter.ImprovementActionPlanId);
                IResult<IEnumerable<BcmBcaImprovementActionPlanReviewersVw>> items = new Result<IEnumerable<BcmBcaImprovementActionPlanReviewersVw>>
                {
                    Data = itemsAll.Data.Skip(request.Skip).Take(request.Take),
                    RowCount = itemsAll.Data.Count(),
                    Status = itemsAll.Status,
                    Succeeded = itemsAll.Succeeded,
                };
                return Ok(items);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                // return Ok(await Result.FailAsync($"====== Exp in Search BcmBcaImprovementActionPlanReviewers, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmBcaImprovementActionPlanReviewerDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                // return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmBcaImprovementActionPlanReviewerEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                //return Ok(await Result.FailAsync($"====== Exp in Edit SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                //return Ok(await Result.FailAsync($"====== Exp in GetById BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                //return Ok(await Result.FailAsync($"====== Exp in GetById SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await bcaServiceManager.BcmBcaImprovementActionPlanReviewerService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                //return Ok(await Result.FailAsync($"====== Exp in Delete SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetScreenId")]
        public async Task<IActionResult> GetScreenId()
        {
            try
            {
                return Ok(await Result<int>.SuccessAsync(_permissionId));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                //return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }
    }
}
