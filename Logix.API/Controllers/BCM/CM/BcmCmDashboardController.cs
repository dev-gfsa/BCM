using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace Logix.API.Controllers.BCM.CM
{

    public class BcmCmDashboardController : BaseBCMChangeManagementController
    {
        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper session;

        private readonly int _permissionId = 30;

        public BcmCmDashboardController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization,ISessionHelper session)
        {
            this._CMChangeManagemntServiceManager = changeManagemntServiceManager;
            this.permission = permission;
            this.localization = localization;
            this.session = session;
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmRequestAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.RequestDate.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("RequestDate is Required", 77));

                if (!obj.DepartmentBy.HasValue)
                    return Ok(await Result.FailAsync("DepartmentBy is Required", 78));

                if (!obj.InitiatedBy.HasValue)
                    return Ok(await Result.FailAsync("DepartmentBy is Required", 79));

                #endregion

                var add = await _CMChangeManagemntServiceManager.BcmCmRequestService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmRequestFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmRequestVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.RequestDescription.Contains(request.Filter.RequestDescription) || string.IsNullOrEmpty(request.Filter.RequestDescription))
                           && (u.Reason.Contains(request.Filter.Reason) || string.IsNullOrEmpty(request.Filter.Reason))
                           && (u.Benefit.Contains(request.Filter.Benefit) || string.IsNullOrEmpty(request.Filter.Benefit))
                           && (u.Purpose.Contains(request.Filter.Purpose) || string.IsNullOrEmpty(request.Filter.Purpose))
                            && (u.Alternate.Contains(request.Filter.Alternate) || string.IsNullOrEmpty(request.Filter.Alternate))
                            && (string.IsNullOrEmpty(request.Filter.Initiated) || u.Initiated.Contains(request.Filter.Initiated))
                            && (string.IsNullOrEmpty(request.Filter.Department) || u.Alternate.Contains(request.Filter.Department))
                              && (string.IsNullOrEmpty(request.Filter.Title) || u.Title.Contains(request.Filter.Title))
                           && (request.Filter.DepartmentBy == 0 || u.DepartmentBy == request.Filter.DepartmentBy)
                           && (request.Filter.InitiatedBy == 0 || u.InitiatedBy == request.Filter.InitiatedBy)
                          
                           && (request.Filter.BcmCmApprovalSateId == u.BcmCmApprovalSateId || u.BcmCmApprovalSateId == request.Filter.ApprovalSate);
                }
                var itemsAll = await _CMChangeManagemntServiceManager.BcmCmRequestService.GetAllVW(filterExpression);
                var result = itemsAll.Data.AsQueryable().ToList();

                if (!string.IsNullOrEmpty(request.Filter.RequestDate))
                {
                    result = result.Where(c => (DateHelper.StringDashToDate(c.RequestDate) >= DateHelper.StringDashToDate(request.Filter.RequestDate))).ToList();
                }
                IResult<IEnumerable<BcmCmRequestVw>> items = new Result<IEnumerable<BcmCmRequestVw>>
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

        [HttpGet("BcmCmStagesRequesCharts")]
        public async Task<ActionResult> BcmCmStagesRequesCharts()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await _CMChangeManagemntServiceManager.BcmCmRequestService.BcmCmStagesRequesCharts();
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpGet("BcmCmApprovalSateCharts")]
        public async Task<ActionResult> BcmCmApprovalSateCharts()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await _CMChangeManagemntServiceManager.BcmCmRequestService.BcmCmApprovalSateCharts();
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpGet("Approvals")]
        public async Task<IActionResult> Approvals(long RequestId)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await _CMChangeManagemntServiceManager.BcmCmRequestService.GetApprovalVw(RequestId);
                return Ok(items);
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

        [HttpGet("GetrequestDetails")]
        public async Task<IActionResult> GetrequestDetails(long id)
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

                var item = await _CMChangeManagemntServiceManager.BcmCmRequestService.GetRequestDetails(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("StateApproval")]
        public async Task<ActionResult> StateApproval(BcmCmStateApproval obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var result = await _CMChangeManagemntServiceManager.BcmCmRequestService.StateApproval(obj);

                return Ok(result);

            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpGet("StateUpdate")]
        public async Task<ActionResult> StateUpdate(long requestId,long stateId)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var result = await _CMChangeManagemntServiceManager.BcmCmRequestService.StateUpdate(requestId,stateId);

                return Ok(result);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
            }
        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmRequestEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                #region Requireds
                if (obj.RequestDate.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("RequestDate is Required", 77));

                if (!obj.DepartmentBy.HasValue)
                    return Ok(await Result.FailAsync("DepartmentBy is Required", 78));

                if (!obj.InitiatedBy.HasValue)
                    return Ok(await Result.FailAsync("DepartmentBy is Required", 79));

                #endregion

                var update = await _CMChangeManagemntServiceManager.BcmCmRequestService.Update(obj);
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

                var item = await _CMChangeManagemntServiceManager.BcmCmRequestService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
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

                var item = await _CMChangeManagemntServiceManager.BcmCmRequestService.GetForUpdate<BcmCmRequestEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
            }
        }


        [HttpGet("GetAllRequest")]
        public async Task<ActionResult> GetAllRequest()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                List<Statusvw> list = new List<Statusvw>(); 
                var items = await _CMChangeManagemntServiceManager.BcmCmStagesRequestService.GetAll(c => c.IsDeleted == false);
                var result = items.Data.ToList();

                foreach(var item in result)
                {
                    var requst= await _CMChangeManagemntServiceManager.BcmCmRequestService.GetAllVW(r=>r.IsDeleted == false && r.BcmCmStagesRequestId == item.Id);
                    var req=requst.Data.ToList();

                    var itemlis = new Statusvw();
                    itemlis.Id = item.Id;
                    itemlis.Name = item.Name;
                    itemlis.Color = item.Color;
                    itemlis.count= req.Count();
                    itemlis.request = req;
                    list.Add(itemlis);

                }
                return Ok(await Result<List<Statusvw>>.SuccessAsync(list));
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
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await _CMChangeManagemntServiceManager.BcmCmRequestService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
            }
        }

    }
}

