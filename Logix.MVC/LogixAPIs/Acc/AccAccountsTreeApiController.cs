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

namespace Logix.MVC.LogixAPIs.Acc
{
    public class AccAccountsTreeApiController : BaseAccApiController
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

        public AccAccountsTreeApiController(
            IAccServiceManager accServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
             ILocalizationService localization
             , ISysConfigurationHelper configurationHelper
            , ISessionHelper session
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
        }
        




        

        #region "AccountsTree"

        [HttpGet("AccountsTree")]

        public async Task<IActionResult> GetAccountsTree()
        {
            int lang = _session.Language;
            var chk = await permission.HasPermission(61, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll(x => x.IsDeleted == false);
            accountVMs = accounts.Data.Select(a => new AccountVM { AccAccountId = a.AccAccountId, AccAccountName = lang == 1 ? a.AccAccountName : a.AccAccountName2 ?? a.AccAccountName, AccAccountParentId = a.AccAccountParentId }).ToList();

            List<AccountVM> mainAccounts = accountVMs
                .Where(a => a.AccAccountParentId == a.AccAccountId || a.AccAccountParentId == null)
                .ToList();

            List<AccountApiNode> accountsWithChildren = new List<AccountApiNode>();
            foreach (var mainAccount in mainAccounts)
            {
                var accountData = new AccountApiNode
                {
                    AccountId = mainAccount.AccAccountId,
                    AccountName = mainAccount.AccAccountName,
                    AccountName2 = mainAccount.AccAccountName2,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                accountData.Children = await GetAccountsWithChildrenRecursive(mainAccount.AccAccountId);

                accountsWithChildren.Add(accountData);
            }

            return Ok(accountsWithChildren);
        }

        private async Task<List<AccountApiNode>> GetAccountsWithChildrenRecursive(long accountId)
        {
            int lang = _session.Language;
            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll(x => x.IsDeleted == false);
            accountVMs = accounts.Data.Select(a => new AccountVM { AccAccountId = a.AccAccountId, AccAccountName = lang == 1 ? a.AccAccountName : a.AccAccountName2 ?? a.AccAccountName, AccAccountParentId = a.AccAccountParentId }).ToList();
            List<AccountVM> childAccounts = accountVMs
                .Where(a => a.AccAccountParentId == accountId && a.AccAccountParentId != a.AccAccountId)
                .ToList();

            List<AccountApiNode> accountNodes = new List<AccountApiNode>();
            foreach (var childAccount in childAccounts)
            {
                var accountNode = new AccountApiNode
                {
                    AccountId = childAccount.AccAccountId,
                    AccountName = childAccount.AccAccountName,
                    AccountName2 = childAccount.AccAccountName2,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                accountNode.Children = await GetAccountsWithChildrenRecursive(childAccount.AccAccountId);

                accountNodes.Add(accountNode);
            }

            return accountNodes;
        }

        #endregion "AccountsTree"

        #region "transactions_GetById"
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(61, PermissionType.Show);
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

        [HttpGet("GetByload")]
        public async Task<IActionResult> GetByload()
        {
            try
            {
                var chk = await permission.HasPermission(61, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }


                var dataTemp = await accServiceManager.AccAccountService.GetAll(x => x.IsDeleted == false);
                var data = dataTemp.Data.OrderBy(S => S.AccAccountId).FirstOrDefault();
                var getItem = await accServiceManager.AccAccountService.GetForUpdate<AccAccountEditDto>(data.AccAccountId);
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
                return Ok(await Result<AccAccountEditDto>.FailAsync($"====== Exp in GetByload Acc Account, MESSAGE: {ex.Message}"));
            }
        }

        #endregion "transactions_GetById"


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
                return Ok(Edit);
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
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccAccountDto>.FailAsync($"======= Exp in Acc Account  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"
    }
}