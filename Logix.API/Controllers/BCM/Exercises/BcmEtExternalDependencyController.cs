using System.Linq.Expressions;
using Logix.API.Controllers.BCM.Excersise;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Exercises
{

    public class BcmEtExternalDependencyController : BaseBCMExercisesApiController
    {
        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper _ddlHelper;
        private readonly int _permissionId = 20;


        public BcmEtExternalDependencyController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization
            , IApiDDLHelper ddlHelper)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
            this._ddlHelper = ddlHelper;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtExternalDependencyAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtExternalDependency {ex.Message}"));
            }

        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtExternalDependencyFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.GetAll(c => c.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(filter.Mobile))
                {
                    result = result.Where(c => c.Mobile.Contains(filter.Mobile)).ToList();
                }

                if (!string.IsNullOrEmpty(filter.TypeofService))
                {
                    result = result.Where(c => c.TypeofService.Contains(filter.TypeofService)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Email))
                {
                    result = result.Where(c => c.Email.Contains(filter.Email)).ToList();
                }
                if (!string.IsNullOrEmpty(filter.Name))
                {
                    result = result.Where(c => c.Name.Contains(filter.Name)).ToList();
                }
                if (filter.SimTestMethodId > 0)
                {
                    result = result.Where(c => c.SimTestMethodId == filter.SimTestMethodId).ToList();
                }
                if (filter.BcmEmpId > 0)
                {
                    result = result.Where(c => c.BcmEmpId == filter.BcmEmpId).ToList();
                }



                return Ok(await Result<List<BcmEtExternalDependencyDto>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtExternalDependency {ex.Message}"));
            }
        }


        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtExternalDependencyFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtExternalDependencyDto, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.SimTestMethodId == 0 || request.Filter.SimTestMethodId <= 0 || c.SimTestMethodId == request.Filter.SimTestMethodId)
                    && (request.Filter.BcmEmpId == 0 || request.Filter.BcmEmpId <= 0 || c.BcmEmpId == request.Filter.BcmEmpId)
                    && (string.IsNullOrEmpty(request.Filter.Mobile) || c.Mobile.Contains(request.Filter.Mobile))
                      && (string.IsNullOrEmpty(request.Filter.Email) || c.Email.Contains(request.Filter.Email.ToLower()))
                       && (string.IsNullOrEmpty(request.Filter.Name) || c.Name.Contains(request.Filter.Name.ToLower()))
                        && (string.IsNullOrEmpty(request.Filter.TypeofService) || c.TypeofService.Contains(request.Filter.TypeofService));


                }

                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.GetAll(filterExpression);

                IResult<IEnumerable<BcmEtExternalDependencyDto>> result = new Result<IEnumerable<BcmEtExternalDependencyDto>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtExternalDependency {ex.Message}================== "));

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

                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtExternalDependency"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtExternalDependencyEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Failed update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmEtExternalDependency, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtExternalDependency, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.GetForUpdate<BcmEtExternalDependencyEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtExternalDependency, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtExternalDependencyService.GetAllVW(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtExternalDependency {ex.Message}"));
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
