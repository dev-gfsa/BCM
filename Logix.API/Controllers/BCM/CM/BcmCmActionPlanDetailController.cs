using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCM.CM
{

    public class BcmCmActionPlanDetailController : BaseBCMChangeManagementController
    {

        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;

        private readonly int _permissionId = 30;

        public BcmCmActionPlanDetailController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this._CMChangeManagemntServiceManager = changeManagemntServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmActionPlanDetailFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmActionPlanDetailsVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                            && (string.IsNullOrEmpty(request.Filter.Task) || u.Task.Contains(request.Filter.Task))
                            && (string.IsNullOrEmpty(request.Filter.Responsibility) || u.Responsibility.Contains(request.Filter.Responsibility))
                           && (request.Filter.BcmCmActionPlanId == 0 || u.BcmCmActionPlanId == request.Filter.BcmCmActionPlanId)
                           && (request.Filter.BcmCmRequestId == 0 || u.BcmCmRequestId == request.Filter.BcmCmRequestId)
                           && (request.Filter.StatusLookUpId == 0 || u.StatusLookUpId == request.Filter.StatusLookUpId)
                           && (request.Filter.BcmEmployeesId == 0 || u.BcmEmployeesId == request.Filter.BcmEmployeesId);
                }
                var itemsAll = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.GetAllVW(filterExpression);
                var result = itemsAll.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.TargetDate))
                {
                    result = result.Where(a => DateHelper.StringDashToDate(a.TargetDate) >= DateHelper.StringDashToDate(request.Filter.TargetDate)).ToList();
                }
                if (!string.IsNullOrEmpty(request.Filter.StartDate))
                {
                    result = result.Where(a => DateHelper.StringDashToDate(a.StartDate) >= DateHelper.StringDashToDate(request.Filter.StartDate)).ToList();
                }
                if (!string.IsNullOrEmpty(request.Filter.CompletionDate))
                {
                    result = result.Where(a => DateHelper.StringDashToDate(a.CompletionDate) <= DateHelper.StringDashToDate(request.Filter.CompletionDate)).ToList();
                }



                IResult<IEnumerable<BcmCmActionPlanDetailsVw>> items = new Result<IEnumerable<BcmCmActionPlanDetailsVw>>
                {
                    Data = result.Skip(request.Skip).Take(request.Take),
                    RowCount = result.Count(),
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
        public async Task<ActionResult> Search(BcmCmActionPlanDetailFilterDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (obj == null)
                        return Ok(items);

                    var res = items.Data;


                    if (!string.IsNullOrEmpty(obj.Task))
                    {
                        res = res.Where(c => c.Task.Contains(obj.Task));
                    }
                    if (obj.StatusLookUpId>0)
                    {
                        res = res.Where(c => c.StatusLookUpId==obj.StatusLookUpId);
                    }
                    if (obj.BcmCmRequestId > 0)
                    {
                        res = res.Where(c => c.BcmCmRequestId == obj.BcmCmRequestId);
                    }
                    if (obj.BcmEmployeesId > 0)
                    {
                        res = res.Where(c => c.BcmEmployeesId == obj.BcmEmployeesId);
                    }


                    if (!string.IsNullOrEmpty(obj.Responsibility))
                    {
                        res = res.Where(c => c.Responsibility.Contains(obj.Responsibility));
                    }

                    if (!string.IsNullOrEmpty(obj.TargetDate))
                    {
                        res = res.Where(a => DateHelper.StringDashToDate(a.TargetDate) >= DateHelper.StringDashToDate(obj.TargetDate)).ToList();
                    }
                    if (!string.IsNullOrEmpty(obj.CompletionDate))
                    {
                        res = res.Where(a => DateHelper.StringDashToDate(a.CompletionDate) <= DateHelper.StringDashToDate(obj.CompletionDate)).ToList();
                    }
                    var final = res.ToList();

                    return Ok(await Result<List<BcmCmActionPlanDetailDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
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
        public async Task<ActionResult> Add(BcmCmActionPlanDetailAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));



                var add = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmActionPlanDetailEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var update = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.Update(obj);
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
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.GetOne(c => c.Id == id && c.IsDeleted == false);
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
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.GetForUpdate<BcmCmActionPlanDetailEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpDelete("DELETE")]
        public async Task<IActionResult> DELETE(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await _CMChangeManagemntServiceManager.BcmCmActionPlanDetailService.Remove(id);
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
