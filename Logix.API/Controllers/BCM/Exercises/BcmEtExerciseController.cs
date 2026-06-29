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

    public class BcmEtExerciseController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper _ddlHelper;
        private readonly int _permissionId = 20;


        public BcmEtExerciseController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization
            , IApiDDLHelper ddlHelper)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
            this._ddlHelper = ddlHelper;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtExerciseAddDto entity)
        {

            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var item = await _excersiseServiceManager.BcmEtExerciseService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exceptio Add BcmEtExercise {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtExerciseFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtExerciseService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.Name))
                {
                    result = result.Where(c => c.Name.Contains(filter.Name)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Description))
                {
                    result = result.Where(c => c.Description.Contains(filter.Description)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Objectives))
                {
                    result = result.Where(c => c.Objectives.Contains(filter.Objectives)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Duration))
                {
                    result = result.Where(c => c.Duration.Contains(filter.Duration)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Date))
                {
                    result = result.Where(c => DateHelper.StringToDate1(c.Date) >= DateHelper.StringToDate1(filter.Date)).ToList();
                }
                if (filter.ExercisesStateId > 0)
                {
                    result = result.Where(c => c.ExercisesStateId == filter.ExercisesStateId).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Rto))
                {
                    result = result.Where(c => c.Rto.Contains(filter.Rto)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Rpo))
                {
                    result = result.Where(c => c.Rpo.Contains(filter.Rpo)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Rate))
                {
                    result = result.Where(c => c.Rate.Contains(filter.Rate)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.DaysExerciseStart))
                {
                    result = result.Where(c => c.DaysExerciseStart.Contains(filter.DaysExerciseStart)).ToList();
                }
                if (filter.TestTypeId > 0)
                {
                    result = result.Where(c => c.TestTypeId == filter.TestTypeId).ToList();
                }

                if (filter.BcmLocationId > 0)
                {
                    result = result.Where(c => c.BcmLocationId == filter.BcmLocationId).ToList();
                }
                if (filter.BcmLocationId > 0)
                {
                    result = result.Where(c => c.Facilitator == filter.Facilitator).ToList();
                }

                return Ok(await Result<List<BcmEtExercisesVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtExerciseFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtExercisesVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.Name) || c.Name.Contains(request.Filter.Name))
                    && (string.IsNullOrEmpty(request.Filter.Description) || c.Description.Contains(request.Filter.Description))
                    && (string.IsNullOrEmpty(request.Filter.Date) || c.Date.Contains(request.Filter.Date))
                    && (string.IsNullOrEmpty(request.Filter.Rpo) || c.Rpo.Contains(request.Filter.Rpo))
                    && (string.IsNullOrEmpty(request.Filter.Rto) || c.Rto.Contains(request.Filter.Rto))
                     && (string.IsNullOrEmpty(request.Filter.Rate) || c.Rate.Contains(request.Filter.Rate))
                 && (string.IsNullOrEmpty(request.Filter.DaysExerciseStart) || c.DaysExerciseStart.Contains(request.Filter.DaysExerciseStart))
                  && (request.Filter.ExercisesStateId == 0 || c.ExercisesStateId == request.Filter.ExercisesStateId)
                  && (request.Filter.TestTypeId == 0 || c.TestTypeId == request.Filter.TestTypeId)
                  && (request.Filter.BcmLocationId == 0 || c.BcmLocationId == request.Filter.BcmLocationId)
                  && (request.Filter.Facilitator == 0 || c.Facilitator == request.Filter.Facilitator);
                }

                var item = await _excersiseServiceManager.BcmEtExerciseService.GetAllVW(filterExpression);

                IResult<IEnumerable<BcmEtExercisesVw>> result = new Result<IEnumerable<BcmEtExercisesVw>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtExercise {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtExerciseService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted Exercise"));
            }
        }
        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtExerciseEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtExerciseService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Faild update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtExercise, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtExerciseService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtExercise, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtExerciseService.GetForUpdate<BcmEtExerciseEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtExercise, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtExerciseService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtExercise {ex.Message}"));
            }
        }
        [HttpGet("ExercisesStateCharts")]
        public async Task<IActionResult> ExercisesStateCharts()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var item = await _excersiseServiceManager.BcmEtExerciseService.ExercisesStateCharts();
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtExercise {ex.Message}"));
            }
        }

        [HttpGet("ExercisesTypeCharts")]
        public async Task<IActionResult> ExercisesTypeCharts()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var item = await _excersiseServiceManager.BcmEtExerciseService.ExercisesTypeCharts();
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtExercise {ex.Message}"));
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
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }


    }
}

