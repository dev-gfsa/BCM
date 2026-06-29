using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.MTX
{
    public class BcmMtxResourceMatrixItemController : BaseMTXApiController
    {
        private readonly IBCMMTXServiceManager bcmmtxServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 53;


        public BcmMtxResourceMatrixItemController(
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

                var items = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmBiaAssessment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmMtxResourceMatrixItemFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmMtxResourceMatrixItemDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                          && (u.PeopleHeadcount.Contains(request.Filter.PeopleHeadcount) || string.IsNullOrEmpty(request.Filter.PeopleHeadcount))
                          && (u.PremisesPhysicalFacilities.Contains(request.Filter.PremisesPhysicalFacilities) || string.IsNullOrEmpty(request.Filter.PremisesPhysicalFacilities))
                          && (u.PremisesUtilities.Contains(request.Filter.PremisesUtilities) || string.IsNullOrEmpty(request.Filter.PremisesUtilities))
                          && (u.PremisesFurniture.Contains(request.Filter.PremisesFurniture) || string.IsNullOrEmpty(request.Filter.PremisesFurniture))
                          && (u.PremisesOther.Contains(request.Filter.PremisesOther) || string.IsNullOrEmpty(request.Filter.PremisesOther))
                          && (u.Itcomputers.Contains(request.Filter.Itcomputers) || string.IsNullOrEmpty(request.Filter.Itcomputers))
                          && (u.ItnetworkApplications.Contains(request.Filter.ItnetworkApplications) || string.IsNullOrEmpty(request.Filter.ItnetworkApplications))
                          && (u.ItapplicationsInstalled.Contains(request.Filter.ItapplicationsInstalled) || string.IsNullOrEmpty(request.Filter.ItapplicationsInstalled))
                          && (u.TelephonesMobilesTabs.Contains(request.Filter.TelephonesMobilesTabs) || string.IsNullOrEmpty(request.Filter.TelephonesMobilesTabs))
                          && (u.Fax.Contains(request.Filter.Fax) || string.IsNullOrEmpty(request.Filter.Fax))
                          && (u.ItinternetLanConnectivity.Contains(request.Filter.ItinternetLanConnectivity) || string.IsNullOrEmpty(request.Filter.ItinternetLanConnectivity))
                          && (u.Itother.Contains(request.Filter.Itother) || string.IsNullOrEmpty(request.Filter.Itother))
                          && (u.Itperipherals.Contains(request.Filter.Itperipherals) || string.IsNullOrEmpty(request.Filter.Itperipherals))
                          && (u.SafetyResources.Contains(request.Filter.SafetyResources) || string.IsNullOrEmpty(request.Filter.SafetyResources))
                          && (u.VitalInformationrequired.Contains(request.Filter.VitalInformationrequired) || string.IsNullOrEmpty(request.Filter.VitalInformationrequired))
                          && (u.ExternalServices.Contains(request.Filter.ExternalServices) || string.IsNullOrEmpty(request.Filter.ExternalServices))
                          && (u.Transport.Contains(request.Filter.Transport) || string.IsNullOrEmpty(request.Filter.Transport))
                          && (u.Logistic.Contains(request.Filter.Logistic) || string.IsNullOrEmpty(request.Filter.Logistic))
                          && (u.Opex.Contains(request.Filter.Opex) || string.IsNullOrEmpty(request.Filter.Opex))
                          && (u.Capex.Contains(request.Filter.Capex) || string.IsNullOrEmpty(request.Filter.Capex))
                          && (request.Filter.MatrixServiceId == 0 || u.MatrixServiceId == request.Filter.MatrixServiceId);
                }
                var itemsAll = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.GetAll(filterExpression);

                IResult<IEnumerable<BcmMtxResourceMatrixItemDto>> items = new Result<IEnumerable<BcmMtxResourceMatrixItemDto>>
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
        public async Task<ActionResult> Search(BcmMtxResourceMatrixItemFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.GetAll(x =>
                    x.IsDeleted == false
                    && (filter.Id == 0 || filter.Id == x.Id)
                    && (filter.MatrixServiceId == 0 || filter.MatrixServiceId == x.MatrixServiceId)
                   && (string.IsNullOrEmpty(filter.ItapplicationsInstalled) || filter.ItapplicationsInstalled == x.ItapplicationsInstalled)
                   && (string.IsNullOrEmpty(filter.Transport) || filter.Transport == x.Transport)
                   && (string.IsNullOrEmpty(filter.PremisesFurniture) || filter.PremisesFurniture == x.PremisesFurniture)
                   && (string.IsNullOrEmpty(filter.ItnetworkApplications) || filter.ItnetworkApplications == x.ItnetworkApplications)
                   && (string.IsNullOrEmpty(filter.Itother) || filter.Itother == x.Itother)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmMtxResourceMatrixItemDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmMtxResourceMatrixItemDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmMtxResourceMatrixItemEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.Update(obj);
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

                var item = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.GetOne(c => c.Id == id && c.IsDeleted == false);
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

                var item = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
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

                var delete = await bcmmtxServiceManager.BcmMtxResourceMatrixItemService.Remove(id);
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

