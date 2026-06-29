using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Main
{

    public class BcmContactsController : BaseBCMMainApiController //Contact 
    {
        private readonly IBCMMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 37;

        public BcmContactsController(IBCMMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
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

                var items = await mainServiceManager.BcmContactService.GetAll(c => c.IsDeleted == false, "BcmPosition");
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmContact, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAll")]
        public async Task<ActionResult> GetAll(BcmContactFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmContactDto, bool>> filterExpression = u => u.IsDeleted == false
                                   && (u.Name.Contains(filter.Name) || string.IsNullOrEmpty(filter.Name))
                                   && (u.Mobile.Contains(filter.Mobile) || string.IsNullOrEmpty(filter.Mobile))
                                   && (u.Landline.Contains(filter.Landline) || string.IsNullOrEmpty(filter.Landline))
                                   && (u.Email.Contains(filter.Email) || string.IsNullOrEmpty(filter.Email))
                                   && (u.Type == filter.Type || !filter.Type.HasValue)
                                   && (u.BcmPositionId == filter.BcmPositionId || !filter.BcmPositionId.HasValue)
                                   && (u.StartTime.Contains(filter.StartTime) || string.IsNullOrEmpty(filter.StartTime))
                                   && (u.EndTime.Contains(filter.EndTime) || string.IsNullOrEmpty(filter.EndTime));

                string include = nameof(BcmContactDto.BcmPosition);
                var items = await mainServiceManager.BcmContactService.GetAll(filterExpression, include);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmContact, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmContactFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmContactDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                           && (u.Mobile.Contains(request.Filter.Mobile) || string.IsNullOrEmpty(request.Filter.Mobile))
                           && (u.Landline.Contains(request.Filter.Landline) || string.IsNullOrEmpty(request.Filter.Landline))
                           && (u.Email.Contains(request.Filter.Email) || string.IsNullOrEmpty(request.Filter.Email))
                           && (u.Type == request.Filter.Type || !request.Filter.Type.HasValue)
                           && (u.BcmPositionId == request.Filter.BcmPositionId || !request.Filter.BcmPositionId.HasValue)
                           && (u.StartTime.Contains(request.Filter.StartTime) || string.IsNullOrEmpty(request.Filter.StartTime))
                           && (u.EndTime.Contains(request.Filter.EndTime) || string.IsNullOrEmpty(request.Filter.EndTime));
                }
                string include = nameof(BcmContactDto.BcmPosition);
                var itemsAll = await mainServiceManager.BcmContactService.GetAll(filterExpression, include);
                IResult<IEnumerable<BcmContactDto>> items = new Result<IEnumerable<BcmContactDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmContact, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmContactFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await mainServiceManager.BcmContactService.GetAll(c => c.IsDeleted == false);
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

                    return Ok(await Result<List<BcmContactDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmContact, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmContactAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await mainServiceManager.BcmContactService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmContact, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmContactEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await mainServiceManager.BcmContactService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmContact, MESSAGE: {ex.Message}"));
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

                var item = await mainServiceManager.BcmContactService.GetOne(c => c.Id == id && c.IsDeleted == false, "BcmPosition");
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmContact, MESSAGE: {ex.Message}"));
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

                var item = await mainServiceManager.BcmContactService.GetForUpdate<BcmContactEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmContact, MESSAGE: {ex.Message}"));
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

                var delete = await mainServiceManager.BcmContactService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmContact, MESSAGE: {ex.Message}"));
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
