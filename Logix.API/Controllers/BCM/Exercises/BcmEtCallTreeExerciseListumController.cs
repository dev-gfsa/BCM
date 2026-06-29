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

    public class BcmEtCallTreeExerciseListumController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;



        public BcmEtCallTreeExerciseListumController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;

        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtCallTreeExerciseListumAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtCallTreeExerciseListum {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtCallTreeExerciseListumFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.ContactNumber))
                {
                    result = result.Where(c => c.ContactNumber.Contains(filter.ContactNumber)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.TimeOfContact))
                {
                    result = result.Where(c => TimeSpan.Parse(c.TimeOfContact) >= TimeSpan.Parse(filter.TimeOfContact)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.ContactMethod))
                {
                    result = result.Where(c => c.ContactMethod.Contains(filter.ContactMethod.ToLower())).ToList();
                }
                if (!string.IsNullOrEmpty(filter.CauseOfFailure))
                {
                    result = result.Where(c => c.CauseOfFailure.Contains(filter.CauseOfFailure.ToLower())).ToList();
                }
                if (filter.BcmEmpId > 0)
                {
                    result = result.Where(c => c.EmployeeId == filter.BcmEmpId).ToList();
                }
                if (filter.CallTreeExerciseMethodId > 0)
                {
                    result = result.Where(c => c.CallTreeExerciseMethodId == filter.CallTreeExerciseMethodId).ToList();
                }

                if (!string.IsNullOrEmpty(filter.TimeOfContact))
                {
                    result = result.Where(c => DateTime.Parse(c.TimeOfContact) >= DateTime.Parse(filter.TimeOfContact)).ToList();
                }



                return Ok(await Result<List<BcmEtCallTreeExerciseListAVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtCallTreeExerciseListum {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtCallTreeExerciseListumFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtCallTreeExerciseListAVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }

                {
                    filterExpression = c => c.IsDeleted == false
                    && (string.IsNullOrEmpty(request.Filter.ContactMethod) || c.ContactMethod.Contains(request.Filter.ContactMethod))
                     && (string.IsNullOrEmpty(request.Filter.ContactNumber) || c.ContactNumber.Contains(request.Filter.ContactNumber))
                        && (string.IsNullOrEmpty(request.Filter.PersonContacted) || c.PersonContacted.Contains(request.Filter.PersonContacted))
                      && (request.Filter.CallTreeExerciseMethodId == 0 || c.CallTreeExerciseMethodId == request.Filter.CallTreeExerciseMethodId)

                        && (string.IsNullOrEmpty(request.Filter.CauseOfFailure) || c.CauseOfFailure.Contains(request.Filter.CauseOfFailure))
                         && (request.Filter.BcmEmpId == 0 || c.EmployeeId == request.Filter.BcmEmpId);


                }



                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.GetAllVW(filterExpression);
                var fin = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.TimeOfContact))
                {
                    fin = fin.Where(c => TimeSpan.Parse(c.TimeOfContact) >= TimeSpan.Parse(request.Filter.TimeOfContact)).ToList();
                }
                IResult<IEnumerable<BcmEtCallTreeExerciseListAVw>> result = new Result<IEnumerable<BcmEtCallTreeExerciseListAVw>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtCallTreeExerciseListum {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Deleted BcmEtCallTreeExerciseListum ,Massge{ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtCallTreeExerciseListumEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Failed update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmEtCallTreeExerciseListum, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtCallTreeExerciseListum, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.GetForUpdate<BcmEtCallTreeExerciseListumEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtCallTreeExerciseListum, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListumService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtCallTreeExerciseListum {ex.Message}"));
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
