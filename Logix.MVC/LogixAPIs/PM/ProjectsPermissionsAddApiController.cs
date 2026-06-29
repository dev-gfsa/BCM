using Logix.Application.Common;
using Logix.Application.DTOs.PM.PmProjectsStaff;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.PM;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.PM.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Linq.Expressions;

namespace Logix.MVC.LogixAPIs.PM
{
    public class PMProjectsPermissionsAddApiController : BasePMApiController
    {
        private readonly IPMServiceManager pMServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;

        public PMProjectsPermissionsAddApiController(IPMServiceManager pMServiceManager, IPermissionHelper permission, ISessionHelper session)
        {
            this.pMServiceManager = pMServiceManager;
            this.permission = permission;
            this.session = session;
        }


        [HttpPost("GetAllVMFilter")]
        public async Task<IActionResult> GetAllVMFilter(ProjectsPermissionsFilter filter)
        {
            var chk = await permission.HasPermission(1810, PermissionType.Show);

            if (chk == false)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var barnchId = session.Branches;

                var beanchIdList = barnchId.Split(',');
                var items = await pMServiceManager.PMProjectsService.GetAllVW(e => e.IsDeleted == false&&e.SystemId==5 && e.IsSubContract==false );

                //&& beanchIdList.Contains(e.BranchId.ToString())


                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);


                    res = res.Where(e=> beanchIdList.Contains(e.BranchId.ToString()));

                    if (!string.IsNullOrEmpty(filter.ProjectManagerCode))
                    {
                        res = res.Where(x => x.EmpId == filter.ProjectManagerCode);
                    }
                    
                    if(!string.IsNullOrEmpty(filter.ProjectManagerName))
                    {
                        res = res.Where(x => x.EmpName == filter.ProjectManagerName);
                    }
                       
                    if( filter.ProjectCodeFrom!=0  && filter.ProjectCodeTo == 0)
                    {
                        res = res.Where(x => x.Code == filter.ProjectCodeFrom  || x.No == filter.ProjectCodeFrom.ToString());
                    }else if(filter.ProjectCodeTo!=0 && filter.ProjectCodeFrom!=0)
                    {
                        res = res.Where(x => x.Code >= filter.ProjectCodeFrom && x.Code <= filter.ProjectCodeTo);
                    }

                    if (!string.IsNullOrEmpty(filter.ProjectName))
                    {
                        res = res.Where(x=> x.Name.Contains(filter.ProjectName) || x.Name2.Contains(filter.ProjectName));
                    }



                    return Ok(await Result<List<PmProjectsVw>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<List<PmProjectsVw>>.FailAsync($"======= Exp in Wh whunit : {ex.Message}"));

            }
        }
                [HttpGet("GetAllVM")]
        public async Task<IActionResult> GetAllVM()
        {
            var chk = await permission.HasPermission(1810, PermissionType.Show);

            if (chk == false)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {

                var items = await pMServiceManager.PMProjectsService.GetAllVW(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(await Result<List<PmProjectsVw>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<List<PmProjectsVw>>.FailAsync($"======= Exp in Wh whunit : {ex.Message}"));

            }
        }

        [HttpGet("GetAllStaffByProject")]
        public async Task<IActionResult> GetAllStaffByProject(long projectId)
        {
            var chk = await permission.HasPermission(1810, PermissionType.Show);
          
            if (chk ==false )
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {

                var items = await pMServiceManager.PMProjectsStaffService.GetAllVW(e => e.ProjectId == projectId&& e.IsDeleted == false); ;
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(await Result<List<PmProjectsStaffVw>>.SuccessAsync(res.ToList(),items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<List<PmProjectsStaffVw>>.FailAsync($"======= Exp in Wh whunit : {ex.Message}"));

            }
        }

        [HttpPost("AddStaff")]
        public async Task<IActionResult> AddStaff(PmProjectsStaffAddDto entity)
        {

            var chk = await permission.HasPermission(1810, PermissionType.Add);
         
            if (chk == false )
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
              
                var items = await pMServiceManager.PMProjectsStaffService.Add(entity);

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<PmProjectsStaffDto>.FailAsync($"======= Exp in Wh whunit : {ex.Message}"));

            }

        }

        [HttpGet("DeleteStaff")]
        public async Task<IActionResult> DeleteStaff(long id)
        {
           
            var chk = await permission.HasPermission(1810, PermissionType.Delete);
         
            if (chk == false )
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await pMServiceManager.PMProjectsStaffService.Remove(id);

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<PmProjectsStaffDto>.FailAsync($"======= Exp in Wh whunit delete : {ex.Message}"));
            }

        }   
        
   
    }


    

}
