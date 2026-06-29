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

    public class BcmEtTableTopMethodVerificationController : BaseBCMExercisesApiController // TableTopMethodVerification
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper _ddlHelper;
        private readonly int _permissionId = 20;


        public BcmEtTableTopMethodVerificationController(IBCMEtExercisesServiceManager tExcersiseServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization
            , IApiDDLHelper ddlHelper)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
            this._ddlHelper = ddlHelper;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtTableTopMethodVerificationAddDto entity)
        {

            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtTableTopMethodVerification {ex.Message}"));
            }

        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtTableTopMethodVerificationFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.ProposedAction))
                {
                    result = result.Where(c => c.ProposedAction.Contains(filter.ProposedAction)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.ClosureDate))
                {
                    result = result.Where(c => DateHelper.StringToDate1(c.ClosureDate) > DateHelper.StringToDate1(filter.ClosureDate)).ToList();
                }
                if (filter.ExercisesState > 0)
                {
                    result = result.Where(c => c.ExercisesState == filter.ExercisesState).ToList();
                }
                if (filter.Responsibility > 0)
                {
                    result = result.Where(c => c.Responsibility == filter.Responsibility).ToList();
                }
                if (filter.TopTestMethodId > 0)
                {
                    result = result.Where(c => c.TopTestMethodId == filter.TopTestMethodId).ToList();
                }



                return Ok(await Result<List<BcmEtTableTopMethodVerificationVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtTableTopMethodVerification {ex.Message}"));
            }
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtTableTopMethodVerificationFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtTableTopMethodVerificationVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.ProposedAction) || c.ProposedAction.Contains(request.Filter.ProposedAction))
                    && (request.Filter.ExercisesState == 0 || c.ExercisesState == request.Filter.ExercisesState)
                     //&& (string.IsNullOrEmpty(request.Filter.ClosureDate) || DateHelper.StringToDate1(c.ClosureDate)>=DateHelper.StringToDate1( request.Filter.ClosureDate))
                     && (request.Filter.Responsibility == 0 || c.Responsibility == request.Filter.Responsibility)
                      && (request.Filter.TopTestMethodId == 0 || c.TopTestMethodId == request.Filter.TopTestMethodId);
                }

                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.GetAllVW(filterExpression);
                var items = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.ClosureDate))
                {
                    items = items.Where(c => DateHelper.StringToDate1(c.ClosureDate) >= DateHelper.StringToDate1(request.Filter.ClosureDate)).ToList();
                }

                IResult<IEnumerable<BcmEtTableTopMethodVerificationVw>> result = new Result<IEnumerable<BcmEtTableTopMethodVerificationVw>>
                {
                    Data = items.Skip(request.Skip).Take(request.Take).ToList(),
                    RowCount = item.Data.Count(),
                    Status = item.Status,
                    Succeeded = item.Succeeded,


                };
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtTableTopMethodVerification {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtTableTopMethodVerification"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtTableTopMethodVerificationEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Faild update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtTableTopMethodVerification, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtTableTopMethodVerification, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.GetForUpdate<BcmEtTableTopMethodVerificationEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtTableTopMethodVerification, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtTableTopMethodVerificationService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtTableTopMethodVerification {ex.Message}"));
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
