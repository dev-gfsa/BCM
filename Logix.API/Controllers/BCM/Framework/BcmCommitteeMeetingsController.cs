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

    public class BcmCommitteeMeetingsController : BaseBCMFrameworkApiController //CommitteeMeeting 
    {
        private readonly IBCMFrameworkServiceManager frameworkServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly string _includes = nameof(BcmCommitteeMeetingDto.BcmCommittee);
        private readonly int _permissionId = 6;

        public BcmCommitteeMeetingsController(IBCMFrameworkServiceManager frameworkServiceManager,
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

                var items = await frameworkServiceManager.BcmCommitteeMeetingService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCommitteeMeetingFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCommitteeMeetingDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                           && (u.DateAndTime.Contains(request.Filter.DateAndTime) || string.IsNullOrEmpty(request.Filter.DateAndTime))
                           && (u.Goal.Contains(request.Filter.Goal) || string.IsNullOrEmpty(request.Filter.Goal))
                           && (request.Filter.BcmCommitteeId == null || u.BcmCommitteeId == request.Filter.BcmCommitteeId);
                }
                var itemsAll = await frameworkServiceManager.BcmCommitteeMeetingService.GetAll(filterExpression, _includes);
                IResult<IEnumerable<BcmCommitteeMeetingDto>> items = new Result<IEnumerable<BcmCommitteeMeetingDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCommitteeMeetingFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await frameworkServiceManager.BcmCommitteeMeetingService.GetAll(c => c.IsDeleted == false);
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

                    return Ok(await Result<List<BcmCommitteeMeetingDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCommitteeMeetingAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.Name.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("Name is Required", 422));

                //if (obj.DateAndTime.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("DateAndTime is Required", 422));

                //if (obj.Goal.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("Goal is Required", 422));
                #endregion

                var add = await frameworkServiceManager.BcmCommitteeMeetingService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCommitteeMeetingEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.Name.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("Name is Required", 422));

                //if (obj.DateAndTime.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("DateAndTime is Required", 422));

                //if (obj.Goal.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("Goal is Required", 422));
                #endregion

                var update = await frameworkServiceManager.BcmCommitteeMeetingService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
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

                var item = await frameworkServiceManager.BcmCommitteeMeetingService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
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

                var item = await frameworkServiceManager.BcmCommitteeMeetingService.GetForUpdate<BcmCommitteeMeetingEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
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

                var delete = await frameworkServiceManager.BcmCommitteeMeetingService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCommitteeMeeting, MESSAGE: {ex.Message}"));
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
