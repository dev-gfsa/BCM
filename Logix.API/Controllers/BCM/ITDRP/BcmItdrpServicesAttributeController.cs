using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.ITDRP
{
    public class BcmItdrpServicesAttributeController : BaseITDRPApiController
    {
        private readonly IBCMItdrpServiceManager bcmitdrpServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 21;


        public BcmItdrpServicesAttributeController(
           IBCMItdrpServiceManager bcmitdrpServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization)
        {
            this.bcmitdrpServiceManager = bcmitdrpServiceManager;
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

                var items = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmItdrpServicesAttributeFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                Expression<Func<BcmItdrpServicesAttributeDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Mtpd.Contains(request.Filter.Mtpd) || string.IsNullOrEmpty(request.Filter.Mtpd))
                           && (u.Rpo.Contains(request.Filter.Rpo) || string.IsNullOrEmpty(request.Filter.Rpo))
                           && (u.Rto.Contains(request.Filter.Rto) || string.IsNullOrEmpty(request.Filter.Rto))
                           && (request.Filter.Duration == null || u.Duration == request.Filter.Duration)
                           && (request.Filter.Priority == null || u.Priority == request.Filter.Priority)
                           && (request.Filter.StartTime == null || u.StartTime == request.Filter.StartTime)
                           && (request.Filter.ItserviceId == null || u.ItserviceId == request.Filter.ItserviceId);
                }

                var itemsAll = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.GetAll(filterExpression);
                IResult<IEnumerable<BcmItdrpServicesAttributeDto>> items = new Result<IEnumerable<BcmItdrpServicesAttributeDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmItdrpServicesAttributeFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.GetAll(x =>
                    x.IsDeleted == false
                    && (filter.Id == 0 || filter.Id == x.Id)
                    && (filter.ItserviceId == 0 || filter.ItserviceId == x.Id)
                    && (filter.StartTime == 0 || filter.StartTime == x.StartTime)
                    && (filter.Duration == 0 || filter.Duration == x.Duration)
                    && (filter.Priority == 0 || filter.Priority == x.Priority)
                    && (string.IsNullOrEmpty(filter.Mtpd) || filter.Mtpd == x.Mtpd)
                    && (string.IsNullOrEmpty(filter.Rto) || filter.Rto == x.Rto)
                    && (string.IsNullOrEmpty(filter.Rpo) || filter.Rpo == x.Rpo)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmItdrpServicesAttributeDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }



        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmItdrpServicesAttributeDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmItdrpServicesAttributeEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.Update(obj);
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

                var item = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.GetOne(c => c.Id == id && c.IsDeleted == false);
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

                var item = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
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

                var delete = await bcmitdrpServiceManager.BcmItdrpServicesAttributeService.Remove(id);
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
                return Ok(await Result<int>.SuccessAsync(_permissionId));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }

    }

}
