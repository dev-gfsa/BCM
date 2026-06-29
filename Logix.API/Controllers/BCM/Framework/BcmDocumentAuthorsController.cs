using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Framework
{
    public class BcmDocumentAuthorsController : BaseBCMFrameworkApiController //DocumentAuthor 
    {
        private readonly IBCMFrameworkServiceManager frameworkServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly string[] _includes = { nameof(BcmDocumentAuthorDto.BcmDocument), nameof(BcmDocumentAuthorDto.BcmEmployee) };
        private readonly int _permissionId = 42;

        public BcmDocumentAuthorsController(IBCMFrameworkServiceManager frameworkServiceManager,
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

                var items = await frameworkServiceManager.BcmDocumentAuthorService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmDocumentAuthor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmDocumentAuthorFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmDocumentAuthorDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (request.Filter.BcmDocumentId == null || u.BcmDocumentId == request.Filter.BcmDocumentId)
                           && (request.Filter.BcmEmployeeId == null || u.BcmEmployeeId == request.Filter.BcmEmployeeId);
                }
                var itemsAll = await frameworkServiceManager.BcmDocumentAuthorService.GetAll(filterExpression, _includes);

                //if (request.Take == 0)
                //    return Ok(itemsAll);

                IResult<IEnumerable<BcmDocumentAuthorDto>> items = new Result<IEnumerable<BcmDocumentAuthorDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmDocumentAuthor, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmDocumentAuthorFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmDocumentAuthorDto, bool>> filterExpression = u => u.IsDeleted == false
                           && (filter.BcmDocumentId == null || u.BcmDocumentId == filter.BcmDocumentId)
                           && (filter.BcmEmployeeId == null || u.BcmEmployeeId == filter.BcmEmployeeId);

                var items = await frameworkServiceManager.BcmDocumentAuthorService.GetAll(filterExpression, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmDocumentAuthor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmDocumentAuthorAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await frameworkServiceManager.BcmDocumentAuthorService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmDocumentAuthor, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmDocumentAuthorEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await frameworkServiceManager.BcmDocumentAuthorService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmDocumentAuthor, MESSAGE: {ex.Message}"));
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

                var item = await frameworkServiceManager.BcmDocumentAuthorService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmDocumentAuthor, MESSAGE: {ex.Message}"));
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

                var item = await frameworkServiceManager.BcmDocumentAuthorService.GetForUpdate<BcmDocumentAuthorEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmDocumentAuthor, MESSAGE: {ex.Message}"));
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

                var delete = await frameworkServiceManager.BcmDocumentAuthorService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmDocumentAuthor, MESSAGE: {ex.Message}"));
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
