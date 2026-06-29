using System.Linq.Expressions;
using Logix.API.Controllers.BCM.Excersise;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Exercises;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Exercises
{

    public class BcmEtTableTopRecoveryPlanController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper _ddlHelper;
        private readonly int _permissionId = 20;


        public BcmEtTableTopRecoveryPlanController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization
            , IApiDDLHelper ddlHelper)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
            this._ddlHelper = ddlHelper;
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtTableTopRecoveryPlanAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtTableTopRecoveryPlan {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtTableTopRecoveryPlanFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.EvaluationNote))
                {
                    result = result.Where(c => c.EvaluationNote.Contains(filter.EvaluationNote)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Mtpd))
                {
                    result = result.Where(c => c.Mtpd.Contains(filter.Mtpd)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Mtpdjustification))
                {
                    result = result.Where(c => c.Mtpd.Contains(filter.Mtpd)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Rto))
                {
                    result = result.Where(c => c.Rto.Contains(filter.Rto)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Rtojustification))
                {
                    result = result.Where(c => c.Rtojustification.Contains(filter.Rtojustification)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Attribute))
                {
                    result = result.Where(c => c.Attribute.Contains(filter.Attribute)).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Rpojustification))
                {
                    result = result.Where(c => c.Rpojustification.Contains(filter.Rpojustification)).ToList();
                }
                if (filter.ItDrPlanId > 0)
                {
                    result = result.Where(c => c.ItDrPlanId == filter.ItDrPlanId).ToList();
                }
                if (filter.TopTestMethodId > 0)
                {
                    result = result.Where(c => c.TopTestMethodId == filter.TopTestMethodId).ToList();
                }



                return Ok(await Result<List<BcmEtTableTopRecoveryPlanVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtTableTopRecoveryPlan {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtTableTopRecoveryPlanFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtTableTopRecoveryPlanVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.Mtpd) || c.Mtpd.Contains(request.Filter.Mtpd))
                     && (string.IsNullOrEmpty(request.Filter.EvaluationNote) || c.EvaluationNote.Contains(request.Filter.EvaluationNote))
                   && (string.IsNullOrEmpty(request.Filter.Mtpdjustification) || c.Mtpdjustification.Contains(request.Filter.Mtpdjustification))
                      && (string.IsNullOrEmpty(request.Filter.Rto) || c.Rto.Contains(request.Filter.Rto))
                    && (string.IsNullOrEmpty(request.Filter.Rtojustification) || c.Rto.Contains(request.Filter.Rtojustification))
                     && (string.IsNullOrEmpty(request.Filter.Attribute) || c.Attribute.Contains(request.Filter.Attribute))
                      && (string.IsNullOrEmpty(request.Filter.Rpojustification) || c.Rpojustification.Contains(request.Filter.Rpojustification))
                       && (request.Filter.ItDrPlanId == 0 || c.TopTestMethodId == request.Filter.TopTestMethodId)
                        && (request.Filter.TopTestMethodId == 0 || c.TopTestMethodId == request.Filter.TopTestMethodId);
                }

                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.GetAllVW(filterExpression);

                IResult<IEnumerable<BcmEtTableTopRecoveryPlanVw>> result = new Result<IEnumerable<BcmEtTableTopRecoveryPlanVw>>
                {
                    Data = item.Data.Skip(request.Skip).Take(request.Take).ToList(),
                    RowCount = item.Data.Count(),
                    Status = item.Status,
                    Succeeded = item.Succeeded,


                };
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtTableTopRecoveryPlan {ex.Message}================== "));

            }
        }

        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long Id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (Id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtTableTopRecoveryPlan"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtTableTopRecoveryPlanEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Faild update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtTableTopRecoveryPlan, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtTableTopRecoveryPlan, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.GetForUpdate<BcmEtTableTopRecoveryPlanEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtTableTopRecoveryPlan, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var item = await _excersiseServiceManager.BcmEtTableTopRecoveryPlanService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtTableTopRecoveryPlan {ex.Message}"));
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
