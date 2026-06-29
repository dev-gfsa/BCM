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

    public class BcmCmpImpactedVendorsByEventController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpImpactedVendorsByEventController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpImpcatedVendorsByEventAddDto entitey)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {

                if (!ModelState.IsValid)
                {

                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                }

                var item = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.Add(entitey);


                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add ImpactedVendorsByEvent, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpImpcatedVendorsByEventEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (!ModelState.IsValid) { Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {



                var item = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.Update(entity);


                return Ok(item);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit ImpcatedVendorsByEvent, MESSAGE: {ex.Message}"));
            }

        }

        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long Id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (Id <= 0) { Ok($"{localization.GetMessagesResource("NoIdInDelete")}"); }

            try
            {
                var item = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.Remove(Id);


                return Ok(item);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delet ImpcatedVendorsByEvent, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpImpcatedVendorsByEventFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                var item = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.GetAllVW(x => x.IsDeleted == false);

                var resultar = item.Data.AsQueryable().Where(u => (filter.CrisesEventId == 0 || u.CrisesEventId == filter.CrisesEventId)
                && (filter.VendorId == 0 || u.VendorId == filter.VendorId)).ToList();



                return Ok(Result<List<BcmCmpImpcatedVendorsByEventVw>>.SuccessAsync(resultar));



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetFilter ImpcatedVendorsByEvent, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpImpcatedVendorsByEventFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpImpcatedVendorsByEventVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.CrisesEventId == 0 || c.CrisesEventId == request.Filter.CrisesEventId)
                && (request.Filter.VendorId == 0 || c.VendorId == request.Filter.VendorId);

                }

                var itemsAll = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpImpcatedVendorsByEventVw>> items = new Result<IEnumerable<BcmCmpImpcatedVendorsByEventVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search ImpcatedVendorsByEvent, MESSAGE: {ex.Message}"));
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
                var item = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.GetAllVW(x => x.IsDeleted == false);

                var resultar = item.Data.AsQueryable().ToList();



                return Ok(resultar);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll ImpcatedVendorsByEvent, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById ImpcatedVendorsByEvent, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpImpcatedVendorsByEventService.GetForUpdate<BcmCmpImpcatedVendorsByEventDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit ImpactedVendorsByEvent, MESSAGE: {ex.Message}"));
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
