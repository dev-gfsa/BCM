using System.Linq.Expressions;
using Logix.API.Controllers.BCM.Excersise;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Exercises
{

    public class BcmEtCheckListItemController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;



        public BcmEtCheckListItemController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;

        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtCheckListItemAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtCheckListItemService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtCheckListItem {ex.Message}"));
            }

        }



        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtCheckListItemFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtCheckListItemService.GetAll(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.Item))
                {
                    result = result.Where(c => c.Item.Contains(filter.Item)).ToList();
                }
                if (filter.ItemMet != null)
                {
                    result = result.Where(c => c.ItemMet == filter.ItemMet).ToList();
                }
                if (filter.ChlistExerciseMethodId > 0)
                {
                    result = result.Where(c => c.ChlistExerciseMethodId == filter.ChlistExerciseMethodId).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Comment))
                {
                    result = result.Where(c => c.Comment.Contains(filter.Comment)).ToList();
                }




                return Ok(await Result<List<BcmEtCheckListItemDto>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtCheckListItem {ex.Message}"));
            }
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtCheckListItemFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtCheckListItemDto, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.Item) || c.Item.Contains(request.Filter.Item))

                      && (request.Filter.ChlistExerciseMethodId == 0 || c.ChlistExerciseMethodId == request.Filter.ChlistExerciseMethodId)
                       && (request.Filter.ItemMet == 0 || c.ItemMet == request.Filter.ItemMet)
                        && (string.IsNullOrEmpty(request.Filter.Comment) || c.Comment.Contains(request.Filter.Comment));

                }

                var item = await _excersiseServiceManager.BcmEtCheckListItemService.GetAll(filterExpression);

                IResult<IEnumerable<BcmEtCheckListItemDto>> result = new Result<IEnumerable<BcmEtCheckListItemDto>>
                {
                    Data = item.Data.Skip(request.Skip).Take(request.Take).ToList(),
                    RowCount = item.Data.Count(),
                    Status = item.Status,
                    Succeeded = item.Succeeded,


                };
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtCheckListItem {ex.Message}================== "));

            }
        }


        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long Id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (Id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var item = await _excersiseServiceManager.BcmEtCheckListItemService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Deleted BcmEtCheckListItem , {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtCheckListItemEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtCheckListItemService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Failed update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmEtCheckListItem, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtCheckListItemService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtCheckListItem, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCheckListItemService.GetForUpdate<BcmEtCheckListItemEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtCheckListItem, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var item = await _excersiseServiceManager.BcmEtCheckListItemService.GetAll(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtCheckListItem {ex.Message}"));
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
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }

    }
}
