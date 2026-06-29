using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.RPT;
using Logix.Application.Interfaces.IServices;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class GBDashboardController : Controller
    {
        private readonly IAccServiceManager accServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IGbServiceManager gbServiceManager;
        private readonly ISessionHelper session;
        private readonly int _SystemId =65;

        public GBDashboardController(IAccServiceManager accServiceManager, IMainServiceManager mainServiceManager,IGbServiceManager gbServiceManager, ISessionHelper session)
        {
            this.accServiceManager = accServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.gbServiceManager = gbServiceManager;
            this.session = session;
        }
        public async Task<IActionResult> Index()
        {
            await BindLists();
            return View();
        }

        private async Task BindLists()
        {
            var listBinder = new BindListHelper();
            int lang = session.Language;
            long userId = session.UserId;
            int groupId = session.GroupId;
            long facilityId = session.FacilityId;
            long finYearId = session.FinYear;

            var test = await gbServiceManager.BudgTransactionsService.GetAllVW(x=>x.FlagDelete==false && x.FacilityId==session.FacilityId);
            IEnumerable<GbStatisticsDto> statisticsList = new List<GbStatisticsDto>();
            var getStatistics = await gbServiceManager.GBDashboardService.GetGBStatistics();
           
            
            if (getStatistics.Succeeded)
            {
              
               
                statisticsList = getStatistics.Data;

            }
            listBinder.AddList(nameof(statisticsList), statisticsList);

            IEnumerable<RptReportDto> reportsList = new List<RptReportDto>();
            var getReports = await accServiceManager.AccDashboardService.GetReports(_SystemId, groupId.ToString());
            if (getReports.Succeeded)
            {
                reportsList = getReports.Data;

            }

            listBinder.AddList(nameof(reportsList), reportsList);


            var favList = new List<SysFavMenuDto>();
            var getFavs = await mainServiceManager.SysFavMenuService.GetAll(s => s.UserId == userId);
            if (getFavs.Succeeded)
            {
                favList = getFavs.Data.ToList();
            }
            listBinder.AddList(nameof(favList), favList);



            var currScreens = new List<SysScreenDto>();


            var finalList = new List<ScreenVM>();
            /*var getScreens = await mainServiceManager.SysScreenService.GetAll(s => s.SystemId == _SystemId);
            if (getScreens.Succeeded)
            {
                currScreens = getScreens.Data.ToList();
                var parents = currScreens.Where(s => s.Isdel == false && s.ScreenId == s.ParentId && s.ScreenUrl == "#").ToList();
                foreach (var parent in parents)
                {
                    var chs = currScreens.Where(s => s.Isdel == false && s.ParentId == parent.ParentId && s.ParentId != s.ScreenId).ToList();
                    var vm = new ScreenVM { ParentScreen = parent, Children = chs };
                    finalList.Add(vm);
                }
            }*/

            listBinder.AddList(nameof(finalList), finalList);


            var screensList = new List<DashboardScreensVM>();
            var parentsList = new List<MainListDto>();
            var getParentsList = await mainServiceManager.SysSystemService.GetMainList(session.UserId, _SystemId, 13);
            if (getParentsList.Succeeded)
            {
                parentsList = getParentsList.Data.ToList();
            }

            foreach (var parent in parentsList)
            {
                var subList = new List<SubListDto>();
                var getSubList = await mainServiceManager.SysSystemService.GetSubList(session.UserId, _SystemId, 14, (int)parent.SCREEN_ID);
                if (getSubList.Succeeded)
                {
                    subList = getSubList.Data.ToList();
                }

                var vm = new DashboardScreensVM { ParentScreen = parent, Children = subList };
                screensList.Add(vm);
            }

            listBinder.AddList(nameof(screensList), screensList);

            ViewData["BINDLIST"] = listBinder;
        }
    }
}

