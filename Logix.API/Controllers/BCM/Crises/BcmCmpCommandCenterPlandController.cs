using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Crises
{

    public class BcmCmpCommandCenterPlandController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpCommandCenterPlandController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpCommandCenterPlandAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid)
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
            try
            {

                var result = await crisesServiceManager.BcmCmpCommandCenterPlandService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add CommandCenterPland, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpCommandCenterPlandFilterDto Filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var item = await crisesServiceManager.BcmCmpCommandCenterPlandService.GetAll(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (Filter == null)
                {
                    result = result.Where(u => u.IsDeleted == false).ToList();
                }
                else
                {
                    result = result.Where(u =>
                           (Filter.BcmCommandCenterId == 0 || u.BcmCommandCenterId == Filter.BcmCommandCenterId)
                          && (Filter.PlanId == 0 || u.PlanId == Filter.PlanId)).ToList();
                }


                return Ok(await Result<List<BcmCmpCommandCenterPlandDto>>.SuccessAsync(result));



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search CommandCenterPland, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpCommandCenterPlandFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpCommandCenterPlandDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                            && (request.Filter.BcmCommandCenterId == 0 || u.BcmCommandCenterId == request.Filter.BcmCommandCenterId)
                          && (request.Filter.PlanId == 0 || u.PlanId == request.Filter.PlanId);


                }

                var itemsAll = await crisesServiceManager.BcmCmpCommandCenterPlandService.GetAll(filterExpression);
                IResult<IEnumerable<BcmCmpCommandCenterPlandDto>> items = new Result<IEnumerable<BcmCmpCommandCenterPlandDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search CommantCenterPland, MESSAGE: {ex.Message}"));
            }
        }



        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {


                if (id == null || id == 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                }
                var item = await crisesServiceManager.BcmCmpCommandCenterPlandService.Remove(id);

                return Ok("تم حدف المتغير بنجاح");

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete CommenCenterPland, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpCommandCenterPlandEditDto entity)
        {
            var chk = await permission.HasPermission(800, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

            try
            {
                var item = await crisesServiceManager.BcmCmpCommandCenterPlandService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return BadRequest("failde update");

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit CommandCenterPland, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var List = await crisesServiceManager.BcmCmpCommandCenterPlandService.GetAllVW(u => u.IsDeleted == false);
                var resut = List.Data.AsQueryable().ToList();
                return Ok(resut);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll CommandCenterPland, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpCommandCenterPlandService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById CommenCenterPland, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpCommandCenterPlandService.GetForUpdate<BcmCmpCommandCenterPlandEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit CommenCenterPland, MESSAGE: {ex.Message}"));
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
