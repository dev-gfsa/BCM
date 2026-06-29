using Logix.API.Helpers;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Wrapper;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Services.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.API.Controllers.BCM.CM
{
   
    public class BcmCmApprovalController : BaseBCMChangeManagementController
    {
        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;

        private readonly int _permissionId = 30;
       public BcmCmApprovalController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
             IPermissionHelper permission,
             ILocalizationService localization)
        {
            this._CMChangeManagemntServiceManager = changeManagemntServiceManager;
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

                var items = await _CMChangeManagemntServiceManager.BcmCmApprovalService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll Approval, MESSAGE: {ex.Message}"));
            }
        }
      

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmApprovalFilterDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await _CMChangeManagemntServiceManager.BcmCmApprovalService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (obj == null)
                        return Ok(items);

                    var res = items.Data;


                    if (obj.EmployeeId>0)
                    {
                        res = res.Where(c => c.EmployeeId==obj.EmployeeId);
                    }
                    if (obj.RequestStatusId > 0)
                    {
                        res = res.Where(c => c.RequestStatusId == obj.RequestStatusId);
                    }

                    if (!string.IsNullOrEmpty(obj.EventDate))
                    {
                        res = res.Where(c => c.EventDate.Contains(obj.EventDate));
                    }
                    if (!string.IsNullOrEmpty(obj.Nots))
                    {
                        res = res.Where(c => c.Nots.Contains(obj.Nots));
                    }





                    var final = res.ToList();

                    return Ok(await Result<List<BcmCmApprovalVw>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search Approval, MESSAGE: {ex.Message}"));
            }
        }




        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmApprovalFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmApprovalVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Nots.Contains(request.Filter.Nots) || string.IsNullOrEmpty(request.Filter.Nots))
                             && (u.EventDate.Contains(request.Filter.EventDate) || string.IsNullOrEmpty(request.Filter.EventDate))
                               && (request.Filter.EmployeeId == 0 || u.EmployeeId == request.Filter.EmployeeId)
                                 && (request.Filter.RequestId == 0 || u.RequestId == request.Filter.RequestId)
                                  && (request.Filter.RequestStatusId == 0 || u.RequestStatusId == request.Filter.RequestStatusId)
                                 ;
                           
                }
                var itemsAll = await _CMChangeManagemntServiceManager.BcmCmApprovalService.GetAllVW(filterExpression);



                IResult<IEnumerable<BcmCmApprovalVw>> items = new Result<IEnumerable<BcmCmApprovalVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in filter Approval, MESSAGE: {ex.Message}"));
            }
        }




        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmApprovalAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));



                var add = await _CMChangeManagemntServiceManager.BcmCmApprovalService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add Approval, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmApprovalEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var update = await _CMChangeManagemntServiceManager.BcmCmApprovalService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmCmApproval, MESSAGE: {ex.Message}"));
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

                var item = await _CMChangeManagemntServiceManager.BcmCmApprovalService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCmApproval, MESSAGE: {ex.Message}"));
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

                var item = await _CMChangeManagemntServiceManager.BcmCmApprovalService.GetForUpdate<BcmCmApprovalEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmCmApproval, MESSAGE: {ex.Message}"));
            }
        }



        [HttpDelete("DELETE")]
        public async Task<IActionResult> DELETE(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await _CMChangeManagemntServiceManager.BcmCmApprovalService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCmApproval, MESSAGE: {ex.Message}"));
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
