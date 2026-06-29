using Logix.Application.Common;
using Logix.Application.DTOs.PM;
using Logix.Application.DTOs.PM.PmProjects;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.PM;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.PM
{
    public class PMProjectsApiController : BasePMApiController
    {
        private readonly IPMServiceManager pMServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;

        public PMProjectsApiController(IPMServiceManager pMServiceManager, IPermissionHelper permission, ISessionHelper session)
        {
            this.pMServiceManager = pMServiceManager;
            this.permission = permission;
            this.session = session;
        }
   
        [HttpPost("GetAllVM")]
        public async Task<IActionResult> GetAllVM(PmProjectSearchFilterVm filter)
        {
            var chk = await permission.HasPermission(1810, PermissionType.Show);
          
            if (chk ==false )
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {


                var tempVm = await pMServiceManager.PMProjectsService.GetAllQuaryVW(filter);

               // var items = await pMServiceManager.PMProjectsService.GetAllVW(e => e.IsDeleted == false);
             /*   if (tempVm.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(await Result<List<PmProjectsVw>>.SuccessAsync(res.ToList(),items.Status.message));
                }*/
                return Ok(tempVm);
            }
            catch (Exception ex)
            {
                return Ok(await Result<List<PmProjectsVw>>.FailAsync($"======= Exp in Wh whunit : {ex.Message}"));

            }
        }

       [HttpPost("Add")]
        public async Task<IActionResult> Add(PMProjectsAddDto entity)
        {

            var chk = await permission.HasPermission(256, PermissionType.Add);
         
            if (chk == false )
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
              
                var items = await pMServiceManager.PMProjectsService.Add(entity);

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<PMProjectsDto>.FailAsync($"======= Exp in Wh whunit : {ex.Message}"));

            }

        }

/*        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
           
            var chk = await permission.HasPermission(256, PermissionType.Delete);
         
            if (chk == false )
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await pMServiceManager.PMProjectsService.Remove(id);

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<PMProjectsDto>.FailAsync($"======= Exp in Wh whunit delete : {ex.Message}"));
            }

        }   
        */
   
    }


}
