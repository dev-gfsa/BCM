using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCM;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.Main
{

    public class SysNotificationController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IBCMMainServiceManager iBCMMainService;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;
        private readonly int _permissionId = 54;
        public SysNotificationController(IMainServiceManager mainServiceManager, IBCMMainServiceManager bCMMainServiceManager, IPermissionHelper permission, ILocalizationService localization, IApiDDLHelper dDLHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.localization = localization;
            this.ddlHelper = dDLHelper;
            this.iBCMMainService = bCMMainServiceManager;
        }


        [HttpPost("Add")]
        public async Task<ActionResult> add(BcmNotificationAddDto obj)
        {
            var result = await iBCMMainService.BcmNotificationService.Add(obj);
            try
            {
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex);
            }


        }


    }
}
