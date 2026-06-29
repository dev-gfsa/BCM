using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Crises
{

    public class BcmCmpCommandCenterController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;
        private readonly int _permissionId = 14;

        public BcmCmpCommandCenterController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpCommandCenterAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid)
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
            try
            {

                var result = await crisesServiceManager.BcmCmpCommandCenterService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add CommandCenter, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpCommandCenterFilterDto Filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var item = await crisesServiceManager.BcmCmpCommandCenterService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (Filter == null)
                {
                    result = result.Where(u => u.IsDeleted == false).ToList();
                }
                else
                {
                    result = result.Where(u =>
                          (u.Name.Contains(Filter.Name) || string.IsNullOrEmpty(Filter.Name))
                          && (u.Responsibility.Contains(Filter.Responsibility) || string.IsNullOrEmpty(Filter.Responsibility))


                          && (Filter.CenterChairId == 0 || u.CenterChairId == Filter.CenterChairId)
                          && (Filter.PrimaryLocationId == 0 || u.PrimaryLocationId == Filter.PrimaryLocationId)
                          && (Filter.AlternateLocationId == 0 || u.AlternateLocationId == Filter.AlternateLocationId)).ToList();
                }


                return Ok(await Result<List<BcmCmpCommandCenterVw>>.SuccessAsync(result));



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search CommandCenter, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpCommandCenterFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpCommandCenterVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                          && (u.Responsibility.Contains(request.Filter.Responsibility) || string.IsNullOrEmpty(request.Filter.Responsibility))


                          && (request.Filter.CenterChairId == 0 || u.CenterChairId == request.Filter.CenterChairId)
                          && (request.Filter.PrimaryLocationId == 0 || u.PrimaryLocationId == request.Filter.PrimaryLocationId)
                          && (request.Filter.AlternateLocationId == 0 || u.AlternateLocationId == request.Filter.AlternateLocationId)
                           && (request.Filter.PlanId == 0 || u.PlanId == request.Filter.PlanId);


                }

                var itemsAll = await crisesServiceManager.BcmCmpCommandCenterService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpCommandCenterVw>> items = new Result<IEnumerable<BcmCmpCommandCenterVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Filter CommantCenter, MESSAGE: {ex.Message}"));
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
                var item = await crisesServiceManager.BcmCmpCommandCenterService.Remove(id);

                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete CommenCenter, MESSAGE: {ex.Message}"));
            }

        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpCommandCenterEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

            try
            {
                var item = await crisesServiceManager.BcmCmpCommandCenterService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.SuccessAsync($"Success Update item : {item}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit CommandCenter, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpCommandCenterService.GetAllVW(u => u.IsDeleted == false);

                return Ok(List);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll CommandCenter, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpCommandCenterService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById CommenCenter, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpCommandCenterService.GetForUpdate<BcmCmpCommandCenterEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit CommenCenter, MESSAGE: {ex.Message}"));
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
