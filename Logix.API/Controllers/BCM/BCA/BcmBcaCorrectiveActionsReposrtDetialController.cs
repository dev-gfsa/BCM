using System.Globalization;
using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCA;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.BCA
{
    public class BcmBcaCorrectiveActionsReposrtDetialController : BaseBCAApiController
    {
        private readonly IBcaServiceManager bcaServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 24;


        public BcmBcaCorrectiveActionsReposrtDetialController(
           IBcaServiceManager bcaServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization)
        {
            this.bcaServiceManager = bcaServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                // return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmBcaCorrectiveActionsReposrtDetialFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmBcaCorrectiveActionsReposrtDetialDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.ImmediateCorrectionApplied.Contains(request.Filter.ImmediateCorrectionApplied) || string.IsNullOrEmpty(request.Filter.ImmediateCorrectionApplied))
                           && (u.RootCause.Contains(request.Filter.RootCause) || string.IsNullOrEmpty(request.Filter.RootCause))
                           && (u.CorrectiveAction.Contains(request.Filter.CorrectiveAction) || string.IsNullOrEmpty(request.Filter.CorrectiveAction))
                           && (u.Remarks.Contains(request.Filter.Remarks) || string.IsNullOrEmpty(request.Filter.Remarks))
                           && (request.Filter.Caprid == null || u.Caprid == request.Filter.Caprid)
                           && (request.Filter.ActionIsEffective == null || u.ActionIsEffective == request.Filter.ActionIsEffective);
                }

                var itemsAll = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.GetAll(filterExpression);
                foreach (var item in itemsAll.Data)
                {
                    if (item.ReviewActionTakenDate != null)
                        item.StringReviewActionTakenDate = item.ReviewActionTakenDate.Value.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
                    if (item.CorrectiveActionDate != null)
                        item.StringCorrectiveActionDate = item.CorrectiveActionDate.Value.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
                }
                IResult<IEnumerable<BcmBcaCorrectiveActionsReposrtDetialDto>> items = new Result<IEnumerable<BcmBcaCorrectiveActionsReposrtDetialDto>>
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
                //return Ok(await Result.FailAsync($"====== Exp in Search BcmBcaImprovementActionPlan, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmBcaCorrectiveActionsReposrtDetialFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.GetAll(x =>
                    x.IsDeleted == false
                    && (filter.Caprid == 0 || filter.Caprid == x.Caprid)
                    && (filter.ActionIsEffective == 0 || filter.ActionIsEffective == x.ActionIsEffective)
                    && (string.IsNullOrEmpty(filter.ImmediateCorrectionApplied) || filter.ImmediateCorrectionApplied == x.ImmediateCorrectionApplied)
                    && (string.IsNullOrEmpty(filter.RootCause) || filter.RootCause == x.RootCause)
                    && (string.IsNullOrEmpty(filter.CorrectiveAction) || filter.CorrectiveAction == x.CorrectiveAction)
                    && (string.IsNullOrEmpty(filter.Remarks) || filter.Remarks == x.Remarks)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmBcaCorrectiveActionsReposrtDetialDto>>.SuccessAsync(res.ToList()));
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


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmBcaCorrectiveActionsReposrtDetialDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                //return Ok(await Result.FailAsync($"====== Exp in Add BcmBcaCorrectiveActionForm, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmBcaCorrectiveActionsReposrtDetialEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
                // return Ok(await Result.FailAsync($"====== Exp in Edit SysLookupDataController, MESSAGE: {ex.Message}"));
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

                var item = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.GetOne(c => c.Id == id && c.IsDeleted == false);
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

                var item = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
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

                var delete = await bcaServiceManager.BcmBcaCorrectiveActionsReposrtDetialService.Remove(id);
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
                // return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }


    }
}
