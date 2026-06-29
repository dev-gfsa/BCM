using Microsoft.AspNetCore.Mvc;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Common;
using Logix.Application.Wrapper;
using Logix.Application.DTOs.PM;
using Logix.Application.DTOs.Main;
using Logix.MVC.Helpers;

namespace Logix.MVC.LogixAPIs.PM
{
    public class PMDashboardApiController : BasePMApiController
    {
        private readonly IPMServiceManager ipmServiceManager;
        private readonly IMainServiceManager mainServiceManager;    
        private readonly ISessionHelper session;
        private readonly int _SystemId = 5;
        private readonly IPermissionHelper permission;

        public PMDashboardApiController(
            IPMServiceManager ipmServiceManager,
            ISessionHelper session,
            IMainServiceManager mainServiceManager,
            IPermissionHelper permission
            
            )
        {
            this.ipmServiceManager = ipmServiceManager; 
            this.session = session;
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
        }

        [HttpGet("GetPMScreens")]
        public async Task<IActionResult> GetPMScreens()
        {
            var chk = await permission.HasPermission(603, PermissionType.Show);
            if (!chk)
            {
                return BadRequest("AccessDenied");
            }
            try
            {
                var getSys = await mainServiceManager.SysSystemService.GetById(_SystemId);
                if (getSys.Succeeded)
                {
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

        [HttpGet("GetPMProjects")]
        public async Task<IActionResult> GetPMProjects()
        {
            try
            {
                var getProjects = await ipmServiceManager.PMProjectsService.GetAll();
                if (getProjects.Succeeded)
                {
                   
                    return Ok(await Result<object>.SuccessAsync( getProjects.Data,"kkkkkk",200));
                }

                return Ok(getProjects);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetStatistics")]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var Items = new List<PmStatisticsDto>();
                var AllStatus = await ipmServiceManager.PMProjectStatusVwService.GetAllVW(x => x.Isdel == false);
                if (AllStatus.Succeeded)
                {
                    foreach (var item in AllStatus.Data)
                    {
                        int count = 0;
                        var projects = await ipmServiceManager.PMProjectsService.GetAll(x => x.IsDeleted == false && x.StatusId == item.Id&&x.ParentId==0);
                        count = projects.Data.Count();
                        var PmStatisticsDto = new PmStatisticsDto
                        {
                            Color = item.Color,
                            Icon = item.Icon,
                            StatusId = (int)item.Id,
                            StatusName = item.StatusName,
                            StatusName2 = item.StatusName2,
                            Count = count
                        };
                        Items.Add(PmStatisticsDto);
                    }

                    return Ok(await Result<object>.SuccessAsync(Items, "all projects status", 200));

                }
                return Ok(Items);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }


    }
}
