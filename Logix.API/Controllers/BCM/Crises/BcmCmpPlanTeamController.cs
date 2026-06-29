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

    public class BcmCmpPlanTeamController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpPlanTeamController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpPlanTeamAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (entity == null) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var result = await crisesServiceManager.BcmCmpPlanTeamService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add PlanTeams, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpPlanTeamFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var items = await crisesServiceManager.BcmCmpPlanTeamService.GetAllVW(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().Where(c => (filter.BcmCmpPlanId == 0 || c.BcmCmpPlanId == filter.BcmCmpPlanId)
                && (filter.BcmCmpPlanId == 0 || c.BcmCmpPlanId == filter.BcmCmpPlanId)).ToList();

                return Ok(Result<List<BcmCmpPlanTeamVw>>.SuccessAsync(result));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search PlanTeamS, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpPlanTeamFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpPlanTeamVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    && (request.Filter.BcmCmpPlanId == 0 || u.BcmCmpPlanId == request.Filter.BcmCmpPlanId)
                     && (request.Filter.BcmTemId == 0 || u.BcmTemId == request.Filter.BcmTemId);

                }

                var itemsAll = await crisesServiceManager.BcmCmpPlanTeamService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpPlanTeamVw>> items = new Result<IEnumerable<BcmCmpPlanTeamVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search PlanTeams, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                var item = await crisesServiceManager.BcmCmpPlanTeamService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete PlandTemes, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpPlanTeamEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await crisesServiceManager.BcmCmpPlanTeamService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit PlanTeamS, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpPlanTeamService.GetAllVW(u => u.IsDeleted == false);
                var resut = List.Data.AsQueryable().ToList();
                return Ok(resut);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll PlanTeamS, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpPlanTeamService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById PlanTeams, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpPlanTeamService.GetForUpdate<BcmCmpPlanTeamEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit PlanTeams, MESSAGE: {ex.Message}"));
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
