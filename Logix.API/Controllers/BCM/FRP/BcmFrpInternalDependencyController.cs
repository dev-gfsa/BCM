using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.FRP;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.FRP
{
    public class BcmFrpInternalDependencyController : BaseFrpApiController
    {

        private readonly IBCMFRPServiceManager frpIntDependecyServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 22;

        public BcmFrpInternalDependencyController(
            IBCMFRPServiceManager frpIntDependecyServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization
            )
        {
            this.frpIntDependecyServiceManager = frpIntDependecyServiceManager;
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

                var items = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmFrpInternalDependencyDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmFrpInternalDependencyFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmFrpInternalDependencyVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    //&& (u.OwnerId.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                    //&& (u.Purpose.Contains(request.Filter.Purpose) || string.IsNullOrEmpty(request.Filter.Purpose))
                    && (u.Description.Contains(request.Filter.Description) || string.IsNullOrEmpty(request.Filter.Description))
                    && (request.Filter.FunctionRpid == null || u.FunctionRpid == request.Filter.FunctionRpid)
                    && (request.Filter.OwnerId == null || u.OwnerId == request.Filter.OwnerId);

                }
                var itemsAll = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmFrpInternalDependencyVw>> items = new Result<IEnumerable<BcmFrpInternalDependencyVw>>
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

                var item = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmFrpInternalDependencyFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.GetAll(c => c.IsDeleted == false);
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

                    return Ok(await Result<List<BcmFrpInternalDependencyDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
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
        public async Task<ActionResult> Edit(BcmFrpInternalDependencyEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.Update(obj);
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

                var item = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.GetForUpdate<BcmFrpInternalDependencyEditDto>(id);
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

                var delete = await frpIntDependecyServiceManager.BcmFrpInternalDependencyService.Remove(id);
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
