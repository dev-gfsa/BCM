using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Crises
{

    public class BcmCmpQualitativeAssessmentCheckListItemController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpQualitativeAssessmentCheckListItemController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpQualitativeAssessmentCheckListItemAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (entity == null) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var result = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCmpQualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
            }

        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpQualitativeAssessmentCheckListItemFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var items = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.GetAll(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().Where(c => (filter.CheckListId == 0 || c.CheckListId == filter.CheckListId)
                && (string.IsNullOrEmpty(filter.Description) || c.Description.Contains(filter.Description))

                && (string.IsNullOrEmpty(filter.Comment) || c.Comment.Contains(filter.Comment))).ToList();

                return Ok(Result<List<BcmCmpQualitativeAssessmentCheckListItemDto>>.SuccessAsync(result));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search QualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
            }
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpQualitativeAssessmentCheckListItemFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpQualitativeAssessmentCheckListItemDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.CheckListId == 0 || c.CheckListId == request.Filter.CheckListId)
                && (string.IsNullOrEmpty(request.Filter.Description) || c.Description.Contains(request.Filter.Description))
                && (string.IsNullOrEmpty(request.Filter.Comment) || c.Comment.Contains(request.Filter.Comment)
             );

                }

                var itemsAll = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.GetAll(filterExpression);
                IResult<IEnumerable<BcmCmpQualitativeAssessmentCheckListItemDto>> items = new Result<IEnumerable<BcmCmpQualitativeAssessmentCheckListItemDto>>
                {
                    Data = itemsAll.Data.Skip(request.Skip).Take(request.Take),
                    RowCount = itemsAll.Data.Count(),
                    Status = itemsAll.Status,
                    Succeeded = itemsAll.Succeeded,
                };
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCmpQualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
            }
        }



        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCmpQualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpQualitativeAssessmentCheckListItemEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit QualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var List = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.GetAll(u => u.IsDeleted == false);

                return Ok(List);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll QualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById QualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListItemService.GetForUpdate<BcmCmpQualitativeAssessmentCheckListItemEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit QualitativeAssessmentCheckListItem, MESSAGE: {ex.Message}"));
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
