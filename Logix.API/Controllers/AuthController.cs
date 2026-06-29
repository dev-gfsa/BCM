using Logix.API.Helpers;
using Logix.API.ViewModels;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Globalization;

namespace Logix.API.Controllers
{
    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly IMainServiceManager mainServiceManager;
      
        private readonly IApiDDLHelper ddlHelper;
        private readonly ISysConfigurationHelper configurationHelper;


        public AuthController(IAuthService authService,
            IMainServiceManager mainServiceManager,
          
            IApiDDLHelper ddlHelper,
            ISysConfigurationHelper configurationHelper

            )
        {
            this.authService = authService;
            this.mainServiceManager = mainServiceManager;
          
            this.ddlHelper = ddlHelper;
            this.configurationHelper = configurationHelper;

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AuthModel>.FailAsync($"يجب ادخال البيانات بشكل صحيح"));
                }

                var res = await authService.Login(login);
                if (res.Succeeded)
                {
                    var user = res.Data;
                    //var secret = await configurationHelper.GetValue(265, 1);
                    var secret =  "hdb32wsjmncghtjkmdlket54edw3uizp";
                    var oldBaseUrl = "https://bcmsys.net"; // await configurationHelper.GetValue(266, 1); \\TODO
                    var coreBaseUrl = "https://bcmsys.net"; // await configurationHelper.GetValue(267, 1); \\TODO

                    int groupId = 0;

                    if (!string.IsNullOrEmpty(user.GroupsId))
                    {
                        var hasGroup = int.TryParse(user.GroupsId, out groupId);
                    }



                    if (!string.IsNullOrEmpty(secret))
                    {
                        long currFinYear = 0;
                      
                        long currPeriodId = 0;

                        var getLang = CultureInfo.CurrentCulture.Name;
                        if (login.Language == 1)
                        {
                            CultureInfo.CurrentCulture = new CultureInfo("ar");
                        }
                        else if (login.Language == 2)
                        {
                            CultureInfo.CurrentCulture = new CultureInfo("en");

                        }

                        var currLang = login.Language;
                       
                        var token = authService.GetJWTToken(user, secret, currLang);
                        var auth = new AuthModel
                        {
                            EmpId = user.EmpId ?? 0,
                            EmpCode = user.EmpCode,
                            FacilityId = user.FacilityId ?? 0,
                            GroupId = int.Parse(res.Data.GroupsId ?? "0"),
                            GroupName=user.GroupName,
                            UserId = user.UserId,
                            Username = user.UserName,
                            UserEmail = user.UserEmail,
                            UserFullName = user.UserFullname,
                            UserFullName2 = user.EmpName,
                            CoreBaseUrl = coreBaseUrl,
                            OldBaseUrl = oldBaseUrl,
                            PeriodId = currPeriodId,
                            Language = currLang,
                            Token = token
                        };
                       
                        return Ok(await Result<AuthModel>.SuccessAsync(auth, $""));
                    }

                }

                return Ok(await Result<AuthModel>.FailAsync($"{res.Status.message}"));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Message}", ex.Message);
                return Ok(await Result<AuthModel>.FailAsync("حدث خطأ غير متوقع، يرجى المحاولة لاحقًا."));
               // Log.Error(ex, "An error occurred: {Message}", ex.ToString());
                // return Ok(await Result<AuthModel>.FailAsync($"======= Exp in login: {ex.Message}"));
            }
        }

        [HttpGet("GetLoginSlider")]
        public async Task<IActionResult> GetLoginSlider()
        {
            try
            {
                var getSliders = await mainServiceManager.SysAnnouncementService.GetAllVW(s => s.IsDeleted == false && s.IsActive == true && s.LocationId == 6);
                if (getSliders.Succeeded && getSliders.Data != null)
                {
                    var sliders = getSliders.Data.AsEnumerable().Where(s => DateTime.Now >= DateHelper.StringToDate1(s.StartDate) && DateTime.Now < DateHelper.StringToDate1(s.EndDate));
                    return Ok(await Result<IEnumerable<SysAnnouncementVw>>.SuccessAsync(sliders, ""));
                }
                return Ok(getSliders);
            }
            catch (Exception ex)
            {
                 Log.Error(ex, "{Message}", ex.Message);
                 return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetLoginConfigs")]
        public async Task<IActionResult> GetLoginConfigs()
        {
            try
            {
                var systemName = await configurationHelper.GetById(213, 1);
                var captchaSHow = await configurationHelper.GetById(125, 1);
                var forgetPassword = await configurationHelper.GetById(103, 1);
                var createUser = await configurationHelper.GetById(227, 1);

                if (systemName != null)
                {

                    return Ok(await Result<object>.SuccessAsync(new
                    {
                        systemNamn = systemName,
                        captchaSHow,
                        forgetPassword,
                        createUser
                    }, ""));
                }
                return Ok(await Result<object>.FailAsync("error while getting login configs"));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetVersion")]
        public async Task<IActionResult> GetVersion()
        {
            try
            {
                var version = new List<SysVersionDto>();
                var getVersion = await mainServiceManager.SysVersionService.GetAll();
                if (getVersion.Succeeded && getVersion.Data != null)
                {
                    var last = getVersion.Data.OrderByDescending(v => v.Id).Take(1).SingleOrDefault();
                    if (last != null)
                    {
                        return Ok(await Result<SysVersionDto>.SuccessAsync(last, ""));
                    }
                    return Ok(await Result<SysVersionDto>.FailAsync("No version found"));
                }

                return Ok(getVersion);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpGet("DDLFacilities")]
        //public async Task<IActionResult> DDLBranches()
        //{
        //    try
        //    {
        //        var list = await ddlHelper.GetAnyLis<AccFacilitiesVw, int>(b => b.FlagDelete == false, "FacilityId", "FacilityName", hasDefault: false);
        //        return Ok(list);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}


    }
}
