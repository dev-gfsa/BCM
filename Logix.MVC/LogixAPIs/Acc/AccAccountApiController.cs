using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Logix.MVC.LogixAPIs.Acc
{

    
    public class AccAccountApiController : BaseAccApiController
    {

        private readonly IAccServiceManager accServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly ISessionHelper _session;
        private readonly IApiDDLHelper ddlHelper;

        public AccAccountApiController(
            IAccServiceManager accServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
             ILocalizationService localization
             , ISysConfigurationHelper configurationHelper
            , ISessionHelper session,
            IApiDDLHelper ddlHelper
            )
        {
            this.accServiceManager = accServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            this.localization = localization;
            this.configurationHelper = configurationHelper;
            this._session = session;
            this.ddlHelper = ddlHelper;
        }
        #region "transactions"


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(357, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccAccountService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.AccAccountId);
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
        public async Task<IActionResult> Search(AccAccountFilterDto filter)
        {
            var chk = await permission.HasPermission(357, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccAccountService.GetAllVW(c => c.FlagDelete == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    if (filter.Code != null)

                    {

                        res = res.Where(s => s.AccAccountCode != null && s.AccAccountCode.CompareTo(filter.Code) >= 0 && s.AccAccountCode != null && s.AccAccountCode.CompareTo(filter.Code2) <= 0);

                    }

                    if (!string.IsNullOrEmpty(filter.AccAccountCode))
                    {
                        res = res.Where(s => s.AccAccountCode != null && s.AccAccountCode.Equals(filter.AccAccountCode));
                    }

                    if (!string.IsNullOrEmpty(filter.AccAccountName))
                    {
                        res = res.Where(s => s.AccAccountName != null && s.AccAccountName.Contains(filter.AccAccountName)|| s.AccAccountName2 != null && s.AccAccountName2.Contains(filter.AccAccountName));
                    }
                    if (filter.IsActive != null)
                    {
                        res = res.Where(s => s.IsActive == filter.IsActive);
                    }
                    if (filter.AccAccountParentId != null && filter.AccAccountParentId > 0)
                    {
                        res = res.Where(s => s.AccAccountParentId.Equals(filter.AccAccountParentId));
                    }
                    if (filter.AccGroupId != null && filter.AccGroupId > 0)
                    {
                        res = res.Where(s => s.AccGroupId.Equals(filter.AccGroupId));
                    }
                   if (!string.IsNullOrEmpty(filter.AccAccountParentCode))
                    {
                      res = res.Where(s => s.AccAccountCodeParent != null && s.AccAccountCodeParent.Contains(filter.AccAccountParentCode));
                    }
                    if (!string.IsNullOrEmpty(filter.AccAccountnameParent))
                    {
                        res = res.Where(s => s.AccAccountNameParent != null && s.AccAccountNameParent.Contains(filter.AccAccountnameParent)|| s.AccAccountNameParent2 != null && s.AccAccountNameParent2.Contains(filter.AccAccountnameParent));
                    }

                    if (filter.AccountLevel != null && filter.AccountLevel > 0)
                    {
                        res = res.Where(s => s.AccountLevel.Equals(filter.AccountLevel));
                    }


                    var final = res.ToList();
                    return Ok(await Result<List<AccAccountsVw>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccAccountsVw>.FailAsync($"======= Exp in Search AccAccountsVw, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("Add")]
        public async Task<IActionResult> Add(AccAccountDto obj)
        {
            var chk = await permission.HasPermission(357, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccAccountAddDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                var items2 = await accServiceManager.AccAccountService.GetById(obj.AccAccountParentId ?? 0);
                var AccGroupId = await accServiceManager.AccAccountService.GetOne(s => s.AccGroupId, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                var AccountLevel = await accServiceManager.AccAccountService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);
              
                if (obj.Numbring == false && string.IsNullOrEmpty(obj.AccAccountCode))
                {

                    return Ok(await Result<AccAccountDto>.FailAsync(localization.GetMessagesResource("Enteraccountnumberfirst")));

                }
                if (!string.IsNullOrEmpty(obj.AccAccountCode) && obj.Numbring == false)
                {
                    var AccAccountCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode == obj.AccAccountCode && s.FacilityId == _session.FacilityId);
                    if (AccAccountCode.Succeeded)
                    {
                        if (AccAccountCode.Data.Count() > 0)
                        {
                            return Ok(await Result<AccAccountDto>.FailAsync(localization.GetMessagesResource("AccountNumberAlready")));

                        }

                    }

                }
                if (AccountLevel.Data != null)
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        return Ok(await Result<AccAccountDto>.FailAsync(localization.GetMessagesResource("levelConfiguration")));

                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {

                        return Ok(await Result<AccAccountDto>.FailAsync(localization.GetMessagesResource("Accountlargerlevel")));

                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {

                        return Ok(await Result<AccAccountDto>.FailAsync(localization.GetMessagesResource("Accountlargerlevel")));
                    }

                    if (obj.IsSub == false)
                    {
                        if (int.Parse(subAccountLevel) != AccountLevel.Data + 1)
                        {
                        
                            return Ok(await Result<AccAccountDto>.FailAsync(localization.GetMessagesResource("subAccountLevel")));

                        }
                    }


                }

                obj.AccGroupId = AccGroupId.Data;
                obj.AccAccountType = 0;
                obj.DeptID = 0;
                obj.FacilityId = _session.FacilityId;
                var AccAccount = await accServiceManager.AccAccountService.GetAll();

                long codeAut = 0;
                if (AccAccount.Succeeded)
                {
                    var filteredItems = AccAccount.Data.Where(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.AccAccountCode) ? Convert.ToInt64(t.AccAccountCode) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                obj.AccAccountCode = code;

                var add = await accServiceManager.AccAccountService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccAccountDto>.FailAsync($"======= Exp in Acc Account  add: {ex.Message}"));
            }
        }
        #endregion "transactions_Add"

        #region "transactions_Update"
        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(AccAccountEditDto obj)
        {
            var chk = await permission.HasPermission(357, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccAccountEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }


                var AccGroupId = await accServiceManager.AccAccountService.GetOne(s => s.AccGroupId, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                var AccountLevel = await accServiceManager.AccAccountService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);

                if (AccountLevel.Data != null)
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        return Ok(await Result<AccAccountEditDto>.FailAsync(localization.GetMessagesResource("levelConfiguration")));

                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {
                       
                        return Ok(await Result<AccAccountEditDto>.FailAsync(localization.GetMessagesResource("Accountlargerlevel")));
                    }


                    if (obj.IsSub == false)
                    {
                        if (int.Parse(subAccountLevel) != AccountLevel.Data + 1)
                        {
                            return Ok(await Result<AccAccountEditDto>.FailAsync(localization.GetMessagesResource("subAccountLevel")));
                        }
                    }


                }
                obj.AccGroupId = AccGroupId.Data;

                obj.FacilityId = _session.FacilityId;
                var Edit = await accServiceManager.AccAccountService.Update(obj);
                if(Edit.Succeeded)
                {
                    return Ok(Edit);
                }
                else
                {
                    return Ok(await Result<AccAccountEditDto>.FailAsync(localization.GetResource1("UpdateError")));


                }

            }
            catch (Exception ex)
            {
                return Ok(await Result<AccAccountEditDto>.FailAsync($"======= Exp in Acc Account edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"

        #region "transactions_Delete"
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(357, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await accServiceManager.AccAccountService.Remove(Id);
                if (add.Succeeded)
                {
                    return Ok(add);
                }
                else
                {
                    return Ok(await Result<AccAccountDto>.FailAsync(localization.GetResource1("DeleteFail")));
                }
              
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccAccountDto>.FailAsync($"======= Exp in Acc Account  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"
        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(357, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccAccountEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccAccountService.GetForUpdate<AccAccountEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<AccAccountEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccAccountEditDto>.FailAsync($"====== Exp in GetByIdForEdit Acc Account, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(357, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AcessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccAccountDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;
                    return Ok(await Result<AccAccountDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccAccountDto>.FailAsync($"====== Exp in GetById Acc Account, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetAccountLevelValue")]
        public async Task<IActionResult> GetAccountLevelValue(long id)
        {
            var data = await accServiceManager.AccAccountService.GetOne(s => s.AccountLevel, x => x.AccAccountId == id);
            var dataTemp = data.Data ?? 0;

            return Ok (await Result<decimal>.SuccessAsync(dataTemp + 1));
        }
        [HttpGet("DDLAccountParentByGroupId")]
        public async Task<IActionResult> DDLAccountParentByGroupId(long Id)
        {
            var lang = _session.Language;

            try
            {
                var list = await ddlHelper.GetAnyLis<AccAccount, int>(d => d.IsDeleted == false && d.AccGroupId== Id && d.IsSub == true && d.FacilityId == _session.FacilityId, "AccAccountId", lang == 1 ? "AccAccountName" : "AccAccountName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion "transactions_GetById"

    }
}
