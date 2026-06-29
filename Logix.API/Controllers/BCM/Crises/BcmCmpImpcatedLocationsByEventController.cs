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

    public class BcmCmpImpcatedLocationsByEventController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;
        private readonly IApiDDLHelper ddlHelper;

        public BcmCmpImpcatedLocationsByEventController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission,
            ILocalizationService localization,
            IApiDDLHelper ddlHelper)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
            this.ddlHelper = ddlHelper;
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpImpcatedLocationsByEventAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var result = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.Add(entity);

                return Ok(result);





            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
            }

        }




        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpImpcatedLocationsByEventFliterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpImpcatedLocationsByEventVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.CrisesEventId == 0 || c.CrisesEventId == request.Filter.CrisesEventId)
                && (request.Filter.Locationid == 0 || c.Locationid == request.Filter.Locationid);

                }

                var itemsAll = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpImpcatedLocationsByEventVw>> items = new Result<IEnumerable<BcmCmpImpcatedLocationsByEventVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in GetAllPaginationFilter ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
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

                var result = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.GetAllVW(x => x.IsDeleted == false);
                var fand = result.Data.ToList();

                return Ok(fand);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
            }

        }

        [HttpGet("GetAllVw")]
        public async Task<ActionResult> GetAllVw()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {

                var result = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.GetAllVW(u => u.IsDeleted == false);
                var fand = result.Data.ToList();

                return Ok(fand);





            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAllVW ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpImpcatedLocationsByEventEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (!ModelState.IsValid) { Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {


                var item = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.Update(entity);


                return Ok(item);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpImpcatedLocationsByEventFliterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (filter == null)
            {
                return BadRequest("not found data");
            }
            try
            {
                var item = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.GetAllVW(x => x.IsDeleted == false
                && (filter.CrisesEventId == 0 || x.CrisesEventId == filter.CrisesEventId)
                && (filter.Locationid == 0 || x.Locationid == filter.Locationid));
                var end = item.Data.ToList();


                return Ok(await Result<List<BcmCmpImpcatedLocationsByEventVw>>.SuccessAsync(end));



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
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
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
            }

            try
            {
                var items = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.GetForUpdate<BcmCmpImpcatedLocationsByEventEditDto>(Id);

                return Ok(items);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByForEditId ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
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
                var item = await crisesServiceManager.BcmCmpImpcatedLocationsByEventService.Remove(Id);



                return Ok(item);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delet ImpcatedLocationsByEvent, MESSAGE: {ex.Message}"));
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
