using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Crises
{

    public class BcmCmpTargetAudianceTypeController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpTargetAudianceTypeController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpTargetAudianceTypeAddDto entity)
        {

            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var result = await crisesServiceManager.BcmCmpTargetAudianceTypeService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in BcmCmpTargetAudienceTyp, MESSAGE: {ex.Message}"));
            }

        }



        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpTargetAudianceTypeFilterDto filter)
        {

            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var items = await crisesServiceManager.BcmCmpTargetAudianceTypeService.GetAll(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.Name))
                {
                    result = result.Where(c => c.Name.ToLower().Contains(filter.Name.ToLower())).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Description))
                {
                    result = result.Where(c => c.Description.ToLower().Contains(filter.Description.ToLower())).ToList();
                }
                return Ok(await Result<List<BcmCmpTargetAudianceTypeDto>>.SuccessAsync(result));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in search BcmCmpTargetAudianceType, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpTargetAudianceTypeFilterDto> request)
        {

            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpTargetAudianceTypeDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.Name) || u.Name.Contains(request.Filter.Name))
                     && (string.IsNullOrEmpty(request.Filter.Description) || u.Description.Contains(request.Filter.Description))
                    ;

                }

                var itemsAll = await crisesServiceManager.BcmCmpTargetAudianceTypeService.GetAll(filterExpression);
                IResult<IEnumerable<BcmCmpTargetAudianceTypeDto>> items = new Result<IEnumerable<BcmCmpTargetAudianceTypeDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCmpTargetAudienceType, MESSAGE: {ex.Message}"));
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


                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                var item = await crisesServiceManager.BcmCmpTargetAudianceTypeService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCmpTargetAudienceType, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpTargetAudianceTypeEditDto entity)
        {

            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await crisesServiceManager.BcmCmpTargetAudianceTypeService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmCmpTargetAudianceType, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpTargetAudianceTypeService.GetAll(u => u.IsDeleted == false);
                var resut = List.Data.AsQueryable().ToList();
                return Ok(await Result<List<BcmCmpTargetAudianceTypeDto>>.SuccessAsync(resut));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmCmpTargetAudienceType, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpTargetAudianceTypeService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCmpTargetAudienceType, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpTargetAudianceTypeService.GetForUpdate<BcmCmpTargetAudianceTypeEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmCmpTargetAudianceType, MESSAGE: {ex.Message}"));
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
