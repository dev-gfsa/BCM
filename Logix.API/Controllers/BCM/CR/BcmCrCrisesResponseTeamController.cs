using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.CR
{

    [Route($"api/{ApiConfig.ApiVersion}/CR/[controller]")]
    [ApiController]
    public class BcmCrCrisesResponseTeamController : ControllerBase
    {


        private readonly IBCMCRServiceManager crResTeamServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 18;

        public BcmCrCrisesResponseTeamController(IBCMCRServiceManager crResTeamServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization
            )
        {
            this.crResTeamServiceManager = crResTeamServiceManager;
            this.permission = permission;
            this.localization = localization;

        }


        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {

                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.GetAllVW(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCrCrisesResponseTeamAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (entity == null) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var add = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.Add(entity);
                return Ok(add);

            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}

        }





        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCrCrisesResponseTeamFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCrCrisesResponseTeamVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    && (request.Filter.BcmCrisesResponseId == 0 || u.BcmCrisesResponseId == request.Filter.BcmCrisesResponseId)
                     && (request.Filter.BcmTeamId == 0 || u.BcmTeamId == request.Filter.BcmTeamId);

                }

                var itemsAll = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCrCrisesResponseTeamVw>> items = new Result<IEnumerable<BcmCrCrisesResponseTeamVw>>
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
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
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

                var item = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCrThreatFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    //if (!string.IsNullOrEmpty(filter.Name))
                    //{
                    //    res = res.Where(c => c.Name.Contains(filter.Name));
                    //}

                    var final = res.ToList();

                    return Ok(await Result<List<BcmCrCrisesResponseTeamDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCrCrisesResponseTeamEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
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

                var item = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.GetForUpdate<BcmCrCrisesResponseTeamEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await crResTeamServiceManager.BcmCrCrisesResponseTeamService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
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
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

    }
}
