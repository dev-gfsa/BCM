using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Logix.API.Controllers.BCM.Framework
{

    public class BcmObjectiveMeasuresController : BaseBCMFrameworkApiController //ObjectiveMeasure 
    {
        private readonly IBCMFrameworkServiceManager frameworkServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly string _includes = nameof(BcmObjectiveMeasureDto.BcmPolicyObjective);
        private readonly int _permissionId = 8;

        public BcmObjectiveMeasuresController(IBCMFrameworkServiceManager frameworkServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.frameworkServiceManager = frameworkServiceManager;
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

                var items = await frameworkServiceManager.BcmObjectiveMeasureService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmObjectiveMeasureFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmObjectiveMeasureDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.MetricOfObjective.Contains(request.Filter.MetricOfObjective) || string.IsNullOrEmpty(request.Filter.MetricOfObjective))
                           && (u.TargetScore.Contains(request.Filter.TargetScore) || string.IsNullOrEmpty(request.Filter.TargetScore))
                           && (u.ActualScore.Contains(request.Filter.ActualScore) || string.IsNullOrEmpty(request.Filter.ActualScore))
                           && (u.PlannedInitiatives.Contains(request.Filter.PlannedInitiatives) || string.IsNullOrEmpty(request.Filter.PlannedInitiatives))
                           && (u.ReviewPlannedDate.Contains(request.Filter.ReviewPlannedDate) || string.IsNullOrEmpty(request.Filter.ReviewPlannedDate))
                           && (u.TargetCompletionDate.Contains(request.Filter.TargetCompletionDate) || string.IsNullOrEmpty(request.Filter.TargetCompletionDate))
                           && (u.ActualCompletionDate.Contains(request.Filter.ActualCompletionDate) || string.IsNullOrEmpty(request.Filter.ActualCompletionDate))
                           && (request.Filter.BcmPolicyObjectiveId == null || u.BcmPolicyObjectiveId == request.Filter.BcmPolicyObjectiveId);
                }
                var itemsAll = await frameworkServiceManager.BcmObjectiveMeasureService.GetAll(filterExpression, _includes);
                IResult<IEnumerable<BcmObjectiveMeasureDto>> items = new Result<IEnumerable<BcmObjectiveMeasureDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmObjectiveMeasureFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await frameworkServiceManager.BcmObjectiveMeasureService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.MetricOfObjective))
                    {
                        res = res.Where(c => c.MetricOfObjective.Contains(filter.MetricOfObjective));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<BcmObjectiveMeasureDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmObjectiveMeasureAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                //#region Requireds
                //if (obj.MetricOfObjective.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("MetricOfObjective is Required", 422));

                //if (obj.TargetScore.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("TargetScore is Required", 422));

                //if (obj.ActualScore.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("ActualScore is Required", 422));

                //if (obj.TargetCompletionDate.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("TargetCompletionDate is Required", 422));
                //#endregion

                var add = await frameworkServiceManager.BcmObjectiveMeasureService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmObjectiveMeasureEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.MetricOfObjective.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("MetricOfObjective is Required", 422));

                if (obj.TargetScore.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("TargetScore is Required", 422));

                if (obj.ActualScore.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("ActualScore is Required", 422));

                if (obj.TargetCompletionDate.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("TargetCompletionDate is Required", 422));
                #endregion

                var update = await frameworkServiceManager.BcmObjectiveMeasureService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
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

                var item = await frameworkServiceManager.BcmObjectiveMeasureService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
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

                var item = await frameworkServiceManager.BcmObjectiveMeasureService.GetForUpdate<BcmObjectiveMeasureEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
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

                var delete = await frameworkServiceManager.BcmObjectiveMeasureService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmObjectiveMeasure, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetScreenId")]
        public async Task<IActionResult> GetScreenId()
        {
            try
            {
                var per = await permission.ScreenAllTPermission(_permissionId);
                return Ok(per);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }
    }
}
