using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers
{

    public class PermissionPostVM
    {
        public int ScreenId { get; set; }
    }

    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly IPermissionHelper permission;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IMainServiceManager mainServiceManager;
        private readonly ISessionHelper session;
       

        public PermissionController(
            IAuthService authService,
            IPermissionHelper permission,
            ISysConfigurationHelper configurationHelper,
            IMainServiceManager mainServiceManager,
            ISessionHelper session
           
            )

        {
            this.authService = authService;
            this.permission = permission;
            this.configurationHelper = configurationHelper;
            this.mainServiceManager = mainServiceManager;
            this.session = session;
            
        }

        [HttpPost("GetAllScreenPermission")]
        public async Task<ActionResult> ScreenAllTPermission(PermissionPostVM entity)
        {
            try
            {

                return Ok(await permission.ScreenAllTPermission(entity.ScreenId));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"{ex.Message}"));
            }
        }

        [HttpPost("ChangeLanguage")]
        public async Task<IActionResult> ChangeLanguage()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<string>.FailAsync($"يجب ادخال البيانات بشكل صحيح"));
                }

                var res = await mainServiceManager.SysUserService.GetOneVW(u => u.UserId == session.UserId && u.Enable == 1 && u.Isdel == false && u.IsAgree == true);

                if (res.Succeeded)
                {
                    var user = res.Data;
                    var secret = await configurationHelper.GetValue(265, 1);
                    var oldBaseUrl = await configurationHelper.GetValue(266, 1);
                    var coreBaseUrl = await configurationHelper.GetValue(267, 1);

                    int groupId = 0;

                    if (!string.IsNullOrEmpty(user.GroupsId))
                    {
                        var hasGroup = int.TryParse(user.GroupsId, out groupId);
                    }



                    if (!string.IsNullOrEmpty(secret))
                    {
                        //long currFinYear = 0;
                        //var getFinYears = await mainServiceManager.SysSystemService.GetFinancialYears(user.FacilityId ?? 0);
                        
                        long currPeriodId = 0;

                        //var getPeriodId = await accServiceManager.AccPeriodsService.GetAll();
                        //if (getPeriodId.Succeeded)
                        //{

                        //    var Period = getPeriodId.Data.Where(x => x.IsDeleted == false && x.PeriodState == 1 && x.FinYear == currFinYear).FirstOrDefault();
                        //    if (Period != null)
                        //    {
                        //        currPeriodId = Period.PeriodId;

                        //    }
                        //}



                        int currLang = session.GetData<int>("Language");
                        if (currLang == 1)
                        {
                            currLang = 2;
                        }
                        else
                        {
                            currLang = 1;
                        }

                        var token = authService.GetJWTToken(user, secret, currLang);


                        return Ok(await Result<string>.SuccessAsync(token, $""));
                    }

                }

                return Ok(await Result<string>.FailAsync($"======= Exp in faild :"));

            }
            catch (Exception ex)
            {
                return Ok(await Result<string>.FailAsync($"======= Exp in login: {ex.Message}"));
            }
        }


        [HttpGet("GetScreenPermissionProperties")]
        public async Task<ActionResult> GetScreenPermissionProperties(long screenId)
        {
            try
            {
                var pr = await permission.GetSysScreenPermissionProperties(screenId);

                return Ok(pr);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll GetScreenPermissionProperties, MESSAGE: {ex.Message}"));
            }

        }
    }
}
