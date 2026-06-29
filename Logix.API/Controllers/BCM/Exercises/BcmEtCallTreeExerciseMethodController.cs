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

    public class BcmEtCallTreeExerciseMethodController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;



        public BcmEtCallTreeExerciseMethodController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;

        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtCallTreeExerciseMethodAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtCallTreeExerciseMethod {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtCallTreeExerciseMethodFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.SuccessRate))
                {
                    result = result.Where(c => c.SuccessRate.Contains(filter.SuccessRate)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.TotalElapsedTime))
                {
                    result = result.Where(c => c.TotalElapsedTime.Contains(filter.TotalElapsedTime)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Date))
                {
                    result = result.Where(c => DateHelper.StringToDate1(c.Date) >= DateHelper.StringToDate1(filter.Date)).ToList();
                }
                if (filter.FunctionTest > 0)
                {
                    result = result.Where(c => c.FunctionTest == filter.FunctionTest).ToList();
                }
                if (filter.ExerciseId > 0)
                {
                    result = result.Where(c => c.ExerciseId == filter.ExerciseId).ToList();
                }

                if (filter.BcmLocationId > 0)
                {
                    result = result.Where(c => c.BcmLocationId == filter.BcmLocationId).ToList();
                }
                if (filter.BcmEmpId > 0)
                {
                    result = result.Where(c => c.BcmEmpId == filter.BcmEmpId).ToList();
                }



                return Ok(await Result<List<BcmEtCallTreeExerciseMethodVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtCallTreeExerciseMethod {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtCallTreeExerciseMethodFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtCallTreeExerciseMethodVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }

                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.SuccessRate) || c.SuccessRate.Contains(request.Filter.SuccessRate))
                     && (string.IsNullOrEmpty(request.Filter.TotalElapsedTime) || c.TotalElapsedTime.Contains(request.Filter.TotalElapsedTime))
                      && (request.Filter.ExerciseId == 0 || c.ExerciseId == request.Filter.ExerciseId)
                       && (request.Filter.BcmLocationId == 0 || c.BcmLocationId == request.Filter.BcmLocationId)
                        && (request.Filter.FunctionTest == 0 || c.FunctionTest == request.Filter.FunctionTest)
                         && (request.Filter.BcmEmpId == 0 || c.BcmEmpId == request.Filter.BcmEmpId);


                }

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.GetAllVW(filterExpression);
                var fin = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.Date))
                {
                    fin = fin.Where(c => DateHelper.StringToDate1(c.Date) >= DateHelper.StringToDate1(request.Filter.Date)).ToList();
                }
                IResult<IEnumerable<BcmEtCallTreeExerciseMethodVw>> result = new Result<IEnumerable<BcmEtCallTreeExerciseMethodVw>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtCallTreeExerciseMethod {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtCallTreeExerciseMethod"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtCallTreeExerciseMethodEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Faild update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtCallTreeExerciseMethod, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtCallTreeExerciseMethod, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetCalltree")]
        public async Task<IActionResult> GetCalltree(long id)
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


                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.GetAllVW(c => c.ExerciseId == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtCallTreeExerciseMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.GetForUpdate<BcmEtCallTreeExerciseMethodEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtCallTreeExerciseMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseMethodService.GetAllVW(c => c.IsDeleted == false);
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
