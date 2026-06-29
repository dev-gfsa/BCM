using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Pro
{
    public class BcmProActivitiesController : BaseBCMProApiController //Activity 
    {
        private readonly IBCMProServiceManager ProServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly string _includes = nameof(BcmProActivityDto.ActivityClassification);
        private readonly int _permissionId = 3;

        public BcmProActivitiesController(IBCMProServiceManager ProServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.ProServiceManager = ProServiceManager;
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

                var items = await ProServiceManager.BcmProActivityService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmProActivity, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmProActivityFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmProActivityDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                           && (u.Description.Contains(request.Filter.Description) || string.IsNullOrEmpty(request.Filter.Description))
                           && (u.Frequency.Contains(request.Filter.Frequency) || string.IsNullOrEmpty(request.Filter.Frequency))
                           && (u.ShiftOfOperation.Contains(request.Filter.ShiftOfOperation) || string.IsNullOrEmpty(request.Filter.ShiftOfOperation))
                           && (u.DaysOfOperation.Contains(request.Filter.DaysOfOperation) || string.IsNullOrEmpty(request.Filter.DaysOfOperation))
                           && (u.DailyPeakDetails.Contains(request.Filter.DailyPeakDetails) || string.IsNullOrEmpty(request.Filter.DailyPeakDetails))
                           && (u.WeeklyPeakDetails.Contains(request.Filter.WeeklyPeakDetails) || string.IsNullOrEmpty(request.Filter.WeeklyPeakDetails))
                           && (u.MonthlyPeakDetails.Contains(request.Filter.MonthlyPeakDetails) || string.IsNullOrEmpty(request.Filter.MonthlyPeakDetails))
                           && (u.AnnualPeakDetails.Contains(request.Filter.AnnualPeakDetails) || string.IsNullOrEmpty(request.Filter.AnnualPeakDetails))
                           && (request.Filter.ActivityClassificationId == null || u.ActivityClassificationId == request.Filter.ActivityClassificationId);
                }
                var itemsAll = await ProServiceManager.BcmProActivityService.GetAll(filterExpression, _includes);
                IResult<IEnumerable<BcmProActivityDto>> items = new Result<IEnumerable<BcmProActivityDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmProActivity, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmProActivityFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await ProServiceManager.BcmProActivityService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => c.Name.Contains(filter.Name));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<BcmProActivityDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmProActivity, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmProActivityAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await ProServiceManager.BcmProActivityService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmProActivity, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmProActivityEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await ProServiceManager.BcmProActivityService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmProActivity, MESSAGE: {ex.Message}"));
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

                var item = await ProServiceManager.BcmProActivityService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmProActivity, MESSAGE: {ex.Message}"));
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

                var item = await ProServiceManager.BcmProActivityService.GetForUpdate<BcmProActivityEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmProActivity, MESSAGE: {ex.Message}"));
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

                var delete = await ProServiceManager.BcmProActivityService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmProActivity, MESSAGE: {ex.Message}"));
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
