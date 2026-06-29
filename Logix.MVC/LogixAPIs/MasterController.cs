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

namespace Logix.MVC.LogixAPIs
{
    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAuthService authService;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IDDListHelper listHelper;

        public MasterController(
            IMainServiceManager mainServiceManager,
            IAuthService authService,
            ISessionHelper session,
            ILocalizationService localization,
            IDDListHelper listHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.authService = authService;
            this.session = session;
            this.localization = localization;
            this.listHelper = listHelper;
        }


        [HttpGet("GetEmpUsers")]
        public async Task<IActionResult> GetEmpUsers()
        {
            try
            {
                var allUsers = new List<SysUserVw>();
                var getUsers = await authService.GetUsersByEmpId(session.EmpId, session.UserId);
                return Ok(getUsers);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetSysScreens")]
        public async Task<IActionResult> GetSysScreens(int sysId)
        {
            try
            {
                var getSys = await mainServiceManager.SysSystemService.GetById(sysId);
                if (getSys.Succeeded)
                {
                   // var screensList = new List<DashboardScreensVM>();
                    var parentsList = new List<MainListDto>();
                    var getParentsList = await mainServiceManager.SysSystemService.GetMainList(session.UserId, sysId, 13);
                    if (getParentsList.Succeeded)
                    {
                        parentsList = getParentsList.Data.ToList();
                    }

                    foreach (var parent in parentsList)
                    {
                        var subList = new List<SubListDto>();
                        var getSubList = await mainServiceManager.SysSystemService.GetSubList(session.UserId, sysId, 14, (int)parent.SCREEN_ID);
                        if (getSubList.Succeeded)
                        {
                            subList = getSubList.Data.ToList();
                            parent.SubScreens = subList;
                        }
                    }
                    return Ok(await Result<object>.SuccessAsync(new { system=getSys.Data, screens = parentsList }, "")); 
                }

                return Ok(getSys);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetUserNotifications")]
        public async Task<IActionResult> GetUserNotifications()
        {
            try
            {
                var allNotifications = new List<SysNotificationDto>();
                var getNotifs = await mainServiceManager.SysNotificationService.GetAll(n => n.UserId == session.UserId && n.IsRead == false);
                return Ok(getNotifs);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetUserTasks")]
        public async Task<IActionResult> GetUserTasks()
        {
            try
            {
                var allTasks = new List<SysTasksVwDto>();
                var getTasks = await mainServiceManager.SysSystemService.GetTasksByUser(session.UserId);
                return Ok(getTasks);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetFinYears")]
        public async Task<IActionResult> GetFinYears()
        {
            try
            {
                var allFinYear = new List<AccFinancialYear>();
                var getFinYears = await mainServiceManager.SysSystemService.GetFinancialYears(session.FacilityId);
                return Ok(getFinYears);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetHomeSystems")]
        public async Task<IActionResult> GetHomeSystems()
        {
            try
            {
                var systems = await mainServiceManager.SysSystemService.GetAll(s => s.Isdel == false && s.ShowInHome == true);

                return Ok(systems);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetCurrentUser")]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var systems = await authService.GetById(session.UserId);

                return Ok(systems);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GetUserFavorite")]
        public async Task<IActionResult> GetFavorite()
        {
            try
            {
                var favList = new List<SysFavMenuDto>();
                var getFavs = await mainServiceManager.SysFavMenuService.GetAll(s => s.UserId == session.UserId);

                return Ok(getFavs);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SearchScreens")]
        public async Task<IActionResult> SearchScreens(string term)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                var screens = new List<ScreenSearchDto>();
                if (string.IsNullOrEmpty(term))
                {
                    return Ok(screens);
                }

                var getScreens = await mainServiceManager.SysSystemService.SearchScreens(term);
                if (getScreens.Succeeded && getScreens.Data != null)
                {
                    if (getScreens.Data.Count() > 0)
                    {
                        foreach (var item in getScreens.Data)
                        {
                            if (!string.IsNullOrEmpty(item.ScreenUrl))
                            {
                                item.ScreenUrl = item.ScreenUrl.StartsWith("/") ? item.ScreenUrl : item.Folder + "/" + item.ScreenUrl;
                                item.ScreenUrl = $"{session.OldBaseUrl}{item.ScreenUrl}";
                            }
                            if (!item.IsCore)
                            {
                                item.Url = item.ScreenUrl;
                            }

                            item.ScreenName = session.Language == 1 ? item.ScreenName : item.ScreenName2;
                            screens.Add(item);
                        }
                        return Ok(screens);

                    }
                }

                //return Ok("");
                return Ok(screens);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}");
            }
        }

    }
}
