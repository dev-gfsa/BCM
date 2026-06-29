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

    public class BcmEtSimulationTestMethodController : BaseBCMExercisesApiController
    {
        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper _ddlHelper;
        private readonly int _permissionId = 20;


        public BcmEtSimulationTestMethodController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization
            , IApiDDLHelper ddlHelper)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
            this._ddlHelper = ddlHelper;
        }



        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtSimulationTestMethodFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.GetAllVW(c => c.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.ScenarioDescription))
                {
                    result = result.Where(c => c.ScenarioDescription.Contains(filter.ScenarioDescription)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.DateofTest))
                {
                    result = result.Where(c => DateHelper.StringToDate1(c.DateofTest) >= DateHelper.StringToDate1(filter.DateofTest)).ToList();
                }
                if (filter.ExerciseId > 0)
                {
                    result = result.Where(c => c.ExerciseId == filter.ExerciseId).ToList();
                }
                if (!string.IsNullOrEmpty(filter.ServicesImpacted))
                {
                    result = result.Where(c => c.ServicesImpacted.Contains(filter.ServicesImpacted)).ToList();
                }
                if (filter.BcmLocation > 0)
                {
                    result = result.Where(c => c.BcmLocation == filter.BcmLocation).ToList();
                }
                if (filter.BcmProcessesTested > 0)
                {
                    result = result.Where(c => c.BcmProcessesTested == filter.BcmProcessesTested).ToList();
                }


                return Ok(await Result<List<BcmEtSimulationTestMethodVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtSimulationTestMethod {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtSimulationTestMethodFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtSimulationTestMethodVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.ScenarioDescription) || c.ScenarioDescription.Contains(request.Filter.ScenarioDescription.ToLower()))

                      && (string.IsNullOrEmpty(request.Filter.ServicesImpacted) || c.ServicesImpacted.Contains(request.Filter.ServicesImpacted))
                      && (request.Filter.BcmLocation == 0 || c.BcmLocation == request.Filter.BcmLocation)
                      && (request.Filter.BcmProcessesTested == 0 || c.BcmProcessesTested == request.Filter.BcmProcessesTested)
                     && (request.Filter.ExerciseId == 0 || c.ExerciseId == request.Filter.ExerciseId);
                }

                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.GetAllVW(filterExpression);
                var items = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.DateofTest))
                {
                    items = items.Where(c => DateHelper.StringDashToDate(c.DateofTest) >= DateHelper.StringDashToDate(request.Filter.DateofTest)).ToList();

                }

                IResult<IEnumerable<BcmEtSimulationTestMethodVw>> result = new Result<IEnumerable<BcmEtSimulationTestMethodVw>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtSimulationTestMethod {ex.Message}================== "));

            }
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtSimulationTestMethodAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add SimulationTestMethod {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtSimulationTestMethod"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtSimulationTestMethodEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Faild update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtSimulationTestMethod, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.GetOneVW(c => c.IsDeleted == false && c.Id == id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtSimulationTestMethod, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetByIdIntegratedSimulation")]
        public async Task<IActionResult> GetByIdIntegratedSimulation(long id)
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


                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.GetAllVW(c => c.IsDeleted == false && c.ExerciseId == id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtSimulationTestMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.GetForUpdate<BcmEtSimulationTestMethodEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtSimulationTestMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtSimulationTestMethodService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtSimulationTestMethod {ex.Message}"));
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
