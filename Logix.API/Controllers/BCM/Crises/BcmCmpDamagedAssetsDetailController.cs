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

    public class BcmCmpDamagedAssetsDetailController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;
        private readonly int _permissionId = 14;

        public BcmCmpDamagedAssetsDetailController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpDamagedAssetsDetailAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid)
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
            try
            {

                var result = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpDamagedAssetsDetailFilterDto Filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var item = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.GetAll(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (Filter == null)
                {
                    result = result.Where(u => u.IsDeleted == false).ToList();
                }
                else
                {
                    result = result.Where(u => u.IsDeleted == false

                          && (string.IsNullOrEmpty(Filter.DisruptionNatureDescription) || u.DisruptionNatureDescription.Contains(Filter.DisruptionNatureDescription))


                          && (Filter.DamageAssetId == 0 || u.DamageAssetId == Filter.DamageAssetId)
                          && (Filter.DisruptionAffectedTypeId == 0 || u.DisruptionAffectedTypeId == Filter.DisruptionAffectedTypeId)

                         ).ToList();
                }


                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpDamagedAssetsDetailFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpDamagedAssetsDetailVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false

                           && (string.IsNullOrEmpty(request.Filter.DisruptionNatureDescription) || u.DisruptionNatureDescription.Contains(request.Filter.DisruptionNatureDescription))


                          && (request.Filter.DamageAssetId == 0 || u.DamageAssetId == request.Filter.DamageAssetId)
                          && (request.Filter.DisruptionAffectedTypeId == 0 || u.DisruptionAffectedTypeId == request.Filter.DisruptionAffectedTypeId);


                }

                var itemsAll = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpDamagedAssetsDetailVw>> items = new Result<IEnumerable<BcmCmpDamagedAssetsDetailVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in GetAllPaginationFilter BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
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
                var item = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
            }


        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpDamagedAssetsDetailEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Failed update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.GetAll(u => u.IsDeleted == false);

                return Ok(List);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpDamagedAssetsDetailService.GetForUpdate<BcmCmpDamagedAssetsDetailEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmCmpDamagedAssetsDetail, MESSAGE: {ex.Message}"));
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
