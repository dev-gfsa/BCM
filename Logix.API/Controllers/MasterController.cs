using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;

using Logix.Domain.Main;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers
{
    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IBCMMainServiceManager bCMMainServiceManager;
        private readonly IAuthService authService;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IDDListHelper listHelper;

        public MasterController(
            IMainServiceManager mainServiceManager,
            IAuthService authService,
            ISessionHelper session,
            ILocalizationService localization,
            IBCMMainServiceManager IBCMMainServiceManager,
            IDDListHelper listHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.authService = authService;
            this.session = session;
            this.localization = localization;
            this.listHelper = listHelper;
            this.bCMMainServiceManager = IBCMMainServiceManager;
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
                    var screens = await mainServiceManager.SysSystemService.GetUserScreens(session.UserId, sysId,session.GroupId);
                    return Ok(await Result<object>.SuccessAsync(new { system = getSys.Data, screens = screens.Data }, ""));
                }
                return Ok(getSys);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("notificationDelete")]
        public async Task<IActionResult> notificationDelete(List<long> Idis)
        {
            try
            {


                var add = await bCMMainServiceManager.BcmNotificationService.ReadAll(Idis);

                return Ok(await Result<object>.SuccessAsync(new { system = add }, ""));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }

        }



        [HttpPost("ReadNotification")]
        public async Task<IActionResult> ReadNotification(long Id)
        {
            try
            {

                var add = await bCMMainServiceManager.BcmNotificationService.Read(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {

                return Ok(ex.Message);

            }
        }
        [HttpGet("GetUserNotifications")]
        public async Task<IActionResult> GetUserNotifications()
        {
            try
            {
                var allNotifications = new List<SysNotificationDto>();
                var getNotifs = await bCMMainServiceManager.BcmNotificationService.GetAll(n => n.ActivityLogId == session.UserId && n.IsRead != true);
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

        //[HttpPost("SearchScreens")]
        //public async Task<IActionResult> SearchScreens(string term)
        //{
        //    try
        //    {
        //        //await Task.Delay(TimeSpan.FromMilliseconds(50));
        //        var screens = new List<ScreenSearchDto>();
        //        if (string.IsNullOrEmpty(term))
        //        {
        //            return Ok(screens);
        //        }

        //        var getScreens = await mainServiceManager.SysSystemService.SearchScreens(term);
        //        if (getScreens.Succeeded && getScreens.Data != null)
        //        {
        //            if (getScreens.Data.Count() > 0)
        //            {
        //                foreach (var item in getScreens.Data)
        //                {
        //                    if (!string.IsNullOrEmpty(item.ScreenUrl))
        //                    {
        //                        item.ScreenUrl = item.ScreenUrl.StartsWith("/") ? item.ScreenUrl : item.Folder + "/" + item.ScreenUrl;
        //                        item.ScreenUrl = $"{item.ScreenUrl}";
        //                    }

        //                    item.ScreenName = session.Language == 1 ? item.ScreenName : item.ScreenName2;
        //                    screens.Add(item);
        //                }
        //                return Ok(screens);

        //            }
        //        }

        //        //return Ok("");
        //        return Ok(screens);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest($"{ex.Message}");
        //    }
        //}

        [HttpPost("SearchScreens")]
        public async Task<IActionResult> SearchScreens([FromBody] SearchRequest request)
        {
            try
            {
                var screens = new List<ScreenSearchDto>();

                if (string.IsNullOrEmpty(request.Term))
                {
                    return Ok(screens);
                }

                var getScreens = await mainServiceManager.SysSystemService.SearchScreens(request.Term);
                if (getScreens.Succeeded && getScreens.Data != null)
                {
                    if (getScreens.Data.Count() > 0)
                    {
                        foreach (var item in getScreens.Data)
                        {
                            if (!string.IsNullOrEmpty(item.ScreenUrl))
                            {
                                item.ScreenUrl = item.ScreenUrl.StartsWith("/") ? item.ScreenUrl : item.Folder + "/" + item.ScreenUrl;
                                item.ScreenUrl = $"{item.ScreenUrl}";
                            }

                            // استخدم اللغة المرسلة بدلاً من `session.Language`
                            item.ScreenName = request.Language == "ar" ? item.ScreenName : item.ScreenName2;
                            screens.Add(item);
                        }
                        return Ok(screens);
                    }
                }

                return Ok(screens);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}");
            }
        }
        public class SearchRequest
        {
            public string? Term { get; set; }
            public string? Language { get; set; } // اللغة التي سيتم استخدامها في البحث
        }

    }
}
