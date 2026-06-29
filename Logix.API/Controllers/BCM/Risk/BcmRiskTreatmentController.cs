using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Risk;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Risk
{
    public class BcmRiskTreatmentController : BaseRiskApiController
    {
        private readonly IBcmRiskServiceManager bcmRiskServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 13;


        public BcmRiskTreatmentController(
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

                var items = await bcmRiskServiceManager.BcmRiskTreatmentService.GetAllVW(x => x.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmRiskTreatment, MESSAGE: {ex.Message}"));
            }
        }
        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmRiskTreatmentFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                //Expression<Func<BcmRiskTreatment, bool>> filterExpression;
                //if (request.Filter == null)
                //{
                //    filterExpression = u => u.IsDeleted == false;
                //}
                //else
                //{
                //    filterExpression = u => u.IsDeleted == false
                //     && (u.Description.Contains(request.Filter.Description) || string.IsNullOrEmpty(request.Filter.Description))
                //      && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                //     && (request.Filter.Risksid == null || u.Risksid == request.Filter.Risksid)
                //     && (request.Filter.Owner == null || u.Owner == request.Filter.Owner)
                //     && (request.Filter.CurrentState == null || u.CurrentState == request.Filter.CurrentState)
                //     && (request.Filter.Progress == null || u.Progress == request.Filter.Progress)
                //             // الفلترة على الحقول الجديدة
                //     && (request.Filter.ApprovalState == null || u.ApprovalState == request.Filter.ApprovalState)
                //     && (request.Filter.ApprovalDate == null || u.ApprovalDate == request.Filter.ApprovalDate)
                //     && (request.Filter.Approver == null || u.Approver == request.Filter.Approver);

                //}
                var itemsAll = await bcmRiskServiceManager.BcmRiskTreatmentService.GetAllVW(x => x.Risksid == request.Filter.Risksid);

                IResult<IEnumerable<BcmRiskTreatmentVw>> items = new Result<IEnumerable<BcmRiskTreatmentVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmRiskTreatment, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmRiskTreatmentDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await bcmRiskServiceManager.BcmRiskTreatmentService.GetAll(x =>
                    x.IsDeleted == false
                   && (filter.Id == 0 || filter.Id == x.Id)
                       //&& (filter.MatrixServiceId == 0 || filter.MatrixServiceId == x.MatrixServiceId)
                       //&& (filter.ResourceMatrixItemId == 0 || filter.ResourceMatrixItemId == x.ResourceMatrixItemId)
                       //&& (string.IsNullOrEmpty(filter.OtherResources) || filter.OtherResources == x.OtherResources)
                       );
                if (items.Succeeded)
                {

                    var res = items.Data;


                    return Ok(await Result<List<BcmRiskTreatmentDto>>.SuccessAsync(res.ToList()));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmRiskTreatmentDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await bcmRiskServiceManager.BcmRiskTreatmentService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysLookupDataController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmRiskTreatmentEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await bcmRiskServiceManager.BcmRiskTreatmentService.Update(obj);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcmRiskServiceManager.BcmRiskTreatmentService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await bcmRiskServiceManager.BcmRiskTreatmentService.GetOneVW(x => x.Id == id && x.IsDeleted == false);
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
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await bcmRiskServiceManager.BcmRiskTreatmentService.Remove(id);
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


        [HttpGet("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus(long Id, string ApprovalState, CancellationToken cancellationToken)
        {//string.IsNullOrEmpty(status)
            if (Id == 0 || string.IsNullOrEmpty(ApprovalState))
            {
                return BadRequest("Invalid data");
            }

            var result = await bcmRiskServiceManager.BcmRiskTreatmentService.UpdateStatus(Id, ApprovalState, cancellationToken);

            if (result.Succeeded)
            {
                return Ok(result);
            }

            return BadRequest("Invalid data${{result}}");
        }

    }
}
