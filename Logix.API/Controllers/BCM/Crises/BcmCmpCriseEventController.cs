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

    public class BcmCmpCriseEventController : BaseBCMCrisesApiController
    {
        private readonly IBCMCrisesServiceManager crisesServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;
        private readonly int _permissionId = 14;

        public BcmCmpCriseEventController(IBCMCrisesServiceManager crisesServiceManager, IPermissionHelper permission, ILocalizationService localization)
        {
            this.crisesServiceManager = crisesServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmpCriseEventAddDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid)
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
            try
            {

                var result = await crisesServiceManager.BcmCmpCriseEventService.Add(entity);

                return Ok(result);



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add CriseEvent, MESSAGE: {ex.Message}"));
            }

        }

        [HttpGet("DDLCrisesBy")]
        public async Task<IActionResult> DDLCrisesBy(long id)
        {
            if (id <= 0)
            {
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
            }
            try
            {
                var cr = await crisesServiceManager.BcmCmpCriseEventService.GetById(id);
                List<BcmCmpCriseEventDto> list = new List<BcmCmpCriseEventDto>();
                list.Add(cr.Data);

                return Ok(await Result<List<BcmCmpCriseEventDto>>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmpCriseEventFilterDto Filter)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var item = await crisesServiceManager.BcmCmpCriseEventService.GetAllVW(u => u.IsDeleted == false);
                var result = item.Data.AsQueryable().ToList();
                if (Filter == null)
                {
                    result = result.Where(u => u.IsDeleted == false).ToList();
                }
                else
                {
                    result = result.Where(u =>
                          (u.Name.Contains(Filter.Name) || string.IsNullOrEmpty(Filter.Name))
                          && (u.Type == Filter.Type || Filter.Type == 0)

                          && (string.IsNullOrEmpty(Filter.Description) || u.Description.Contains(Filter.Description))

                          && (Filter.CriseEventRootCasueId == 0 || u.CriseEventRootCasueId == Filter.CriseEventRootCasueId)
                          && (Filter.CrisesLocationId == 0 || u.CrisesLocationId == Filter.CrisesLocationId)
                          && (Filter.ReportEmployeId == 0 || u.ReportEmployeId == Filter.ReportEmployeId)
                          && (Filter.ReportEmployeId == 0 || u.ReportEmployeId == Filter.ReportEmployeId)
                          && (Filter.BossInVicinity == 0 || u.BossInVicinity == Filter.BossInVicinity)
                          && (Filter.CrisesStateLookup == 0 || u.CrisesStateLookup == Filter.CrisesStateLookup)
                            && (Filter.Impact == 0 || u.Impact == Filter.Impact)
                              && (Filter.Probability == 0 || u.Probability == Filter.Probability)

                         ).ToList();
                }
                if (!string.IsNullOrEmpty(Filter.StartDate))
                {
                    result = result.Where(u => DateHelper.StringDashToDate(u.StartDate) >= DateHelper.StringDashToDate(Filter.StartDate)).ToList();
                }


                return Ok(await Result<List<BcmCmpCriseEventVw>>.SuccessAsync(result));



            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search CrisesEvent, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmpCriseEventFilterDto> request)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {


                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmpCriseEventVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                            && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                           && (u.Type == 0 || request.Filter.Type == 0)

                           && (string.IsNullOrEmpty(request.Filter.Description) || u.Description.Contains(request.Filter.Description))

                           && (request.Filter.CriseEventRootCasueId == 0 || u.CriseEventRootCasueId == request.Filter.CriseEventRootCasueId)
                           && ((request.Filter.CrisesLocationId == 0) || u.CrisesLocationId == request.Filter.CrisesLocationId)
                           && (request.Filter.ReportEmployeId == 0 || u.ReportEmployeId == request.Filter.ReportEmployeId)
                           && (request.Filter.ReportEmployeId == 0 || u.ReportEmployeId == request.Filter.ReportEmployeId)
                           && (request.Filter.BossInVicinity == 0 || u.BossInVicinity == request.Filter.BossInVicinity)
                          && (request.Filter.CrisesStateLookup == 0 || u.CrisesStateLookup == request.Filter.CrisesStateLookup)
                           && (request.Filter.Impact == 0 || u.Impact == request.Filter.Impact)
                            && (request.Filter.Probability == 0 || u.Probability == request.Filter.Probability);


                }


                var itemsAll = await crisesServiceManager.BcmCmpCriseEventService.GetAllVW(filterExpression);
                var item = itemsAll.Data.AsQueryable().ToList();
                if (!string.IsNullOrEmpty(request.Filter.StartDate))
                {
                    item = item.Where(u => DateHelper.StringToDate1(u.StartDate) >= DateHelper.StringToDate1(request.Filter.StartDate)).ToList();
                }
                IResult<IEnumerable<BcmCmpCriseEventVw>> items = new Result<IEnumerable<BcmCmpCriseEventVw>>
                {
                    Data = item.Skip(request.Skip).Take(request.Take),
                    RowCount = itemsAll.Data.Count(),
                    Status = itemsAll.Status,
                    Succeeded = itemsAll.Succeeded,
                };
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAllPaginationFilter CriseEvents, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetAllVW")]
        public async Task<ActionResult> GetAllVW()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            try
            {
                var items = await crisesServiceManager.BcmCmpCriseEventService.GetAllVW(u => u.IsDeleted == false);
                var result = items.Data.AsQueryable().ToList();


                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAllVW CriseEvent, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("DELETE")]
        public async Task<ActionResult> DELETE(long id)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {


                if (id == null || id == 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                }
                var item = await crisesServiceManager.BcmCmpCriseEventService.Remove(id);

                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete CrisesEvent, MESSAGE: {ex.Message}"));
            }

        }
        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmpCriseEventEditDto entity)
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));
            if (!ModelState.IsValid) { return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}")); }

            try
            {
                var item = await crisesServiceManager.BcmCmpCriseEventService.Update(entity);
                return Ok(item);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit CriseEvent, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await crisesServiceManager.BcmCmpCriseEventService.GetAll(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll CriseEvent, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("BcmCmpClassification")]
        public async Task<ActionResult> BcmCmpClassification()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await crisesServiceManager.BcmCmpCriseEventService.BcmCmpClassificationCharts();
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmCmpClassificationCharts, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("CrisesImpactMatricesVwCharts")]
        public async Task<ActionResult> CrisesImpactMatricesVwCharts()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await crisesServiceManager.BcmCmpCriseEventService.CrisesImpactMatricesVwCharts();
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll CrisesImpactMatricesVwCharts, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("CrisesStateCharts")]
        public async Task<ActionResult> CrisesStateCharts()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await crisesServiceManager.BcmCmpCriseEventService.CrisesStateCharts();
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll CrisesStateCharts, MESSAGE: {ex.Message}"));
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


                var item = await crisesServiceManager.BcmCmpCriseEventService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById CrisesEvent, MESSAGE: {ex.Message}"));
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

                var item = await crisesServiceManager.BcmCmpCriseEventService.GetForUpdate<BcmCmpCriseEventEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit CrisesEvent, MESSAGE: {ex.Message}"));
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

        [HttpGet("CriseDetail")]
        public async Task<IActionResult> CriseDetail(long id)
        {


            if (id <= 0)
            {
                return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
            }
            try
            {


                var item = await crisesServiceManager.BcmCmpCriseEventService.GetById(id);
                var DamageAssetAssessment = await crisesServiceManager.BcmCmpDamageAssetAssessmentService.GetAll(x => x.IsDeleted == false && x.CrisesEventId == id);
                var QualitativeAssessmentCheckList = await crisesServiceManager.BcmCmpQualitativeAssessmentCheckListService.GetAll(u => u.IsDeleted == false && u.CrisesEventId == id);

                CriseDetail detail = new CriseDetail();

                detail.CriseEventDto = item.Data;
                detail.QualitativeAssessmentCheckList = QualitativeAssessmentCheckList.Data;
                detail.DamageAssetAssessmen = DamageAssetAssessment.Data;



                return Ok(detail);
            }
            catch (Exception ex)
            {

                return Ok($"{ex.Message}");

            }




        }
    }
}
