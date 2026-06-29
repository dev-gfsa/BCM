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

    public class BcmCmpImpcatedProcessesByEventController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpImpcatedProcessesByEventController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpImpcatedProcessesByEventAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var result = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add ImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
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

                var result = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.GetAllVW(x => x.IsDeleted == false);


                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add ImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpImpcatedProcessesByEventEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (!ModelState.IsValid) { Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {
                if (entity.CrisesEventId <= 0) return BadRequest("not found event id");
                if (entity.Processid <= 0) return BadRequest("not found event id");
                #region Requireds
                if (entity.CrisesEventId <= 0)
                    return Ok(await Result.FailAsync("CrisesEvent is Required", 422));
                if (entity.Processid <= 0)
                    return Ok(await Result.FailAsync("Process is Required", 422));

                #endregion
                var item = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.Update(entity);


                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit ImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpImpcatedProcessesByEventFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                var item = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.GetAllVW(x => x.IsDeleted == false);

                var end = item.Data.AsQueryable().Where(u => (filter.CrisesEventId == 0 || u.CrisesEventId == filter.CrisesEventId)
                && (filter.Processid == null || u.Processid == filter.Processid)).ToList();


                if (end.Count > 0)
                {
                    return Ok(await Result<List<BcmCmpImpcatedProcessesByEventVw>>.SuccessAsync(end));
                }
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search ImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
            }
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpImpcatedProcessesByEventFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpImpcatedProcessesByEventVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.CrisesEventId == 0 || c.CrisesEventId == request.Filter.CrisesEventId)
                && (request.Filter.Processid == 0 || c.Processid == request.Filter.Processid);

                }

                var itemsAll = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpImpcatedProcessesByEventVw>> items = new Result<IEnumerable<BcmCmpImpcatedProcessesByEventVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCmpImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCmpImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetByForEditId")]
        public async Task<ActionResult> GetByForEditId(long Id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (Id <= 0)
            {
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInEdit")}"));
            }

            try
            {
                var items = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.GetForUpdate<BcmCmpImpcatedProcessesByEventEditDto>(Id);

                return Ok(items);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByForEditId ImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("DELETE")]

        public async Task<ActionResult> DELETE(long Id)
        {

            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (Id <= 0) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}")); }

            try
            {
                var item = await crisesServiceManager.BcmCmpImpcatedProcessesByEventService.Remove(Id);


                return Ok(item);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Deleted ImpcatedProcessesByEvent, MESSAGE: {ex.Message}"));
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
