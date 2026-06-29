using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.MTX;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.MTX
{
    public class BcmMtxCommunicationMatrixController : BaseMTXApiController
    {
        private readonly IBCMMTXServiceManager bcmmtxServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 57;


        public BcmMtxCommunicationMatrixController(
           IBCMMTXServiceManager bcmmtxServiceManager,
           IPermissionHelper permission,
           ILocalizationService localization)
        {
            this.bcmmtxServiceManager = bcmmtxServiceManager;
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

                var items = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmMtxCommunicationMatrixFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                Expression<Func<BcmMtxCommunicationMatrixVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Disruption.Contains(request.Filter.Disruption) || string.IsNullOrEmpty(request.Filter.Disruption))
                           && (u.Responsibility.Contains(request.Filter.Responsibility) || string.IsNullOrEmpty(request.Filter.Responsibility))
                           && (u.InterestedParty.Contains(request.Filter.InterestedParty) || string.IsNullOrEmpty(request.Filter.InterestedParty))
                           && (u.Communication.Contains(request.Filter.Communication) || string.IsNullOrEmpty(request.Filter.Communication))
                           && (u.WhenTime.Contains(request.Filter.WhenTime) || string.IsNullOrEmpty(request.Filter.WhenTime))
                           && (u.ModeofCommunication.Contains(request.Filter.ModeofCommunication) || string.IsNullOrEmpty(request.Filter.ModeofCommunication))
                           && (u.PhoneNo.Contains(request.Filter.PhoneNo) || string.IsNullOrEmpty(request.Filter.PhoneNo))
                           && (u.EmailAddress.Contains(request.Filter.EmailAddress) || string.IsNullOrEmpty(request.Filter.EmailAddress))
                           && (request.Filter.ExternalInternal == null || u.ExternalInternal == request.Filter.ExternalInternal)
                           && (request.Filter.TypeofDisruption == null || u.TypeofDisruption == request.Filter.TypeofDisruption);
                }
                var itemsAll = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.GetAllVW(filterExpression);

                IResult<IEnumerable<BcmMtxCommunicationMatrixVw>> items = new Result<IEnumerable<BcmMtxCommunicationMatrixVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmItdrpPlan, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmMtxCommunicationMatrixFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.GetAll(x =>
                    x.IsDeleted == false
                    && (filter.Id == 0 || filter.Id == x.Id)
                    && (filter.TypeofDisruption == 0 || filter.TypeofDisruption == x.TypeofDisruption)
                    && (string.IsNullOrEmpty(filter.Disruption) || filter.Disruption == x.Disruption)
                    && (string.IsNullOrEmpty(filter.Responsibility) || filter.Responsibility == x.Responsibility)
                    && (string.IsNullOrEmpty(filter.InterestedParty) || filter.InterestedParty == x.InterestedParty)
                    && (string.IsNullOrEmpty(filter.Communication) || filter.Communication == x.Communication)
                    && (string.IsNullOrEmpty(filter.WhenTime) || filter.WhenTime == x.WhenTime)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmMtxCommunicationMatrixDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmMtxCommunicationMatrixDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmMtxCommunicationMatrixEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.Update(obj);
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

                var item = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.GetOne(c => c.Id == id && c.IsDeleted == false);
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

                var item = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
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

                var delete = await bcmmtxServiceManager.BcmMtxCommunicationMatrixService.Remove(id);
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

    }

}

