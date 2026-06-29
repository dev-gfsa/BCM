using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.MVC.LogixAPIs
{
    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IApiDDLHelper ddlHelper;
        private readonly ISysConfigurationHelper configurationHelper;
      

        public AuthController(IAuthService authService,
            IMainServiceManager mainServiceManager,
            IAccServiceManager accServiceManager,
            IApiDDLHelper ddlHelper,
            ISysConfigurationHelper configurationHelper
         
            )
        {
            this.authService = authService;
            this.mainServiceManager = mainServiceManager;
            this.accServiceManager = accServiceManager;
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

                        var getLang = CultureInfo.CurrentCulture.Name;
                        var currLang = login.Language;
                        //if (getLang.StartsWith("ar"))
                        //{
                        //    currLang = 1;

                        //}
                        //else
                        //{
                        //    currLang = 2;
                        //}



                        var token = authService.GetJWTToken(user, secret, currFinYear, currPeriodId, currLang);
                        var auth = new AuthModel
                        {
                            EmpId = user.EmpId ?? 0,
                            EmpCode = user.EmpCode,
                            FacilityId = user.FacilityId ?? 0,
                            GroupId = int.Parse(res.Data.GroupsId ?? "0"),
                            UserId = user.UserId,
                            Username = user.UserName,
                            UserEmail = user.UserEmail,
                            UserFullName = user.UserFullname,
                            UserFullName2 = user.EmpName,
                            CoreBaseUrl = coreBaseUrl,
                            OldBaseUrl = oldBaseUrl,
                            FinYear = currFinYear,
                            PeriodId = currPeriodId,
                            Language = currLang,
                            Token = token
                        };
                        var getFacilities = await mainServiceManager.SysSystemService.GetFacilities();
                        if (getFacilities.Succeeded)
                        {
                            var facility = getFacilities.Data.Where(f => f.FacilityId == login.FacilityId).FirstOrDefault();
                            if (facility != null)
                            {
                                auth.CompAddress = facility.FacilityAddress;
                                auth.CompLogo = facility.FacilityLogo;
                                auth.CompLogoPrint = facility.LogoPrint;
                                auth.CompPhone = facility.FacilityPhone;
                                auth.CompName = facility.FacilityName;
                                auth.CompName2 = facility.FacilityName2;
                                auth.CompImgFooter = facility.ImgFooter;
                                auth.CompVatNumber = facility.VatNumber;

                            }
                        }
                       
                        // return auth;
                        return Ok(await Result<AuthModel>.SuccessAsync(auth, $""));
                    }
                    
                }

                return Ok(await Result<AuthModel>.FailAsync($"{res.Status.message}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result<AuthModel>.FailAsync($"======= Exp in login: {ex.Message}"));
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
                    var sliders = getSliders.Data.AsEnumerable().Where(s=> DateTime.Now >= DateHelper.StringToDate1(s.StartDate) && DateTime.Now < DateHelper.StringToDate1(s.EndDate));
                    return Ok(await Result<IEnumerable<SysAnnouncementVw>>.SuccessAsync(sliders, ""));
                }
                return Ok(getSliders);
            }
            catch (Exception ex)
            {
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
                var createUser = await configurationHelper.GetById(227,1);
                
                if (systemName != null)
                {
                    
                    return Ok(await Result<object>.SuccessAsync(new
                    {
                        systemNamn = systemName,
                        captchaSHow = captchaSHow,
                        forgetPassword = forgetPassword,
                        createUser = createUser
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
                if(getVersion.Succeeded && getVersion.Data != null)
                {
                    var last = getVersion.Data.OrderByDescending(v => v.Id).Take(1).SingleOrDefault();
                    if(last != null)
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

        [HttpGet("DDLFacilities")]
        public async Task<IActionResult> DDLBranches()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<AccFacilitiesVw, int>(b => b.FlagDelete == false, "FacilityId", "FacilityName",hasDefault: false);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    
    }
}
