using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCP;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.BCP
{
    public class BcmBcpRelatedExcersiseController : BaseBCMBCPApiController
    {
        private readonly IBCMBCPServiceManager BCPServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 16;

        public BcmBcpRelatedExcersiseController(IBCMBCPServiceManager BCPServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.BCPServiceManager = BCPServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await BCPServiceManager.BcmBcpRelatedExcersiseService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmBcpRelatedExcersiseFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmBcpRelatedExcersiseVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                     && (request.Filter.ExercisesPlanid == 0 || u.ExercisesPlanid == request.Filter.ExercisesPlanid)
                     && (request.Filter.PlanId == 0 || u.PlanId == request.Filter.PlanId);
                }
                var itemsAll = await BCPServiceManager.BcmBcpRelatedExcersiseService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmBcpRelatedExcersiseVw>> items = new Result<IEnumerable<BcmBcpRelatedExcersiseVw>>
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


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmBcpRelatedExcersiseFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await BCPServiceManager.BcmBcpRelatedExcersiseService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;
                    var final = res.ToList();

                    return Ok(await Result<List<BcmBcpRelatedExcersiseDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmBcpRelatedExcersiseDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (!obj.PlanId.HasValue)
                    return Ok(await Result.FailAsync("BcmBcpPlanId is Required", 422));

                //if (!obj.ExercisesPlanid.HasValue)
                //return Ok(await Result.FailAsync("BcmEmployeeId is Required", 422));
                #endregion

                var add = await BCPServiceManager.BcmBcpRelatedExcersiseService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmBcpRelatedExcersiseEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (!obj.PlanId.HasValue)
                    return Ok(await Result.FailAsync("BcmBcpPlanId is Required", 422));

                // if (!obj.ExercisesPlanid.HasValue)
                // return Ok(await Result.FailAsync("BcmEmployeeId is Required", 422));
                #endregion

                var update = await BCPServiceManager.BcmBcpRelatedExcersiseService.Update(obj);
                return Ok(update);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await BCPServiceManager.BcmBcpRelatedExcersiseService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await BCPServiceManager.BcmBcpRelatedExcersiseService.GetForUpdate<BcmBcpRelatedExcersiseEditDto>(id);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await BCPServiceManager.BcmBcpRelatedExcersiseService.Remove(id);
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
