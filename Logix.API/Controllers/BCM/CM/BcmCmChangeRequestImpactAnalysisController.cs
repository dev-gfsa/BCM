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

    public class BcmCmChangeRequestImpactAnalysisController : BaseBCMChangeManagementController
    {
        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;

        private readonly int _permissionId = 30;

        public BcmCmChangeRequestImpactAnalysisController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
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

                var items = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.GetAllVW(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmChangeRequestImpactAnalysisFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.ImpactIfNotImplemented))
                    {
                        res = res.Where(c => c.ImpactIfNotImplemented.Contains(filter.ImpactIfNotImplemented));
                    }
                    if (!string.IsNullOrEmpty(filter.EstimatedTime))
                    {
                        res = res.Where(c => c.EstimatedTime.Contains(filter.EstimatedTime));
                    }
                    if (!string.IsNullOrEmpty(filter.ApprovalStateJustification))
                    {
                        res = res.Where(c => c.ApprovalStateJustification.Contains(filter.ApprovalStateJustification));
                    }
                    if (!string.IsNullOrEmpty(filter.Risks))
                    {
                        res = res.Where(c => c.Risks.Contains(filter.Risks));
                    }
                    if (!string.IsNullOrEmpty(filter.ResourceRequired))
                    {
                        res = res.Where(c => c.ResourceRequired.Contains(filter.ResourceRequired));
                    }
                    if (!string.IsNullOrEmpty(filter.Reviewed))
                    {
                        res = res.Where(c => c.Reviewed.Contains(filter.Reviewed));
                    }
                    if (!string.IsNullOrEmpty(filter.Approved))
                    {
                        res = res.Where(c => c.Approved.Contains(filter.Approved));
                    }
                    if (!string.IsNullOrEmpty(filter.SkillRequirement))
                    {
                        res = res.Where(c => c.SkillRequirement.Contains(filter.SkillRequirement));
                    }
                    if (filter.ApprovalState > 0)
                    {
                        res = res.Where(c => c.ApprovalState == filter.ApprovalState);
                    }
                    if (filter.ApprovedBy > 0)
                    {
                        res = res.Where(c => filter.ApprovedBy == filter.ApprovedBy);
                    }
                    if (filter.ChgRequestId > 0)
                    {
                        res = res.Where(c => filter.ChgRequestId == filter.ChgRequestId);
                    }

                    if (filter.ReviewedBy > 0)
                    {
                        res = res.Where(c => filter.ReviewedBy == filter.ReviewedBy);
                    }

                    if (filter.EstimatedCost > 0)
                    {
                        res = res.Where(c => filter.EstimatedCost == filter.EstimatedCost);
                    }




                    var final = res.ToList();

                    return Ok(await Result<List<BcmCmChangeRequestImpactAnalysisVw>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmChangeRequestImpactAnalysisFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmChangeRequestImpactAnalysisVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.ResourceRequired.Contains(request.Filter.ResourceRequired) || string.IsNullOrEmpty(request.Filter.ResourceRequired))
                           && (u.Risks.Contains(request.Filter.Risks) || string.IsNullOrEmpty(request.Filter.Risks))
                           && (u.ApprovalStateJustification.Contains(request.Filter.ApprovalStateJustification) || string.IsNullOrEmpty(request.Filter.ApprovalStateJustification))
                           && (u.EstimatedTime.Contains(request.Filter.EstimatedTime) || string.IsNullOrEmpty(request.Filter.EstimatedTime))
                             && (u.ImpactIfNotImplemented.Contains(request.Filter.ImpactIfNotImplemented) || string.IsNullOrEmpty(request.Filter.ImpactIfNotImplemented))
                               && (string.IsNullOrEmpty(request.Filter.SkillRequirement) || u.SkillRequirement.Contains(request.Filter.SkillRequirement))
                                && (string.IsNullOrEmpty(request.Filter.Reviewed) || u.Reviewed.Contains(request.Filter.Reviewed.ToLower()))
                                 && (string.IsNullOrEmpty(request.Filter.Approved) || u.Approved.Contains(request.Filter.Approved.ToLower()))
                           && (request.Filter.ApprovalState == 0 || u.ApprovalState == request.Filter.ApprovalState)
                           && (request.Filter.ReviewedBy == 0 || u.ReviewedBy == request.Filter.ReviewedBy)
                             && (request.Filter.ApprovedBy == 0 || u.ApprovedBy == request.Filter.ApprovedBy)
                               && (request.Filter.ChgRequestId == 0 || u.ChgRequestId == request.Filter.ChgRequestId)
                               && (request.Filter.EstimatedCost == 0 || u.EstimatedCost == request.Filter.EstimatedCost);
                }
                var itemsAll = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.GetAllVW(filterExpression);



                IResult<IEnumerable<BcmCmChangeRequestImpactAnalysisVw>> items = new Result<IEnumerable<BcmCmChangeRequestImpactAnalysisVw>>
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


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmChangeRequestImpactAnalysisAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var add = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
				Log.Error(ex, "{Message}", ex.Message);
				return Ok(await Result.FailAsync($" يرجى البمحاولة مره اخرى !"));
			}
        }



        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmChangeRequestImpactAnalysisEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk || false)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var update = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.Update(obj);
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

                var item = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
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

                var item = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.GetForUpdate<BcmCmChangeRequestImpactAnalysisEditDto>(id);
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

                var delete = await _CMChangeManagemntServiceManager.BcmCmChangeRequestImpactAnalysisService.Remove(id);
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
