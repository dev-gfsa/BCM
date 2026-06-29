using Autofac.Core;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class AccBankApiController : BaseAccApiController
    {

        private readonly IAccServiceManager accServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper _session;

        public AccBankApiController(
            IAccServiceManager accServiceManager,
              IMainServiceManager mainServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
             ILocalizationService localization
            , ISessionHelper session
            )
        {
            this.accServiceManager = accServiceManager;
            this.mainServiceManager = mainServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            this.localization = localization;
            this._session = session;
        }

    

        #region "transactions"


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(63, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccBankService.GetAllVW(x => x.FlagDelete == false && x.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.BankId);
                    return Ok(items);
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(AccBankFilterDto filter)
        {
            var chk = await permission.HasPermission(63, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccBankService.GetAllVW(c => c.FlagDelete == false && c.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(s => s.BranchId.Equals(filter.BranchId));
                    }
                    if (filter.Bank != null && filter.Bank > 0)
                    {
                        res = res.Where(s => s.Bank.Equals(filter.Bank));
                    }

                    if (!string.IsNullOrEmpty(filter.BankName))
                    {
                        res = res.Where(s => s.BankName != null && s.BankName.Contains(filter.BankName) || s.BankName2 != null && s.BankName2.Contains(filter.BankName));
                    }

                 
                    if (filter.StatusId != null && filter.StatusId > 0)
                    {
                        res = res.Where(s => s.StatusId.Equals(filter.StatusId));
                    }
                    var final = res.ToList();
                    return Ok(await Result<List<AccBankVw>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccBankVw>.FailAsync($"======= Exp in Search AccBankVw, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("Add")]
        public async Task<IActionResult> Add(AccBankDto obj)
        {
            var chk = await permission.HasPermission(63, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccBankDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                obj.FacilityId = _session.FacilityId;
                var add = await accServiceManager.AccBankService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccBankDto>.FailAsync($"======= Exp in Acc Group  add: {ex.Message}"));
            }
        }
        #endregion "transactions_Add"

        #region "transactions_Update"
        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(AccBankEditDto obj)
        {
            var chk = await permission.HasPermission(63, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccBankEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                var Edit = await accServiceManager.AccBankService.Update(obj);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccBankEditDto>.FailAsync($"======= Exp in Acc AccBank  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"

        #region "transactions_Delete"
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(63, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await accServiceManager.AccBankService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccBankDto>.FailAsync($"======= Exp in Acc Bank  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"

        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(63, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccBankEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccBankService.GetForUpdate<AccBankEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<AccBankEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccBankEditDto>.FailAsync($"====== Exp in GetByIdForEdit Acc Bank, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(63, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AcessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccBankDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccBankService.GetOne(s => s.BankId == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;
                    return Ok(await Result<AccBankDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccBankDto>.FailAsync($"====== Exp in GetById Acc Bank, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("GetUsersPermissionACCBank")]
        public async Task<IActionResult> GetUsersPermissionACCBank(long id)
        {
            var chk = await permission.HasPermission(63, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (id <= 0)
                return Ok(await Result<SysUserDto>.FailAsync(localization.GetMessagesResource("NoIdInUpdate")));

            var accBanksResult = await accServiceManager.AccBankService.GetAll(s => s.BankId == id && s.IsDeleted==false);
            if (accBanksResult.Succeeded)
            {
                var usersPermission = accBanksResult.Data.Select(b => b.UsersPermission).FirstOrDefault();

                if (usersPermission != null)
                {
                    var userIds = usersPermission.Split(',');
                    var users = await mainServiceManager.SysUserService
                        .GetAll(x =>x.Isdel==false && userIds.Contains(x.Id.ToString()));
                    return Ok(users);
                }
            }

            return Ok(await Result<SysUserDto>.FailAsync("No users found."));
        }        
        
        
        //public async Task<IActionResult> GetUsersPermissionACCBank(long id)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(63, PermissionType.Show);
        //        if (!chk)
        //        {
        //            return Ok(await Result.AccessDenied("AccessDenied"));
        //        }

        //        if (id <= 0)
        //        {
        //            return Ok(await Result<SysUserDto>.FailAsync(localization.GetMessagesResource("NoIdInUpdate")));
        //        }

        //        string usersPermission = null;
        //        var getItem2 = await accServiceManager.AccBankService.GetAll(s => s.BankId == id && s.IsDeleted==false);

        //        if (getItem2.Succeeded)
        //        {
        //            foreach (var item in getItem2.Data)
        //            {
        //                usersPermission += item.UsersPermission + ",";
        //            }
        //        }

        //        if (usersPermission != null)
        //        {
        //            var usersPermissionAr = usersPermission.Split(',');
        //            var getItem = await mainServiceManager.SysUserService.GetAll(x => x.Isdel==false && usersPermissionAr.Contains(x.Id.ToString()));
        //            return Ok(getItem);

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result<SysUserDto>.FailAsync($"====== Exp in GetById Sys User, MESSAGE: {ex.Message}"));
        //    }

        //    // Add a default return statement if necessary
        //    return Ok(await Result<SysUserDto>.FailAsync("No users found."));
        //}

        #endregion "transactions_GetById"

    }
}