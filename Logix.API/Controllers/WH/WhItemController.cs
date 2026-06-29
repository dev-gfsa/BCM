using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.WH
{
    public class WhItemController : BaseWhApiController
    {
        private readonly IWhServiceManager WhServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 122;


        public WhItemController(
           IWhServiceManager WhServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization)
        {
            this.WhServiceManager = WhServiceManager;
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

                var items = await WhServiceManager.WhItemService.GetAll(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<WhItemFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<WhItemDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.ItemCode.Contains(request.Filter.ItemCode) || string.IsNullOrEmpty(request.Filter.ItemCode))
                           && (u.ItemName.Contains(request.Filter.ItemName) || string.IsNullOrEmpty(request.Filter.ItemName))
                           && (u.ItemName2.Contains(request.Filter.ItemName2) || string.IsNullOrEmpty(request.Filter.ItemName2))
                           && (u.CustomerCode.Contains(request.Filter.CustomerCode) || string.IsNullOrEmpty(request.Filter.CustomerCode))
                           && (u.BarCode.Contains(request.Filter.BarCode) || string.IsNullOrEmpty(request.Filter.BarCode))
                           && (u.ImgItem.Contains(request.Filter.ImgItem) || string.IsNullOrEmpty(request.Filter.ImgItem))
                           && (u.AllowOver.Contains(request.Filter.AllowOver) || string.IsNullOrEmpty(request.Filter.AllowOver))
                           && (u.AllowDown.Contains(request.Filter.AllowDown) || string.IsNullOrEmpty(request.Filter.AllowDown))
                           && (u.ManufacturingYear.Contains(request.Filter.ManufacturingYear) || string.IsNullOrEmpty(request.Filter.ManufacturingYear))
                           && (u.ParentCode.Contains(request.Filter.ParentCode) || string.IsNullOrEmpty(request.Filter.ParentCode))
                           && (u.Sku.Contains(request.Filter.Sku) || string.IsNullOrEmpty(request.Filter.Sku))
                           && (u.ItemModel.Contains(request.Filter.ItemModel) || string.IsNullOrEmpty(request.Filter.ItemModel))
                           && (request.Filter.CatId == null || u.CatId == request.Filter.CatId);
                    //&& (request.Filter.Id == 0 || u.Id == request.Filter.Id);
                }
                var itemsAll = await WhServiceManager.WhItemService.GetAll(filterExpression);

                IResult<IEnumerable<WhItemDto>> items = new Result<IEnumerable<WhItemDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmItdrpPlan, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(WhItemFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var items = await WhServiceManager.WhItemService.GetAll(x =>
                    x.IsDeleted == false
                    // && (filter.BranchsId == 0 || filter.BranchsId == x.BranchsId)
                    && (string.IsNullOrEmpty(filter.ItemCode) || filter.ItemCode == x.ItemCode)
                    && (string.IsNullOrEmpty(filter.ItemModel) || filter.ItemModel == x.ItemModel)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<WhItemDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(WhItemDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await WhServiceManager.WhItemService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(WhItemEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await WhServiceManager.WhItemService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysLookupDataController, MESSAGE: {ex.Message}"));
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

                var item = await WhServiceManager.WhItemService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmBiaAssessment, MESSAGE: {ex.Message}"));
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

                var item = await WhServiceManager.WhItemService.GetOne(x => x.Id == id && x.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById SysLookupDataController, MESSAGE: {ex.Message}"));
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

                var delete = await WhServiceManager.WhItemService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysLookupDataController, MESSAGE: {ex.Message}"));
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

