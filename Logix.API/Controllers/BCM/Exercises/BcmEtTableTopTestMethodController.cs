using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Excersise
{

    public class BcmEtTableTopTestMethodController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;


        public BcmEtTableTopTestMethodController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtTableTopTestMethodAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exceptio Add BcmEtTableTopTestMethod {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtTableTopTestMethodFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.FunctionTested))
                {
                    result = result.Where(c => c.FunctionTested.Contains(filter.FunctionTested)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.DateofTest))
                {
                    result = result.Where(c => DateHelper.StringToDate1(c.DateofTest) == DateHelper.StringToDate1(filter.DateofTest)).ToList();
                }
                if (filter.ExerciseId > 0)
                {
                    result = result.Where(c => c.ExerciseId == filter.ExerciseId).ToList();
                }
                if (filter.ProcessesTested > 0)
                {
                    result = result.Where(c => c.ProcessesTested == filter.ProcessesTested).ToList();
                }
                if (filter.BcmLocationId > 0)
                {
                    result = result.Where(c => c.BcmLocationId == filter.BcmLocationId).ToList();
                }



                return Ok(await Result<List<BcmEtTableTopTestMethodVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtTableTopTestMethod {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtTableTopTestMethodFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtTableTopTestMethodVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.FunctionTested) || c.FunctionTested.Contains(request.Filter.FunctionTested))
                    //&& (string.IsNullOrEmpty(request.Filter.DateofTest) || DateHelper.StringToDate1(c.DateofTest)== DateHelper.StringToDate1( request.Filter.DateofTest))
                      && (request.Filter.BcmLocationId == 0 || c.BcmLocationId == request.Filter.BcmLocationId)
                      && (request.Filter.ProcessesTested == 0 || c.ProcessesTested == request.Filter.ProcessesTested)
                    && (request.Filter.ExerciseId == 0 || c.ExerciseId == request.Filter.ExerciseId);
                }

                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.GetAllVW(filterExpression);
                var items = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.DateofTest))
                {
                    items = items.Where(c => DateHelper.StringToDate1(c.DateofTest) >= DateHelper.StringToDate1(request.Filter.DateofTest)).ToList();
                }

                IResult<IEnumerable<BcmEtTableTopTestMethodVw>> result = new Result<IEnumerable<BcmEtTableTopTestMethodVw>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtTableTopTestMethod {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtTableTopTestMethod"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtTableTopTestMethodEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Faild update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtTableTopTestMethod, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtTableTopTestMethod, MESSAGE: {ex.Message}"));
            }
        }



        [HttpGet("GetByToptest")]
        public async Task<IActionResult> GetByToptest(long id)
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


                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.GetAllVW(c => c.ExerciseId == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtTableTopTestMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.GetForUpdate<BcmEtTableTopTestMethod>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtTableTopTestMethod, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtTableTopTestMethodService.GetAll(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtTableTopTestMethod {ex.Message}"));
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
