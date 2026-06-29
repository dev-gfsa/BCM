using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class ACCCashonhandUsersApiController : BaseAccApiController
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

        public ACCCashonhandUsersApiController(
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

        [HttpGet("GetUsersPermissionAccCashonhand")]
        public async Task<IActionResult> GetUsersPermissionAccCashonhand(long id)
        {
            var chk = await permission.HasPermission(332, PermissionType.Show);
            if (!chk)
                return Ok(await Result.AccessDenied("AccessDenied"));

            if (id <= 0)
                return Ok(await Result<SysUserDto>.FailAsync(localization.GetMessagesResource("NoIdInUpdate")));

            var accCashOnHandResult = await accServiceManager.AccCashOnHandService.GetAllVW(s => s.Id == id && s.IsDeleted == false);
            if (accCashOnHandResult.Succeeded)
            {
                var usersPermission = accCashOnHandResult.Data.Select(b => b.UsersPermission).FirstOrDefault();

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
        public async Task<IActionResult> Edit(long ID, string UsersPermission)
        {
            var chk = await permission.HasPermission(332, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccCashOnHandDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                var Edit = await accServiceManager.AccCashOnHandService.UpdateUsersPermission(ID, UsersPermission);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccCashOnHandDto>.FailAsync($"======= Exp in Acc Bank  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"


    }
}