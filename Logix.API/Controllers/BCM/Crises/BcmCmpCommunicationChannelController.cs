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

    public class BcmCmpCommunicationChannelController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;
        private readonly int _permissionId = 14;

        public BcmCmpCommunicationChannelController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpCommunicationChannelAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid)
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
            try
            {

                var result = await crisesServiceManager.BcmCmpCommunicationChannelService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add CommunicationChannel, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpCommunicationChannelFilterDto Filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var item = await crisesServiceManager.BcmCmpCommunicationChannelService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (Filter == null)
                {
                    result = result.Where(u => u.IsDeleted == false).ToList();
                }
                else
                {
                    result = result.Where(u =>
                          (u.Name.Contains(Filter.Name) || string.IsNullOrEmpty(Filter.Name))
                          && (Filter.CommTeam == 0 || u.CommTeam == Filter.CommTeam)



                          && (Filter.PlanId == 0 || u.PlanId == Filter.PlanId)).ToList();
                }


                return Ok(await Result<List<BcmCmpCommunicationChannelsVw>>.SuccessAsync(result));



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search CommunicationChannel, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpCommunicationChannelFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpCommunicationChannelsVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                            && (string.IsNullOrEmpty(request.Filter.Name) || u.Name.Contains(request.Filter.Name))

                            && (request.Filter.CommTeam == 0 || u.CommTeam == request.Filter.CommTeam)
                           && (request.Filter.PlanId == 0 || u.PlanId == request.Filter.PlanId);


                }

                var itemsAll = await crisesServiceManager.BcmCmpCommunicationChannelService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpCommunicationChannelsVw>> items = new Result<IEnumerable<BcmCmpCommunicationChannelsVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in GetAllPaginationFilter CommunicationChannel, MESSAGE: {ex.Message}"));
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
                var item = await crisesServiceManager.BcmCmpCommunicationChannelService.Remove(id);

                return Ok(await Result.SuccessAsync($"Success Delete : {item}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete CommunicationCannel, MESSAGE: {ex.Message}"));
            }

        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpCommunicationChannelEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

            try
            {
                var item = await crisesServiceManager.BcmCmpCommunicationChannelService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit CommunicationChannel, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpCommunicationChannelService.GetAllVW(u => u.IsDeleted == false);

                return Ok(List);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll CommunicationChannel, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpCommunicationChannelService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById CommunicationCannel, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpCommunicationChannelService.GetForUpdate<BcmCmpCommunicationChannelEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit CommunicationCannel, MESSAGE: {ex.Message}"));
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
