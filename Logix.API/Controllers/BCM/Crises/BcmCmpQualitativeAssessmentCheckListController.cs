using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Crises
{

    public class BcmCmpQualitativeAssessmentCheckListController : BaseBCMCrisesApiController
    {

        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 14;

        public BcmCmpQualitativeAssessmentCheckListController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpQualitativeAssessmentCheckListAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (entity == null) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }
            try
            {
                if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

                var result = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCmpQualitativeAssessmentCheckList, MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpQualitativeAssessmentCheckListFilterDto filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var items = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetAllVW(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().Where(c => (filter.CrisesEventId == 0 || c.CrisesEventId == filter.CrisesEventId)
                && (string.IsNullOrEmpty(filter.Description) || c.Description.Contains(filter.Description))
                && (string.IsNullOrEmpty(filter.Name) || c.Name.Contains(filter.Name))).ToList();

                return Ok(Result<List<BcmCmpQualitativeAssessmentCheckListVw>>.SuccessAsync(result));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
            }
        }



        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpQualitativeAssessmentCheckListFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpQualitativeAssessmentCheckListVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.CrisesEventId == 0 || c.CrisesEventId == request.Filter.CrisesEventId)
                && (string.IsNullOrEmpty(request.Filter.Description) || c.Description.Contains(request.Filter.Description))
                && (string.IsNullOrEmpty(request.Filter.Name) || c.Name.Contains(request.Filter.Name));

                }

                var itemsAll = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetAllVW(filterExpression);
                IResult<IEnumerable<BcmCmpQualitativeAssessmentCheckListVw>> items = new Result<IEnumerable<BcmCmpQualitativeAssessmentCheckListVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
            }
        }



        [HttpPost("GetAllQualitativeAssessment")]
        public async Task<ActionResult> GetAllQualitativeAssessment(Request<BcmCmpQualitativeAssessmentCheckListFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpQualitativeAssessmentCheckListDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = c => c.IsDeleted == false
                    && (request.Filter.CrisesEventId == 0 || c.CrisesEventId == request.Filter.CrisesEventId)
                && (string.IsNullOrEmpty(request.Filter.Description) || c.Description.Contains(request.Filter.Description))
                && (string.IsNullOrEmpty(request.Filter.Name) || c.Name.Contains(request.Filter.Name));

                }

                //var itemsAll = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetAllVW(filterExpression);
                var itemall = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetQualitativeAssessment(request.Filter.CrisesEventId.Value);

                IResult<IEnumerable<BcmCmpQualitativeAssessmentCheckListDto>> items = new Result<IEnumerable<BcmCmpQualitativeAssessmentCheckListDto>>
                {
                    Data = itemall.Data.Skip(request.Skip).Take(request.Take),
                    RowCount = itemall.Data.Count(),
                    Status = itemall.Status,
                    Succeeded = itemall.Succeeded,
                };
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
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
                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.Remove(id);

                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
            }

        }

        //[HttpGet("IsAtive")]
        //public async Task<ActionResult> IsAtive(long id)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));


        //        if (id <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
        //        var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.IsActive(id);

        //        return Ok(item);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in IsActive QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
        //    }

        //}


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpQualitativeAssessmentCheckListEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit QualitativeAssessmentCheckList, MESSAGE: {ex.Message}"));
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
                var List = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetAllVW(u => u.IsDeleted == false);
                var resut = List.Data.AsQueryable().ToList();
                return Ok(resut);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetForUpdate<BcmCmpQualitativeAssessmentCheckListEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit QualitativeAssessmentCheckLis, MESSAGE: {ex.Message}"));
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
