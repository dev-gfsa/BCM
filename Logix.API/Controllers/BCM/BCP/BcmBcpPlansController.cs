using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace Logix.API.Controllers.BCM.BCP
{
    public class BcmBcpPlansController : BaseBCMBCPApiController //BcpPlan 
    {
        private readonly IBCMBCPServiceManager BCPServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly string[] _includes = { nameof(BcmBcpPlanDto.BcmDepartment), nameof(BcmBcpPlanDto.BcmEmployee), nameof(BcmBcpPlanDto.ApprovalState), nameof(BcmBcpPlanDto.BCPLead) };
        private readonly int _permissionId = 16;

        public BcmBcpPlansController(IBCMBCPServiceManager BCPServiceManager,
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
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await BCPServiceManager.BcmBcpPlanService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmBcpPlanFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmBcpPlanDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                           && (u.Overview.Contains(request.Filter.Overview) || string.IsNullOrEmpty(request.Filter.Overview))
                           && (u.Scope.Contains(request.Filter.Scope) || string.IsNullOrEmpty(request.Filter.Scope))
                           && (u.Policy.Contains(request.Filter.Policy) || string.IsNullOrEmpty(request.Filter.Policy))
                           && (u.Objective.Contains(request.Filter.Objective) || string.IsNullOrEmpty(request.Filter.Objective))
                           && (u.ApprovalDate.Contains(request.Filter.ApprovalDate) || string.IsNullOrEmpty(request.Filter.ApprovalDate))
                           && (u.NextReviewDate.Contains(request.Filter.NextReviewDate) || string.IsNullOrEmpty(request.Filter.NextReviewDate))
                           && (u.Template.Contains(request.Filter.Template) || string.IsNullOrEmpty(request.Filter.Template))
                           && (request.Filter.BcmDepartmentId == null || u.BcmDepartmentId == request.Filter.BcmDepartmentId)
                           && (request.Filter.ApprovalStateId == null || u.ApprovalStateId == request.Filter.ApprovalStateId)
                           && (request.Filter.BcmEmployeeId == null || u.BcmEmployeeId == request.Filter.BcmEmployeeId)
                           && (request.Filter.BCPLeadId == null || u.BCPLeadId == request.Filter.BCPLeadId);
                }
                var itemsAll = await BCPServiceManager.BcmBcpPlanService.GetAll(filterExpression, _includes);
                IResult<IEnumerable<BcmBcpPlanDto>> items = new Result<IEnumerable<BcmBcpPlanDto>>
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
        public async Task<ActionResult> Search(BcmBcpPlanFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await BCPServiceManager.BcmBcpPlanService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => c.Name.Contains(filter.Name));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<BcmBcpPlanDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmBcpPlan, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmBcpPlanAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.Name.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("Name is Required", 422));

                if (!obj.BcmDepartmentId.HasValue)
                    return Ok(await Result.FailAsync("BcmDepartmentId is Required", 422));

                if (!obj.BcmEmployeeId.HasValue)
                    return Ok(await Result.FailAsync("BcmEmployeeId is Required", 422));

                if (!obj.ApprovalStateId.HasValue)
                    return Ok(await Result.FailAsync("ApprovalStateId is Required", 422));

                if (!obj.BCPLeadId.HasValue)
                    return Ok(await Result.FailAsync("BCPLeadId is Required", 422));

                #endregion

                var add = await BCPServiceManager.BcmBcpPlanService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmBcpPlanEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.Name.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("Name is Required", 422));

                if (!obj.BcmDepartmentId.HasValue)
                    return Ok(await Result.FailAsync("BcmDepartmentId is Required", 422));

                if (!obj.BcmEmployeeId.HasValue)
                    return Ok(await Result.FailAsync("BcmEmployeeId is Required", 422));

                if (!obj.ApprovalStateId.HasValue)
                    return Ok(await Result.FailAsync("ApprovalStateId is Required", 422));

                if (!obj.BCPLeadId.HasValue)
                    return Ok(await Result.FailAsync("BCPLeadId is Required", 422));

                #endregion

                var update = await BCPServiceManager.BcmBcpPlanService.Update(obj);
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
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await BCPServiceManager.BcmBcpPlanService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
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
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await BCPServiceManager.BcmBcpPlanService.GetForUpdate<BcmBcpPlanEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmBcpPlan, MESSAGE: {ex.Message}"));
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

                var delete = await BCPServiceManager.BcmBcpPlanService.Remove(id);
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
                var per = await permission.ScreenAllTPermission(_permissionId);
                return Ok(per);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }
    }
}
