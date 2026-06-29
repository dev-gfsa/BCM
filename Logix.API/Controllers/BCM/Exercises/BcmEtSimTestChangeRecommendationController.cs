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

    public class BcmEtSimTestChangeRecommendationController : BaseBCMExercisesApiController
    {

        private readonly IBCMEtExercisesServiceManager _excersiseServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 20;


        public BcmEtSimTestChangeRecommendationController(IBCMEtExercisesServiceManager tExcersiseServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this._excersiseServiceManager = tExcersiseServiceManager;
            this.permission = permission;
            this.localization = localization;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmEtSimTestChangeRecommendationAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.Add(entity);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Add BcmEtSimTestChangeRecommendation {ex.Message}"));
            }

        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmEtSimTestChangeRecommendationFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.GetAll(c => c.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (filter.SimTestMethodId > 0)
                {
                    result = result.Where(c => c.SimTestMethodId == filter.SimTestMethodId).ToList();
                }
                if (!string.IsNullOrEmpty(filter.ChangeText))
                {
                    result = result.Where(c => c.ChangeText.Contains(filter.ChangeText)).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Comments))
                {
                    result = result.Where(c => c.Comments.Contains(filter.Comments)).ToList();
                }







                return Ok(await Result<List<BcmEtSimTestChangeRecommendationDto>>.SuccessAsync(result));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"Exception Search BcmEtSimTestChangeRecommendation {ex.Message}"));
            }
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmEtSimTestChangeRecommendationFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                Expression<Func<BcmEtSimTestChangeRecommendationDto, bool>> filterExpression;
                if (request == null)
                {
                    filterExpression = c => c.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.SimTestMethodId == 0 || c.SimTestMethodId == request.Filter.SimTestMethodId)
                    && (string.IsNullOrEmpty(request.Filter.Comments) || c.Comments.Contains(request.Filter.Comments.ToLower()))
                    && (string.IsNullOrEmpty(request.Filter.ChangeText) || c.ChangeText.Contains(request.Filter.ChangeText));


                }

                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.GetAll(filterExpression);

                IResult<IEnumerable<BcmEtSimTestChangeRecommendationDto>> result = new Result<IEnumerable<BcmEtSimTestChangeRecommendationDto>>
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
                return Ok(await Result.FailAsync($" ====Exception Filter BcmEtSimTestChangeRecommendation {ex.Message}================== "));

            }
        }



        [HttpDelete("DELETE")]
        public async Task<ActionResult> Deleted(long Id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                if (Id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.Remove(Id);
                return Ok(item);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync("Exception Deleted BcmEtSimTestChangeRecommendation"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmEtSimTestChangeRecommendationEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));


            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.Update(entity);
                if (item.Succeeded) { return Ok(item); }
                return Ok(await Result.FailAsync("Faild update"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Eidt BcmEtSimTestChangeRecommendation, MESSAGE: {ex.Message}"));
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


                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmEtSimTestChangeRecommendation, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.GetForUpdate<BcmEtSimTestChangeRecommendationEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmEtSimTestChangeRecommendation, MESSAGE: {ex.Message}"));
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

                var item = await _excersiseServiceManager.BcmEtSimTestChangeRecommendationService.GetAll(c => c.IsDeleted == false);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp GetAll BcmEtSimTestChangeRecommendationDto {ex.Message}"));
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
