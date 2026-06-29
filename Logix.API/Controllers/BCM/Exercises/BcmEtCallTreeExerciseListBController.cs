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

    public class BcmEtCallTreeExerciseListBController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;


        public BcmEtCallTreeExerciseListBController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtCallTreeExerciseListBAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtCallTreeExerciseListBDto {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtCallTreeExerciseListBFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.StartTime))
                {

                    result = result.Where(c => TimeSpan.Parse(c.StartTime) >= TimeSpan.Parse(filter.StartTime)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.EndTime))
                {
                    result = result.Where(c => TimeSpan.Parse(c.EndTime) <= TimeSpan.Parse(filter.EndTime)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.ElapseTime))
                {
                    var test = TimeSpan.Parse(filter.ElapseTime);
                    result = result.Where(c => TimeSpan.Parse(c.ElapseTime) >= TimeSpan.Parse(filter.ElapseTime)).ToList();
                }
                if (filter.CallTreeExerciseMethodId > 0)
                {
                    result = result = result.Where(c => c.CallTreeExerciseMethodId == filter.CallTreeExerciseMethodId).ToList();
                }
                if (filter.BcmEmpId > 0)
                {
                    result = result = result.Where(c => c.BcmEmpId == filter.BcmEmpId).ToList();
                }



                return Ok(await Result<List<BcmEtCallTreeExerciseListBVw>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtCallTreeExerciseListB {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtCallTreeExerciseListBFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtCallTreeExerciseListBVw, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {



                    filterExpression = c => c.IsDeleted == false

                    && (request.Filter.BcmEmpId == 0 || c.BcmEmpId == request.Filter.BcmEmpId)
                    && (string.IsNullOrEmpty(request.Filter.PersonContacted) || c.PersonContacted.Contains(request.Filter.PersonContacted))
                   && (request.Filter.CallTreeExerciseMethodId == 0 || c.CallTreeExerciseMethodId == request.Filter.CallTreeExerciseMethodId)
                   ;
                }

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.GetAllVW(filterExpression);
                var items = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.ElapseTime))
                {
                    items = items.Where(c => TimeSpan.Parse(c.ElapseTime) >= TimeSpan.Parse(request.Filter.ElapseTime)).ToList();
                }
                if (!string.IsNullOrEmpty(request.Filter.EndTime))
                {
                    items = items.Where(c => TimeSpan.Parse(c.EndTime) >= TimeSpan.Parse(request.Filter.EndTime)).ToList();
                }
                if (!string.IsNullOrEmpty(request.Filter.EndTime))
                {
                    items = items.Where(c => TimeSpan.Parse(c.EndTime) >= TimeSpan.Parse(request.Filter.EndTime)).ToList();
                }
                IResult<IEnumerable<BcmEtCallTreeExerciseListBVw>> result = new Result<IEnumerable<BcmEtCallTreeExerciseListBVw>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtCallTreeExerciseListB {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Deleted BcmEtCallTreeExerciseListBDto , {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtCallTreeExerciseListBEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtCallTreeExerciseListB, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtCallTreeExerciseListB, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.GetForUpdate<BcmEtCallTreeExerciseListBEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtCallTreeExerciseListB, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtCallTreeExerciseListBService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtCallTreeExerciseListB {ex.Message}"));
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
