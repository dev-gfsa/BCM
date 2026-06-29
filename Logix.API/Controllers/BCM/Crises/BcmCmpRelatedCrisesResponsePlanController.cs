using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Crises
{
   
    public class BcmCmpRelatedCrisesResponsePlanController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpRelatedCrisesResponsePlanController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpRelatedCrisesResponsePlanAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (entity == null) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var result = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpRelatedCrisesResponsePlanFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var items = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.GetAllVW(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().ToList();
                if (filter.CriseEventId>0)
                {
                    result = result.Where(c => c.CriseEventId==filter.CriseEventId).ToList();
                }
                if (filter.CrisesResponsePlanId>0)
                {
                    result = result.Where(c => c.CrisesResponsePlanId==filter.CrisesResponsePlanId).ToList();
                }
                return Ok(await Result<List<BcmCmpRelatedCrisesResponsePlanVw>>.SuccessAsync(result));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in search BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpRelatedCrisesResponsePlanFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {



                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpRelatedCrisesResponsePlanVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    && ((request.Filter.CriseEventId ==0 || request.Filter.CriseEventId==null) || u.CriseEventId==request.Filter.CriseEventId)
                     && ((request.Filter.CrisesResponsePlanId == 0 || request.Filter.CrisesResponsePlanId == null) || u.CrisesResponsePlanId == request.Filter.CrisesResponsePlanId);

                }

                var itemsAll = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpRelatedCrisesResponsePlanVw>> items = new Result<IEnumerable<BcmCmpRelatedCrisesResponsePlanVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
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
                var item = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
            }


        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpRelatedCrisesResponsePlanEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Failed update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.GetAllVW(u => u.IsDeleted == false);
                var resut = List.Data.AsQueryable().ToList();
                return Ok(List);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpRelatedCrisesResponsePlanService.GetForUpdate<BcmCmpRelatedCrisesResponsePlanEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmCmpRelatedCrisesResponsePlan, MESSAGE: {ex.Message}"));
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
