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

    public class BcmEtCheckListExerciseMethodController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;



        public BcmEtCheckListExerciseMethodController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;

        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtCheckListExerciseMethodAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exceptio Add BcmEtCheckListExerciseMethod {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtCheckListExerciseMethodFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.Details))
                {
                    result = result.Where(c => c.Details.Contains(filter.Details)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Date))
                {
                    result = result.Where(c => DateHelper.StringToDate1(c.Date) >= DateHelper.StringToDate1(filter.Date)).ToList();
                }
                if (filter.ExerciseId > 0)
                {
                    result = result.Where(c => c.ExerciseId == filter.ExerciseId).ToList();
                }
                if (filter.BcmProcesseId > 0)
                {
                    result = result.Where(c => c.BcmProcesseId == filter.BcmProcesseId).ToList();
                }

                if (filter.BcmLocationId > 0)
                {
                    result = result.Where(c => c.BcmLocationId == filter.BcmLocationId).ToList();
                }



                return Ok(await Result<List<BcmEtCheckListExerciseMethodVw>>.SuccessAsync(result));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtCheckListExerciseMethod {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtCheckListExerciseMethodFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtCheckListExerciseMethodVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.Details) || c.Details.Contains(request.Filter.Details))

                      && (request.Filter.ExerciseId == 0 || c.ExerciseId == request.Filter.ExerciseId)
                       && (request.Filter.BcmLocationId == 0 || c.BcmLocationId == request.Filter.BcmLocationId)
                        && (request.Filter.BcmProcesseId == 0 || c.BcmProcesseId == request.Filter.BcmProcesseId);

                }

                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.GetAllVW(filterExpression);
                var fin = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.Date))
                {
                    fin = fin.Where(c => DateHelper.StringToDate1(c.Date) >= DateHelper.StringToDate1(request.Filter.Date)).ToList();
                }
                IResult<IEnumerable<BcmEtCheckListExerciseMethodVw>> result = new Result<IEnumerable<BcmEtCheckListExerciseMethodVw>>
                {
                    Data = fin.Skip(request.Skip).Take(request.Take).ToList(),
                    RowCount = item.Data.Count(),
                    Status = item.Status,
                    Succeeded = item.Succeeded,


                };
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtCheckListExerciseMethod {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtCheckListExerciseMethod"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtCheckListExerciseMethodEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Failed update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmEtCheckListExerciseMethod, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtCheckListExerciseMethod, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdChecklistTesting")]
        public async Task<IActionResult> GetByIdChecklistTesting(long id)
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


                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.GetAllVW(c => c.ExerciseId == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtCheckListExerciseMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.GetForUpdate<BcmEtCheckListExerciseMethodEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtCheckListExerciseMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCheckListExerciseMethodService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtCheckListExerciseMethod {ex.Message}"));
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
