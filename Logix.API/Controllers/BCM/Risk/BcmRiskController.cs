using System.Linq.Expressions;
using Logix.API.Controllers.BCM.Risk.ViewModel;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Risk
{
    public class BcmRiskController : BaseRiskApiController
    {
        private readonly IBCMMainServiceManager mainServiceManager;
        private readonly IBcmRiskServiceManager bcmRiskServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 13;


        public BcmRiskController(
           IBCMMainServiceManager mainServiceManager,
        IBcmRiskServiceManager bcmRiskServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.bcmRiskServiceManager = bcmRiskServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmRiskServiceManager.BcmRiskService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmRisk, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmRiskFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                Expression<Func<BcmRisksVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                          && (u.ContextualIssues.Contains(request.Filter.ContextualIssues) || string.IsNullOrEmpty(request.Filter.ContextualIssues))
                          && (u.RiskName.Contains(request.Filter.RiskName) || string.IsNullOrEmpty(request.Filter.RiskName))
                          && (request.Filter.RiskPriority == null || u.RiskPriority == request.Filter.RiskPriority)
                          && (request.Filter.EnvironmentType == null || u.EnvironmentType == request.Filter.EnvironmentType)
                          && (request.Filter.ContextCategoryid == null || u.ContextCategoryid == request.Filter.ContextCategoryid);
                }
                var itemsAll = await bcmRiskServiceManager.BcmRiskService.GetAllVW(filterExpression);

                IResult<IEnumerable<BcmRisksVw>> items = new Result<IEnumerable<BcmRisksVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmRisks, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetInitial")]
        public async Task<IActionResult> GetInitial()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                var items = await bcmRiskServiceManager.BcmRiskService.GetRiskAssessmentMatrixInitial();
                if (items.Succeeded)
                {
                    if (items.Data.Any())
                        return Ok(await Result<IEnumerable<dynamic>>.SuccessAsync(items.Data));
                    return Ok(await Result<object>.SuccessAsync(items.Data, localization.GetResource1("NosearchResult")));


                }
                return Ok(await Result<object>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<object>.FailAsync(ex.Message));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmRiskDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcmRiskServiceManager.BcmRiskService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmRiskEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmRiskServiceManager.BcmRiskService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysLookupDataController, MESSAGE: {ex.Message}"));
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

                var item = await bcmRiskServiceManager.BcmRiskService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmBiaAssessment, MESSAGE: {ex.Message}"));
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

                var item = await bcmRiskServiceManager.BcmRiskService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await bcmRiskServiceManager.BcmRiskService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysLookupDataController, MESSAGE: {ex.Message}"));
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


        [HttpGet("GetChartRisk")]
        public async Task<IActionResult> GetChartRisk(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));
				RiskAssessmentVm obj = new();

                // Get Facility Data
                var getAssesment = await bcmRiskServiceManager.BcmRiskAssessmentService.GetOne(c => c.Risksid == id && c.IsDeleted == false);
                if (getAssesment.Succeeded && getAssesment.Data != null)
                {
                    obj.Assesments = getAssesment.Data;
                }

                // Get Branches Data
                var getMitigation = await bcmRiskServiceManager.BcmRiskMitigationService.GetOne(c => c.Risksid == id && c.IsDeleted == false);
                if (getMitigation.Succeeded && getMitigation.Data != null)
                {
                    obj.Mitigations = getMitigation.Data;


                }

                return Ok(await Result<RiskAssessmentVm>.SuccessAsync(obj));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp: {ex.Message}"));
            }
        }

    }
}
