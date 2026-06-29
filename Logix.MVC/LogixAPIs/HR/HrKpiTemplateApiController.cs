using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Logix.MVC.LogixAPIs.HR
{

    // نماذج تقييم الأداء
    public class HrKpiTemplateApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        public HrKpiTemplateApiController(IHrServiceManager hrServiceManager, IDDListHelper listHelper, IMainServiceManager mainServiceManager, ISessionHelper session, IPermissionHelper permission)
        {
            this.mainServiceManager = mainServiceManager;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
        }
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(336, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrKpiTemplateService.GetAllVW(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(items);
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("SearchHrKpiTemplates")]
        public async Task<IActionResult> GetAllSearch(HrKpiTemplatesVw filter)
        {
            var chk = await permission.HasPermission(336, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await hrServiceManager.HrKpiTemplateService.GetAllVW(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }
                    if (filter.TypeId != null && filter.TypeId > 0)
                        res = res.Where(r => r.TypeId != null && r.TypeId.Equals(filter.TypeId));
                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => (c.Name != null && c.Name.Contains(filter.Name)) || (c.Name2 != null && c.Name2.ToLower().Contains(filter.Name.ToLower())));
                    }

                    res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    if(final.Count > 0)
                    return Ok(await Result<List<HrKpiTemplatesVw>>.SuccessAsync(final, ""));
                    return Ok(await Result<List<HrKpiTemplatesVw>>.SuccessAsync(final, "لا توجد بيانات مطابقة للبحث"));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrKpiTemplateDto obj)
        {
            var chk = await permission.HasPermission(336, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
            if (!ModelState.IsValid)
            {
                return Ok(await Result<HrKpiTemplateDto>.FailAsync("Model State Is Not Valid"));
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrKpiTemplateService.Add(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(obj);
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(336, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id.Equals(null))
            {
                return Ok(await Result.FailAsync("No Id In Update"));
            }

            try
            {
                var getItem = await hrServiceManager.HrKpiTemplateService.GetForUpdate<HrKpiTemplateEditDto>(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    return Ok(getItem);
                }
                 return Ok(await Result.FailAsync("No Id In Update"));
            }
            catch (Exception exp)
            {
                return Ok(await Result.FailAsync($"{exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrKpiTemplateEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(336, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrKpiTemplateService.Update(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result.FailAsync(addRes.Status.message));

                }
            }

            catch (Exception ex)
            {
                return Ok($"{await Result.FailAsync(ex.Message)}");
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(336, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var del = await hrServiceManager.HrKpiTemplateService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result.FailAsync("Item deleted successfully"));
                }
                return Ok(await Result.FailAsync(del.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(await Result.FailAsync(exp.Message));
            }
        }
        [HttpGet("GetDDLKpiTemplate")]
        public async Task<IActionResult> GetDDLKpiTemplate()
        {
            int lang = session.Language;
            try
            {
                var list = await listHelper.GetList(513, hasDefault: true, defaultText: "all"); 
                return Ok(await Result<object>.SuccessAsync(list, ""));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetDDLSysGroup")]
        public async Task<IActionResult> GetDDLSysGroup()
        {
            try
            {
                var AllSysGroup = await mainServiceManager.SysGroupService.GetAll(s => s.Isdel == false && s.IsDeleted == false);
                var AllSysGroupList = AllSysGroup.Data.AsEnumerable().Select(e => new { Id = e.GroupId,  Name=e.GroupName });
                 return Ok(await Result<object>.SuccessAsync(AllSysGroupList, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


    }

}