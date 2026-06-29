using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Logix.Infrastructure.EntityConfigurations.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.API.Controllers.BCM.CM
{
   
    public class BcmCmSkillsRequiredController : BaseBCMChangeManagementController
    {
        private readonly IBCMChangeManagemntServiceManager _CMChangeManagemntServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;

        private readonly int _permissionId = 30;
        public BcmCmSkillsRequiredController(IBCMChangeManagemntServiceManager changeManagemntServiceManager,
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

                var items = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.GetAllVW(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll SkillsRequired, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmCmSkillsRequiredFilterDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (obj == null)
                        return Ok(items);

                    var res = items.Data;


                    if (obj.SkillCategoryId > 0)
                    {
                        res = res.Where(c => c.SkillCategoryId == obj.SkillCategoryId);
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

                    return Ok(await Result<List<BcmCmSkillsRequiredDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SkillsRequired, MESSAGE: {ex.Message}"));
            }
        }




        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmCmSkillsRequiredFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmCmSkillsRequiredVw, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Description.Contains(request.Filter.Description) || string.IsNullOrEmpty(request.Filter.Description))
                             && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                               && (request.Filter.BcmCmRequestsId == 0 || u.BcmCmRequestsId == request.Filter.BcmCmRequestsId)
                                 && (request.Filter.SkillCategoryId == 0 || u.SkillCategoryId == request.Filter.SkillCategoryId);

                }
                var itemsAll = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.GetAllVW(filterExpression);



                IResult<IEnumerable<BcmCmSkillsRequiredVw>> items = new Result<IEnumerable<BcmCmSkillsRequiredVw>>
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
                return Ok(await Result.FailAsync($"====== Exp in filter BcmCmSkillsRequired, MESSAGE: {ex.Message}"));
            }
        }




        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmCmSkillsRequiredAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));



                var add = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SkillsRequired, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmCmSkillsRequiredEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk && true)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var update = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SkillsRequired, MESSAGE: {ex.Message}"));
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

                var item = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById SkillsRequired, MESSAGE: {ex.Message}"));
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

                var item = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.GetForUpdate<BcmCmSkillsRequiredEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SkillsRequired, MESSAGE: {ex.Message}"));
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

                var delete = await _CMChangeManagemntServiceManager.BcmCmSkillsRequiredService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SkillsRequired, MESSAGE: {ex.Message}"));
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
