using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{

    public class SysScreenPropertyController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IWFServiceManager wfServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;
        private readonly int _permissionId = 54;


        public SysScreenPropertyController(IMainServiceManager mainServiceManager,
            IWFServiceManager wfServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization,
            ISessionHelper session,
            IApiDDLHelper ddlHelper
            )
        {
            this.mainServiceManager = mainServiceManager;
            this.wfServiceManager = wfServiceManager;
            this.permission = permission;
            this.session = session;
            this.localization = localization;
            this.ddlHelper = ddlHelper;


        }


        [HttpGet("GetSysScreenProperty")]
        public async Task<ActionResult> GetSysScreenProperty(long ScreenId)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                var list = await mainServiceManager.SysScreenService.GetAll(x => x.ParentId == ScreenId && x.ScreenId != ScreenId);

                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetSysScreenProperty SysScreenPropertyController, MESSAGE: {ex.Message}"));
            }

        }


        [HttpGet("GetDDLSysScreen")]
        public async Task<ActionResult> GetDDLSysScreen()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                var list = await mainServiceManager.SysScreenService.GetAll(x => x.Isdel == false);


                return Ok(list);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetSysScreenProperty SysScreenPropertyController, MESSAGE: {ex.Message}"));
            }

        }

        [HttpGet("GetDDLUser")]
        public async Task<ActionResult> GetDDLUser()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));


                var list = await mainServiceManager.SysUserService.GetAll(x => x.Isdel == false);

                return Ok(list);


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetSysScreenProperty SysScreenPropertyController, MESSAGE: {ex.Message}"));
            }

        }


        [HttpGet("ScreenpPermissionProperty")]
        public async Task<ActionResult> ScreenpPermissionProperty(long ScreenId, long userId)
        {

            try
            {
                List<SysScreenPermissionPropertiesVw> items = new List<SysScreenPermissionPropertiesVw>();
                var list = await mainServiceManager.SysScreenPropertyService.GetAll(x => x.IsDeleted == false && x.ScreenId == ScreenId);

                if (list.Succeeded)
                {
                    foreach (var item in list.Data)
                    {

                        var ScreenPermissionProperty = await mainServiceManager.SysScreenPermissionPropertyService.GetByPropertyVw(item.Id, userId);
                        if (ScreenPermissionProperty.Data != null)
                        {
                            //var premission = new SysScreenPermissionPropertiesVw()
                            //{
                            //    Id = ScreenPermissionProperty.Data.Id,
                            //    PropertyId = ScreenPermissionProperty.Data.PropertyId,

                            //    Allow = ScreenPermissionProperty.Data.Allow,
                            //    UserId = userId,
                            //    ScreenId = ScreenId,
                            //    IsDeleted = ScreenPermissionProperty.Data.IsDeleted,
                            //    Value = item.PropertyName,
                            //};
                            items.Add(ScreenPermissionProperty.Data);

                        }
                        else
                        {
                            var premission = new SysScreenPermissionPropertiesVw()
                            {
                                Id = 0,
                                PropertyId = item.Id,
                                UserId = userId,
                                ScreenId = ScreenId,
                                Allow = false,
                                PropertyName = item.PropertyName


                            };
                            items.Add(premission);

                        }

                    }
                    return Ok(await Result<List<SysScreenPermissionPropertiesVw>>.SuccessAsync(items));
                }

                return Ok(await Result.FailAsync($"{list.Status.message}"));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in SysScreenPermissionProperty , MESSAGE: {ex.Message}"));
            }

        }


        [HttpPost("FormScreenpPermissionProperty")]
        public async Task<ActionResult> ScreenpPermissionProperty(List<SysScreenPermissionPropertiesVw> items)
        {
            try
            {
                var item = await mainServiceManager.SysScreenPermissionPropertyService.FormScreenpPermissionProperty(items);

                return Ok(await Result<List<SysScreenPermissionPropertiesVw>>.SuccessAsync(items));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("ScreenpPermission")]
        public async Task<ActionResult> ScreenpPermission(long ScreenId)
        {
            try
            {
                var per = await permission.ScreenAllTPermission(ScreenId);
                return Ok(per);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetScreenpPermission, MESSAGE: {ex.Message}"));
            }
        }
    }
}
