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

    public class BcmCmpCrisisManagementPlanController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpCrisisManagementPlanController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpCrisisManagementPlanAddDto entity)
        {


            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk && true)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {

                if (!ModelState.IsValid)
                {

                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                }

                var item = await crisesServiceManager.BcmCmpCrisisManagementPlanService.Add(entity);
                if (item == null)

                    return Ok(await Result.FailAsync($"Faild Add : {item}"));

                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add CrisisManagementPlan, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpCrisisManagementPlanEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk && true)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (!ModelState.IsValid) { Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {



                var item = await crisesServiceManager.BcmCmpCrisisManagementPlanService.Update(entity);

                if (item.Succeeded)
                {
                    return Ok(item);
                }

                return Ok(await Result.FailAsync($"Faild Edit : {item}"));


            }
            catch (Exception ex)
            {
                return Ok($"Exception in Edit Error=============== {ex.Message}:======{GetType}");
            }

        }

        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long Id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk && true)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (Id <= 0) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}")); }

            try
            {
                var item = await crisesServiceManager.BcmCmpCrisisManagementPlanService.Remove(Id);
                if (!item.Succeeded)
                {

                    return Ok(item);

                }
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Failed Exception in Delete : {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpCrisisManagementPlanFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk && true)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                var item = await crisesServiceManager.BcmCmpCrisisManagementPlanService.GetAll(x => x.IsDeleted == false);

                var result = item.Data.AsQueryable().Where(u => (string.IsNullOrEmpty(filter.Name) || u.Name.Contains(filter.Name))
                && (string.IsNullOrEmpty(filter.Description) || u.Description == filter.Description)
                && (filter.CrisesEventId == 0 || u.CrisesEventId == filter.CrisesEventId)
                ).ToList();


                return Ok(Result<List<BcmCmpCrisisManagementPlanDto>>.SuccessAsync(result));



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception in Search ===========: {ex}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpCrisisManagementPlanFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpCrisisManagementPlanVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.Name) || u.Name.Contains(request.Filter.Name))
                     && (string.IsNullOrEmpty(request.Filter.Description) || u.Description.Contains(request.Filter.Description))
                     && (u.CrisesEventId == request.Filter.CrisesEventId || request.Filter.CrisesEventId == 0);

                }

                var itemsAll = await crisesServiceManager.BcmCmpCrisisManagementPlanService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpCrisisManagementPlanVw>> items = new Result<IEnumerable<BcmCmpCrisisManagementPlanVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Filter CrisisManagementPlan, MESSAGE: {ex.Message}"));
            }
        }



        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }


                var item = await crisesServiceManager.BcmCmpCrisisManagementPlanService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById CrisisManagementPlan, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await crisesServiceManager.BcmCmpCrisisManagementPlanService.GetForUpdate<BcmCmpCrisisManagementPlanEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit CrisisManagementPlan, MESSAGE: {ex.Message}"));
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
