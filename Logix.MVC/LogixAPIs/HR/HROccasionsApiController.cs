using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    public class HROccasionsApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;

        public HROccasionsApiController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, IDDListHelper listHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.listHelper = listHelper;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }

        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrNotificationsSettingFilterDto filter)
        {
            var chk = await permission.HasPermission(1472, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await hrServiceManager.HrNotificationsSettingService.GetAllVW(e => e.IsDeleted == false && e.FacilityId == session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    if (filter.IsActive != null)
                    {
                        res = res.Where(c => c.IsActive != null && c.IsActive.Equals(filter.IsActive));
                    }
                    if (filter.Id > 0)
                    {
                        res = res.Where(c => c.Id.Equals(filter.Id));
                    }
                    if (!string.IsNullOrEmpty(filter.Subject))
                    {
                        res = res.Where(c => (c.Subject != null && c.Subject.Contains(filter.Subject)));
                    }

                    res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    return Ok(await Result<List<HrNotificationsSettingVw>>.SuccessAsync(final, ""));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrNotificationsSettingDto obj)
        {
            var chk = await permission.HasPermission(1472, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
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
                var addRes = await hrServiceManager.HrNotificationsSettingService.Add(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result<HrNotificationsSettingDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrNotificationsSettingDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(1472, PermissionType.Edit);
            if (!chk)
            {
                return Ok(Result<HrNotificationsSettingEditDto>.FailAsync($"Access Denied"));
            }
            if (Id.Equals(null))
            {
                return Ok(Result<HrNotificationsSettingEditDto>.FailAsync($"There is No Id"));
            }

            try
            {
                var getItem = await hrServiceManager.HrNotificationsSettingService.GetForUpdate<HrNotificationsSettingEditDto>(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {


                    return Ok(getItem);
                }
                return Ok(Result<HrNotificationsSettingEditDto>.FailAsync($"No Id InUpdate"));
            }
            catch (Exception exp)
            {
                return Ok(Result<HrNotificationsSettingEditDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrNotificationsSettingEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(1472, PermissionType.Edit);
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
                var addRes = await hrServiceManager.HrNotificationsSettingService.Update(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result.FailAsync($"{addRes.Status.message}"));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrNotificationsSettingEditDto>.FailAsync($"{ex.Message}"));
            }
        }


        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(535, PermissionType.Delete);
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
                var del = await hrServiceManager.HrNotificationsSettingService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result.SuccessAsync("Item deleted successfully"));
                }
                return Ok(await Result.FailAsync($"{del.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result.FailAsync($"{exp.Message}"));
            }
        }

    }
}