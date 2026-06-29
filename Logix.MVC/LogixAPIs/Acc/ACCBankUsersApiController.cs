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
    
    public class ACCBankUsersApiController : BaseAccApiController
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

        public ACCBankUsersApiController(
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

        [HttpGet("GetUsersPermissionACCBank")]
        public async Task<IActionResult> GetUsersPermissionACCBank(long id)
        {
            var chk = await permission.HasPermission(63, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (id <= 0)
                return Ok(await Result<SysUserDto>.FailAsync(localization.GetMessagesResource("NoIdInUpdate")));

            var accBanksResult = await accServiceManager.AccBankService.GetAll(s => s.BankId == id && s.IsDeleted == false);
            if (accBanksResult.Succeeded)
            {
                var usersPermission = accBanksResult.Data.Select(b => b.UsersPermission).FirstOrDefault();

                if (usersPermission != null)
                {
                    var userIds = usersPermission.Split(',');
                    var users = await mainServiceManager.SysUserService
                        .GetAll(x => x.Isdel == false && userIds.Contains(x.Id.ToString()));
                    return Ok(users);
                }
            }

            return Ok(await Result<SysUserDto>.FailAsync("No users found."));
        }
        #endregion "transactions"

        #region "transactions_Update"
        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(long BankID, string UsersPermission)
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
                    return Ok(await Result<AccBankDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                var Edit = await accServiceManager.AccBankService.UpdateUsersPermission(BankID, UsersPermission);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccBankDto>.FailAsync($"======= Exp in Acc Bank  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"


    }
}