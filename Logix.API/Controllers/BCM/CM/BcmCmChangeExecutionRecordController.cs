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

    public class BcmCmChangeExecutionRecordController : BaseBCMChangeManagementController
    {
        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;

        private readonly int _permissionId = 30;

        public BcmCmChangeExecutionRecordController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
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
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmChangeExecutionRecordFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmChangeExecutionRecordVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                            && (string.IsNullOrEmpty(request.Filter.ExecutedChanges) || u.ExecutedChanges.Contains(request.Filter.ExecutedChanges))
                            && (string.IsNullOrEmpty(request.Filter.StageChangJustification) || u.StageChangJustification.Contains(request.Filter.StageChangJustification))
                           && (request.Filter.ChgRequestId == 0 || u.ChgRequestId == request.Filter.ChgRequestId)
                            && (request.Filter.VerifiedBy == 0 || u.VerifiedBy == request.Filter.VerifiedBy)
                            && (request.Filter.RequestStagId == 0 || u.RequestStagId == request.Filter.RequestStagId);
                }
                var itemsAll = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.GetAllVW(filterExpression);
                var result = itemsAll.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.VerificationDate))
                {
                    result = result.Where(a => DateHelper.StringDashToDate(a.VerificationDate) <= DateHelper.StringDashToDate(request.Filter.VerificationDate)).ToList();
                }
                if (!string.IsNullOrEmpty(request.Filter.EffectiveDate))
                {
                    result = result.Where(a => DateHelper.StringDashToDate(a.EffectiveDate) >= DateHelper.StringDashToDate(request.Filter.EffectiveDate)).ToList();
                }



                IResult<IEnumerable<BcmCmChangeExecutionRecordVw>> items = new Result<IEnumerable<BcmCmChangeExecutionRecordVw>>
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
        public async Task<ActionResult> Search(BcmCmChangeExecutionRecordFilterDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (obj == null)
                        return Ok(items);

                    var res = items.Data;


                    if (!string.IsNullOrEmpty(obj.ExecutedChanges))
                    {
                        res = res.Where(c => c.ExecutedChanges.Contains(obj.ExecutedChanges));
                    }


                    if (!string.IsNullOrEmpty(obj.StageChangJustification))
                    {
                        res = res.Where(c => c.StageChangJustification.Contains(obj.StageChangJustification));
                    }
                    if (obj.ChgRequestId > 0)
                    {
                        res = res.Where(c => c.ChgRequestId == obj.ChgRequestId);
                    }
                    if (obj.RequestStagId > 0)
                    {
                        res = res.Where(c => c.RequestStagId == obj.RequestStagId);
                    }


                    if (!string.IsNullOrEmpty(obj.VerificationDate))
                    {
                        res = res.Where(a => DateHelper.StringDashToDate(a.VerificationDate) <= DateHelper.StringDashToDate(obj.VerificationDate)).ToList();
                    }
                    if (!string.IsNullOrEmpty(obj.EffectiveDate))
                    {
                        res = res.Where(a => DateHelper.StringDashToDate(a.EffectiveDate) >= DateHelper.StringDashToDate(obj.EffectiveDate)).ToList();
                    }
                    var final = res.ToList();

                    return Ok(await Result<List<BcmCmChangeExecutionRecordVw>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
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
        public async Task<ActionResult> Add(BcmCmChangeExecutionRecordAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));



                var add = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmChangeExecutionRecordEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var update = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.Update(obj);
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

                var item = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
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

                var item = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.GetForUpdate<BcmCmChangeExecutionRecordEditDto>(id);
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

                var delete = await _CMChangeManagemntServiceManager.BcmCmChangeExecutionRecordService.Remove(id);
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
