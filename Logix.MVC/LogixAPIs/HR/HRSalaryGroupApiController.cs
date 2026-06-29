using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace Logix.MVC.LogixAPIs.HR
{
    public class HRSalaryGroupApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IApiDDLHelper ddlHelper;
        private readonly IDDListHelper listHelper;

        public HRSalaryGroupApiController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, IAccServiceManager accServiceManager, IApiDDLHelper ddlHelper, IDDListHelper listHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.accServiceManager = accServiceManager;
            this.hrServiceManager = hrServiceManager;
            this.ddlHelper = ddlHelper;
            this.listHelper = listHelper;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(409, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrSalaryGroupService.GetAll(e => e.IsDeleted == false&&e.FacilityId==session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(await Result<List<HrSalaryGroupDto>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrSalaryGroupDto obj)
        {
            var chk = await permission.HasPermission(409, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrSalaryGroupService.Add(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result<HrSalaryGroupDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrSalaryGroupDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(409, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result<HrSalaryGroupEditDto>.FailAsync($"Access Denied"));
            }
            if (Id.Equals(null))
            {
                return Ok(await Result<HrSalaryGroupEditDto>.FailAsync($"There is No Id"));
            }

            try
            {
                var getItem = await hrServiceManager.HrSalaryGroupService.GetForUpdate<HrSalaryGroupEditDto>(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    if (getItem.Data.IsDeleted == true)
                    {
                        return Ok(await Result<HrSalaryGroupEditDto>.FailAsync($"The Item is not "));

                    }
                    return Ok(getItem);
                }
                return Ok(await Result<HrSalaryGroupEditDto>.FailAsync($"No Id InUpdate"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<HrSalaryGroupEditDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrSalaryGroupEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(409, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrSalaryGroupService.Update(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }
                else
                {
                    return Ok(await Result.FailAsync($"{addRes.Status.message}"));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrSalaryGroupEditDto>.FailAsync($"{ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(409, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var del = await hrServiceManager.HrSalaryGroupService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result.SuccessAsync("Item deleted successfully"));
                }
                return Ok(await Result.FailAsync($"{del.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result.FailAsync($"{exp.Message}"));
            }
        }

        [HttpGet("GetAllSalaryGroupReferences")]
        public async Task<IActionResult> GetAllSalaryGroupReferences(long groupId = 0)
        {
            var chk = await permission.HasPermission(409, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (groupId == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity, there is no id passed"));
            }
            try
            {
                var items = await hrServiceManager.HrSalaryGroupRefranceService.GetAllVW(e => e.IsDeleted == false && e.GroupId== groupId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(await Result<List<HrSalaryGroupRefranceVw>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DeleteSalaryGroupRefrance")]
        public async Task<IActionResult> DeleteSalaryGroupRefrance(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(409, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var del = await hrServiceManager.HrSalaryGroupRefranceService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result.SuccessAsync("Item deleted successfully"));
                }
                return Ok(await Result.FailAsync($"{del.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result.FailAsync($"{exp.Message}"));
            }
        }


        [HttpGet("DDLAccountType")] 
        public async Task<IActionResult> DDLAccountType(long groupId = 0)
        {
            var lang = session.Language;
            var chk = await permission.HasPermission(409, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (groupId == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var getSalaryGroupRefranc = await hrServiceManager.HrSalaryGroupRefranceService.GetAll(e => e.IsDeleted == false && e.GroupId==groupId);
                var SalaryGroupRefrancTypeId= getSalaryGroupRefranc.Data.Select(x => x.ReferenceTypeId).ToList();   
                if (getSalaryGroupRefranc.Succeeded)
                {
                    var getACCReferenceType = await accServiceManager.AccReferenceTypeService.GetAll(r => r.FlagDelete == false&&r.ParentId==8&&r.ParentId!=r.ReferenceTypeId&&!SalaryGroupRefrancTypeId.Contains(r.ReferenceTypeId));
                    var res = getACCReferenceType.Data.AsQueryable();
                    var list = listHelper.GetFromList<long>(getACCReferenceType.Data.Select(s => new DDListItem<long> { Name = lang == 1 ? s.ReferenceTypeName??"" : s.ReferenceTypeName2 ?? "", Value = s.ReferenceTypeId }),hasDefault:false);

                    return Ok(await Result<SelectList>.SuccessAsync(list) );
                }
                return Ok( await Result<HrSalaryGroupRefranceDto>.SuccessAsync(getSalaryGroupRefranc.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLAllSalayGroupAccountsAllowance")] 
        public async Task<IActionResult> DDLAllSalayGroupAccountsAllowance(long groupId = 0)
        {
            var lang = session.Language;
            var chk = await permission.HasPermission(409, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (groupId == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var getSalaryGroupAccounts = await hrServiceManager.HrSalaryGroupAccountService.GetAll(e => e.IsDeleted == false && e.GroupId == groupId&&e.TypeId==1);
                var getSalaryGroupAccountsAdId = getSalaryGroupAccounts.Data.Select(x => x.AdId).ToList();
                if (getSalaryGroupAccounts.Succeeded)
                {
                    var getSysLookUp = await mainServiceManager.SysLookupDataService.GetAll(r => r.Isdel == false && r.CatagoriesId == 20 && r.Code != null && !getSalaryGroupAccountsAdId.Contains((int)r.Code));
                    var res = getSysLookUp.Data.AsQueryable();
                    var list = listHelper.GetFromList<long>(getSysLookUp.Data.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name ?? "" : s.Name2 ?? "", Value = Convert.ToInt32(s.Code) }), hasDefault: false);

                    return Ok(await Result<SelectList>.SuccessAsync(list, "DDL All Allowance"));
                }
                return Ok(await Result<HrSalaryGroupAccountDto>.SuccessAsync(getSalaryGroupAccounts.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        
        [HttpGet("DDLAllSalayGroupAccountsDeduction")] 
        public async Task<IActionResult> DDLAllSalayGroupAccountsDeduction(long groupId = 0)
        {
            var lang = session.Language;
            var chk = await permission.HasPermission(409, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (groupId == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity , there is no id passed"));
            }

            try
            {
                var getSalaryGroupAccounts = await hrServiceManager.HrSalaryGroupAccountService.GetAll(e => e.IsDeleted == false && e.GroupId == groupId&&e.TypeId==2);
                var getSalaryGroupAccountsAdId = getSalaryGroupAccounts.Data.Select(x => x.AdId).ToList();
                if (getSalaryGroupAccounts.Succeeded)
                {
                    var getSysLookUp = await mainServiceManager.SysLookupDataService.GetAll(r => r.Isdel == false && r.CatagoriesId == 21 && r.Code != null && !getSalaryGroupAccountsAdId.Contains((int)r.Code));
                    var res = getSysLookUp.Data.AsQueryable();
                    var list = listHelper.GetFromList<long>(getSysLookUp.Data.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name ?? "" : s.Name2 ?? "", Value = Convert.ToInt32(s.Code) }), hasDefault: false);

                    return Ok(await Result<SelectList>.SuccessAsync(list, "DDL All Deduction"));
                }
                return Ok(await Result<HrSalaryGroupAccountDto>.SuccessAsync(getSalaryGroupAccounts.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        // this funnction to remove both deduction and allowance
        [HttpGet("DeleteSalaryGroupAccount")]
        public async Task<IActionResult> DeleteSalaryGroupAccountAllowance(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(409, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var del = await hrServiceManager.HrSalaryGroupAccountService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result.SuccessAsync("Item deleted successfully"));
                }
                return Ok(await Result.FailAsync($"{del.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result.FailAsync($"{exp.Message}"));
            }
        }
        
        [HttpPost("AddSalaryGroupAccounts")]
        public async Task<IActionResult> AddSalaryGroupAccounts(HrSalaryGroupAccountDto obj)
        {
            var chk = await permission.HasPermission(409, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrSalaryGroupAccountService.Add(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result<HrSalaryGroupAccountDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrSalaryGroupAccountDto>.FailAsync(ex.Message));
            }
        }
        //display all deduction
        [HttpGet("GetAllDeductionForGroup")]
        public async Task<IActionResult> GetAllDeductionForGroup(long groupId = 0)
        {
            var chk = await permission.HasPermission(409, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (groupId == 0)
            {
                return Ok(await Result.FailAsync("there is no groupId passed"));
            }

            try
            {
                var items = await hrServiceManager.HrSalaryGroupDeductionVwService.GetAllVW(e => e.IsDeleted == false &&e.GroupId==groupId&&e.TypeId==2 );
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    
                    return Ok(await Result<List<HrSalaryGroupDeductionVw>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        //display all allowances
        [HttpGet("GetAllAllowancesForGroup")]
        public async Task<IActionResult> GetAllAllowancesForGroup(long groupId = 0)
        {
            var chk = await permission.HasPermission(409, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (groupId == 0)
            {
                return Ok(await Result.FailAsync("there is no groupId passed"));
            }

            try
            {
                var items = await hrServiceManager.HrSalaryGroupAllowanceVwService.GetAllVW(e => e.IsDeleted == false && e.GroupId == groupId && e.TypeId == 1);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    return Ok(await Result<List<HrSalaryGroupAllowanceVw>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

    }
}