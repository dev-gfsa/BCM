using Logix.Application.Services.Main;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Common;
using Logix.Application.Interfaces.IServices.Main;

namespace Logix.MVC.LogixAPIs
{

   public class PermissionPostVM {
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
        private readonly IAccServiceManager accServiceManager;

        public PermissionController(
            IAuthService authService,
            IPermissionHelper permission,
            ISysConfigurationHelper configurationHelper,
            IMainServiceManager mainServiceManager,
            ISessionHelper session,
            IAccServiceManager accServiceManager
            )
                
        {
            this.authService = authService;
            this.permission = permission;
            this.configurationHelper = configurationHelper;
            this.mainServiceManager = mainServiceManager;
            this.session = session;
            this.accServiceManager = accServiceManager;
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
                        long currFinYear = 0;
                        var getFinYears = await mainServiceManager.SysSystemService.GetFinancialYears(user.FacilityId ?? 0);
                        if (getFinYears.Succeeded && getFinYears.Data.Any())
                        {
                            currFinYear = getFinYears.Data.Where(n => n.FacilityId == user.FacilityId && n.IsDeleted == false).Last().FinYear;
                        }
                        long currPeriodId = 0;

                        var getPeriodId = await accServiceManager.AccPeriodsService.GetAll();
                        if (getPeriodId.Succeeded)
                        {

                            var Period = getPeriodId.Data.Where(x => x.IsDeleted == false && x.PeriodState == 1 && x.FinYear == currFinYear).FirstOrDefault();
                            if (Period != null)
                            {
                                currPeriodId = Period.PeriodId;

                            }
                        }



                        int currLang = session.GetData<int>("Language");
                        if (currLang == 1)
                        {
                            currLang = 2;
                        }
                        else
                        {
                            currLang = 1;
                        }

                        var token = authService.GetJWTToken(user, secret, currFinYear, currPeriodId, currLang);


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
    }
}
