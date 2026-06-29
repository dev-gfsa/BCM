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

    public class BcmCmpOtherRequiredPlansActivatedPlanController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpOtherRequiredPlansActivatedPlanController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpOtherRequiredPlansActivatedPlanFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {

                var items = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.GetAllVW(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().Where(u =>
                   (filter.PlanId == 0 || u.PlanId == filter.PlanId)
                     && (filter.BcmPlanId == 0 || u.BcmPlanId == filter.BcmPlanId)
                  && (filter.PlanType == 0 || u.PlanType == filter.PlanType)).ToList();
                return Ok(await Result<List<BcmCmpOtherRequiredPlansActivatedPlanVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCmpOtherRequiredPlansActivatedPlan , MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpOtherRequiredPlansActivatedPlanFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpOtherRequiredPlansActivatedPlanVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false

                   && (request.Filter.BcmPlanId == 0 || u.BcmPlanId == request.Filter.BcmPlanId)
                   && (request.Filter.PlanId == 0 || u.PlanId == request.Filter.PlanId)
                   && (request.Filter.PlanType == 0 || u.PlanType == request.Filter.PlanType);


                }

                var itemsAll = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpOtherRequiredPlansActivatedPlanVw>> items = new Result<IEnumerable<BcmCmpOtherRequiredPlansActivatedPlanVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCmpOtherRequiredPlansActivatedPlan, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpOtherRequiredPlansActivatedPlanAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (entity == null) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var result = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCmpOtherRequiredPlansActivatedPlan, MESSAGE: {ex.Message}"));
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


                if (id == null || id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                }
                var item = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCmpOtherRequiredPlansActivatedPlan, MESSAGE: {ex.Message}"));
            }


        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpOtherRequiredPlansActivatedPlanEditDto entity)
        {


            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result<BcmCmpOtherRequiredPlansActivatedPlanEditDto>.FailAsync("Failed update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmCmpOtherRequiredPlansActivatedPlan, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.GetAllVW(u => u.IsDeleted == false);

                return Ok(List);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmCmpOtherRequiredPlansActivatedPlan, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCmpOtherRequiredPlansActivatedPlan, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpOtherRequiredPlansActivatedPlanService.GetForUpdate<BcmCmpOtherRequiredPlansActivatedPlanEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmCmpOtherRequiredPlansActivatedPlan, MESSAGE: {ex.Message}"));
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
