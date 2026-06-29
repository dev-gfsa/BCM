using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.RPT;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class AccDashboardApiController : BaseAccApiController
    {
        private readonly IAccServiceManager accServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly ISessionHelper session;
        private readonly int _SystemId = 2;

        public AccDashboardApiController(IAccServiceManager accServiceManager, IMainServiceManager mainServiceManager, ISessionHelper session)
        {
            this.accServiceManager = accServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.session = session;
        }
        [HttpGet("GetAccScreens")]
        public async Task<IActionResult> GetAccScreens()
        {
            try
            {
                var getSys = await mainServiceManager.SysSystemService.GetById(_SystemId);
                if (getSys.Succeeded)
                {
                    // var screensList = new List<DashboardScreensVM>();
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
                            parent.SubScreens = subList;
                        }
                    }
                    return Ok(await Result<object>.SuccessAsync(new { system = getSys.Data, screens = parentsList }, ""));
                }

                return Ok(getSys);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAccStatistics")]
        public async Task<IActionResult> GetAccStatistics()
        {
            try
            {
                IEnumerable<AccStatisticsDto> statisticsList = new List<AccStatisticsDto>();
                var getStatistics = await accServiceManager.AccDashboardService.GetStatistics(session.FacilityId, session.FinYear);
                return Ok(getStatistics);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAccReports")]
        public async Task<IActionResult> GetAccReports()
        {
            try
            {
                IEnumerable<RptReportDto> reportsList = new List<RptReportDto>();
                var getReports = await accServiceManager.AccDashboardService.GetReports(_SystemId, session.GroupId.ToString());
                return Ok(getReports);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
