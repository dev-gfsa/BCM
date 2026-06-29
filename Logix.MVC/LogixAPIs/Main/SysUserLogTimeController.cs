using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.MVC.LogixAPIs.Main
{
    public class SysUserLogTimeController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public SysUserLogTimeController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IFilesHelper filesHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
        }

        //عداد الدخول
        [HttpPost("LoginCounter")]
        public async Task<ActionResult> LoginCounter(SysUserLogTimeSearchVm filter)
        {
            try
            {
                var chk = await permission.HasPermission(101, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysUserLogTimeService.GetAllVW();
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    if (filter.UserTypeId > 0)
                        res = res.Where(u => u.UserTypeId > 0 && u.UserTypeId == filter.UserTypeId);

                    if (!string.IsNullOrEmpty(filter.LoginTime))
                        res = res.Where(u => u.LoginTime != null && u.LoginTime >= DateTime.ParseExact(filter.LoginTime, "yyyy/MM/dd", CultureInfo.InvariantCulture));

                    if (!string.IsNullOrEmpty(filter.LogoutTime))
                        res = res.Where(u => u.LoginTime != null && u.LoginTime <= DateTime.ParseExact(filter.LogoutTime, "yyyy/MM/dd", CultureInfo.InvariantCulture));

                    var x = res.GroupBy(l => l.UserFullname).Select(g => new
                    {
                        USER_FULLNAME = g.Key,
                        Num_of_entries = g.Count()
                    }).ToList();

                    List<SysUserLogTimeVm> results = new List<SysUserLogTimeVm>();
                    foreach (var item in x)
                    {
                        SysUserLogTimeVm result = new SysUserLogTimeVm()
                        {
                            UserFullName = item.USER_FULLNAME,
                            NumOfEntries = item.Num_of_entries
                        };
                        results.Add(result);
                    }
                    return Ok(await Result<List<SysUserLogTimeVm>>.SuccessAsync(results));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in LoginCounter SysUserLogTimeController, MESSAGE: {ex.Message}"));
            }
        }

        //المتواجدون حاليا
        [HttpPost("CurrentUsers")]

        public async Task<IActionResult> CurrentUsers(SysUserLogTimeVw filter)
        {
            try
            {
                var chk = await permission.HasPermission(92, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysUserLogTimeService.GetAllVW(u => u.Offline == false);
                if (items.Succeeded)
                {
                    var res = items.Data.DistinctBy(u => u.UserFullname).AsQueryable();

                    if (filter.UserTypeId > 0)
                        res = res.Where(u => u.UserTypeId == filter.UserTypeId);

                    var final = res.ToList();
                    return Ok(await Result<List<SysUserLogTimeVw>>.SuccessAsync(final));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in CurrentUsers SysUserLogTimeController, MESSAGE: {ex.Message}"));
            }
        }

        //العمليات التي تمت على النظام
        [HttpPost("GetAllActivityByTransaction")]
        public async Task<ActionResult> GetAllActivityByTransaction(SysActivityLogFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(1100, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysActivityLogService.GetAllVW(a => a.ActivityTypeId > 0);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    if (!string.IsNullOrEmpty(filter.ActivityDateFrom))
                        res = res.Where(a => a.ActivityDate != null && a.ActivityDate.Value.Date >= DateHelper.StringDashToDate(filter.ActivityDateFrom));

                    if (!string.IsNullOrEmpty(filter.ActivityDateTo))
                        res = res.Where(a => a.ActivityDate != null && a.ActivityDate.Value.Date <= DateHelper.StringDashToDate(filter.ActivityDateTo));

                    if (filter.ActivityTypeId > 0)
                        res = res.Where(a => a.ActivityTypeId == filter.ActivityTypeId);

                    if (filter.ScreenId > 0)
                        res = res.Where(a => a.ScreenId == filter.ScreenId);

                    if (filter.TablePrimarykey > 0)
                        res = res.Where(a => a.TablePrimarykey == filter.TablePrimarykey);

                    if (!string.IsNullOrEmpty(filter.UserId))
                        res = res.Where(a => !string.IsNullOrEmpty(a.UserId) && a.UserId.Equals(filter.UserId));

                    if (!string.IsNullOrEmpty(filter.UserFullname))
                        res = res.Where(a => !string.IsNullOrEmpty(a.UserFullname) && a.UserFullname.Contains(filter.UserFullname));

                    var groupRes = res.GroupBy(l => new { l.ScreenName, l.ScreenName2 }).Select(g => new
                    {
                        ScreenName = g.Key.ScreenName,
                        ScreenName2 = g.Key.ScreenName2,
                        TranscationCount = g.Count()
                    }).ToList();

                    List<SysActivityLogVM> results = new List<SysActivityLogVM>();
                    foreach (var item in groupRes)
                    {
                        SysActivityLogVM result = new SysActivityLogVM()
                        {
                            ScreenName = item.ScreenName,
                            ScreenName2 = item.ScreenName2,
                            TranscationCount = item.TranscationCount
                        };
                        results.Add(result);
                    }

                    return Ok(await Result<List<SysActivityLogVM>>.SuccessAsync(results));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAllActivityByTransaction SysUserLogTimeController, MESSAGE: {ex.Message}"));
            }
        }
    }
}
