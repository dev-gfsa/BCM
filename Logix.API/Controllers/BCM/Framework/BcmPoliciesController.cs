using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Logix.API.Controllers.BCM.Framework
{

    public class BcmPoliciesController : BaseBCMFrameworkApiController //Policy  Policies
    {
        private readonly IBCMFrameworkServiceManager frameworkServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        //private readonly string[] _includes = { nameof(BcmPolicyDto.PolicyType), nameof(BcmPolicyDto.BcmDepartment) , nameof(BcmPolicyDto.BcmLocation) };
        private readonly int _permissionId = 7;

        public BcmPoliciesController(IBCMFrameworkServiceManager frameworkServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.frameworkServiceManager = frameworkServiceManager;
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

                //var items = await frameworkServiceManager.BcmPolicyService.GetAll(c => c.IsDeleted == false, _includes);
                var items = await frameworkServiceManager.BcmPolicyService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmPolicy, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmPolicyFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmPolicyDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                           && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name))
                           //&& (u.Title.Contains(request.Filter.Title) || string.IsNullOrEmpty(request.Filter.Title))
                           && (u.DateCreated.Contains(request.Filter.DateCreated) || string.IsNullOrEmpty(request.Filter.DateCreated))
                           && (u.Version.Contains(request.Filter.Version) || string.IsNullOrEmpty(request.Filter.Version))
                           && (u.DateApproved.Contains(request.Filter.DateApproved) || string.IsNullOrEmpty(request.Filter.DateApproved))
                           && (u.PolicyStatement.Contains(request.Filter.PolicyStatement) || string.IsNullOrEmpty(request.Filter.PolicyStatement))
                           && (u.FinancialYear.Contains(request.Filter.FinancialYear) || string.IsNullOrEmpty(request.Filter.FinancialYear));
                }
                //var itemsAll = await frameworkServiceManager.BcmPolicyService.GetAll(filterExpression, _includes);
                var itemsAll = await frameworkServiceManager.BcmPolicyService.GetAll(filterExpression);
                IResult<IEnumerable<BcmPolicyDto>> items = new Result<IEnumerable<BcmPolicyDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmPolicy, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmPolicyFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await frameworkServiceManager.BcmPolicyService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => c.Name.Contains(filter.Name));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<BcmPolicyDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmPolicy, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmPolicyAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.Name.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("Name is Required", 422));

                //if (obj.DateCreated.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("DateCreated is Required", 422));

                //if (obj.Version.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("Version is Required", 422));

                //if (obj.DateApproved.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("DateApproved is Required", 422));

                //if (obj.PolicyStatement.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("PolicyStatement is Required", 422));

                //if (obj.FinancialYear.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("FinancialYear is Required", 422));
                #endregion

                var add = await frameworkServiceManager.BcmPolicyService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmPolicy, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmPolicyEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                #region Requireds
                if (obj.Name.IsNullOrEmpty())
                    return Ok(await Result.FailAsync("Name is Required", 422));

                //if (obj.DateCreated.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("DateCreated is Required", 422));

                //if (obj.Version.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("Version is Required", 422));

                //if (obj.DateApproved.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("DateApproved is Required", 422));

                //if (obj.PolicyStatement.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("PolicyStatement is Required", 422));

                //if (obj.FinancialYear.IsNullOrEmpty())
                //    return Ok(await Result.FailAsync("FinancialYear is Required", 422));
                #endregion

                var update = await frameworkServiceManager.BcmPolicyService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmPolicy, MESSAGE: {ex.Message}"));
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

                //var item = await frameworkServiceManager.BcmPolicyService.GetOne(c => c.Id == id && c.IsDeleted == false, _includes);
                var item = await frameworkServiceManager.BcmPolicyService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmPolicy, MESSAGE: {ex.Message}"));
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

                var item = await frameworkServiceManager.BcmPolicyService.GetForUpdate<BcmPolicyEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmPolicy, MESSAGE: {ex.Message}"));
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

                var delete = await frameworkServiceManager.BcmPolicyService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmPolicy, MESSAGE: {ex.Message}"));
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
