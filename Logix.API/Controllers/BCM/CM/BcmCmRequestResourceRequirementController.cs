using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.CM
{
   
    public class BcmCmRequestResourceRequirementController : BaseBCMChangeManagementController
    {
        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
    private readonly IPermissionHelper permission;
    private readonly ILocalizationService localization;

    private readonly int _permissionId = 30;
    public BcmCmRequestResourceRequirementController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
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

                var items = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.GetAllVW(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmRequestResourceRequirementFilterDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (obj == null)
                        return Ok(items);

                    var res = items.Data;


                    if (obj.ResourceCategoryId > 0)
                    {
                        res = res.Where(c => c.ResourceCategoryId== obj.ResourceCategoryId);
                    }
                    if (obj.BcmCmRequestsId > 0)
                    {
                        res = res.Where(c => c.BcmCmRequestsId == obj.BcmCmRequestsId);
                    }

                    if (!string.IsNullOrEmpty(obj.Name))
                    {
                        res = res.Where(c => c.Name.Contains(obj.Name));
                    }
                    if (!string.IsNullOrEmpty(obj.Description))
                    {
                        res = res.Where(c => c.Description.Contains(obj.Description));
                    }





                    var final = res.ToList();

                    return Ok(await Result<List<BcmCmRequestResourceRequirementVw>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
            }
        }




        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmRequestResourceRequirementFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmRequestResourceRequirementVw, bool>> filterExpression;

                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                        && (string.IsNullOrEmpty(request.Filter.Description) || u.Description.Contains(request.Filter.Description))
                        && (string.IsNullOrEmpty(request.Filter.Name) || u.Name.Contains(request.Filter.Name))
                        && (request.Filter.BcmCmRequestsId == 0 || u.BcmCmRequestsId == request.Filter.BcmCmRequestsId)
                        && (request.Filter.ResourceCategoryId == 0 || u.ResourceCategoryId == request.Filter.ResourceCategoryId);
                }
                var itemsAll = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.GetAllVW(filterExpression);



                IResult<IEnumerable<BcmCmRequestResourceRequirementVw>> items = new Result<IEnumerable<BcmCmRequestResourceRequirementVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in filter BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
            }
        }




        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmRequestResourceRequirementAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));



                var add = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmRequestResourceRequirementEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var update = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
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

                var item = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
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

                var item = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.GetForUpdate<BcmCmRequestResourceRequirementEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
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

                var delete = await _CMChangeManagemntServiceManager.BcmCmRequestResourceRequirementService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmCmRequestResourceRequirement, MESSAGE: {ex.Message}"));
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
