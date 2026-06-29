using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;
using Logix.Infrastructure.Repositories.BCM.Risk;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace Logix.API.Controllers.BCM.Risk
{
    public class BcmRiskMatrixController : BaseRiskApiController
    {
        private readonly IBcmRiskServiceManager bcmRiskServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 13;


        public BcmRiskMatrixController(
           IBcmRiskServiceManager bcmRiskServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization)
        {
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
                 if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmRiskServiceManager.BcmRiskMatrixService.GetAll(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmRiskMatrix, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmRiskMatrixFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                Expression<Func<BcmRiskMatrixDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                          && (u.Context.Contains(request.Filter.Context) || string.IsNullOrEmpty(request.Filter.Context))
                          && (request.Filter.RiskType == null || u.RiskType == request.Filter.RiskType)
                          && (request.Filter.LikelyhoodIntial == null || u.LikelyhoodIntial == request.Filter.LikelyhoodIntial)
                          && (request.Filter.LikelyHoodAfter == null || u.LikelyHoodAfter == request.Filter.LikelyHoodAfter)
                          && (request.Filter.ImpactIntial == null || u.ImpactIntial == request.Filter.ImpactIntial)
                          && (request.Filter.ImpactAfter == null || u.ImpactAfter == request.Filter.ImpactAfter);
                }
                var itemsAll = await bcmRiskServiceManager.BcmRiskMatrixService.GetAllVW();

                IResult<IEnumerable<BcmRiskMatrixVw>> items = new Result<IEnumerable<BcmRiskMatrixVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmRiskMatrix, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmRiskMatrixDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmRiskServiceManager.BcmRiskMatrixService.GetAll(x =>
                    x.IsDeleted == false
                    && (filter.Id == 0 || filter.Id == x.Id)
                    && (filter.ImpactAfter == 0 || filter.ImpactAfter == x.ImpactAfter)
                    && (filter.ImpactIntial == 0 || filter.ImpactIntial == x.ImpactIntial)
                    && (filter.LikelyHoodAfter == 0 || filter.LikelyHoodAfter == x.LikelyHoodAfter)
                    && (filter.LikelyhoodIntial == 0 || filter.LikelyhoodIntial == x.LikelyhoodIntial)
                    && (filter.RiskType == 0 || filter.RiskType == x.RiskType)
                       );
                if (items.Succeeded)
                {
                    var res = items.Data;


                    return Ok(await Result<List<BcmRiskMatrixDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmRiskMatrix, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetAfter")]
        public async Task<IActionResult> GetAfter()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk && true)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                var items = await bcmRiskServiceManager.BcmRiskMatrixService.GetRiskAssessmentMatrixAfter();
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

        [HttpGet("GetRiskRiskSummery")]
        public async Task<IActionResult> GetRiskRiskSummery()
        {
            var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            try
            {
                var items = await bcmRiskServiceManager.BcmRiskMatrixService.GetRiskRiskSummery();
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
        public async Task<ActionResult> Add(BcmRiskMatrixDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcmRiskServiceManager.BcmRiskMatrixService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmRiskMatrix, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmRiskMatrixEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmRiskServiceManager.BcmRiskMatrixService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmRiskMatrix, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcmRiskServiceManager.BcmRiskMatrixService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmRiskMatrix, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcmRiskServiceManager.BcmRiskMatrixService.GetOne(x => x.Id == id && x.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmRiskMatrix, MESSAGE: {ex.Message}"));
            }
        }


        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await bcmRiskServiceManager.BcmRiskMatrixService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmRiskMatrix, MESSAGE: {ex.Message}"));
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
