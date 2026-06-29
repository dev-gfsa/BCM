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

    public class BcmCmRequestController : BaseBCMChangeManagementController
    {

        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper session;

        private readonly int _permissionId = 55;

        public BcmCmRequestController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization,
            ISessionHelper session)
        {
            this._CMChangeManagemntServiceManager = changeManagemntServiceManager;
            this.permission = permission;
            this.localization = localization;
            this.session = session;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await _CMChangeManagemntServiceManager.BcmCmRequestService.GetAll(c => c.IsDeleted == false);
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
                           && (u.InitiatedBy == session.EmpId);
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



        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmRequestFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await _CMChangeManagemntServiceManager.BcmCmRequestService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.RequestDescription))
                    {
                        res = res.Where(c => c.RequestDescription.Contains(filter.RequestDescription));
                    }
                    if (!string.IsNullOrEmpty(filter.Reason))
                    {
                        res = res.Where(c => c.Reason.Contains(filter.Reason));
                    }
                    if (!string.IsNullOrEmpty(filter.Purpose))
                    {
                        res = res.Where(c => c.Reason.Contains(filter.Purpose));
                    }
                    if (!string.IsNullOrEmpty(filter.Benefit))
                    {
                        res = res.Where(c => c.Benefit.Contains(filter.Benefit));
                    }
                    if (!string.IsNullOrEmpty(filter.Initiated))
                    {
                        res = res.Where(c => c.Initiated.Contains(filter.Initiated));
                    }
                    if (!string.IsNullOrEmpty(filter.Department))
                    {
                        res = res.Where(c => c.Department.Contains(filter.Department));
                    }
                    if (!string.IsNullOrEmpty(filter.RequestDate))
                    {
                        res = res.Where(c => DateHelper.StringDashToDate(c.RequestDate) >= DateHelper.StringDashToDate(filter.Purpose));
                    }
                    if (filter.DepartmentBy > 0)
                    {
                        res = res.Where(c => filter.DepartmentBy == filter.InitiatedBy);
                    }
                    if (filter.InitiatedBy > 0)
                    {
                        res = res.Where(c => filter.InitiatedBy == filter.InitiatedBy);
                    }




                    var final = res.ToList();

                    return Ok(await Result<List<BcmCmRequestVw>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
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


        [HttpPost("Submitchangerequest")]
        public async Task<ActionResult> Submitchangerequest(RequestAddDto obj)
        {
            try
            {
                bool hasDuplicates = obj.bcmDocument.GroupBy(item => item.BcmDocumentBy)
                             .Any(group => group.Count() > 1);
                if (hasDuplicates)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("RepetitionDocument")}"));
                }
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));



                var add = await _CMChangeManagemntServiceManager.BcmCmRequestService.changerequest(obj);
                return Ok(add);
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