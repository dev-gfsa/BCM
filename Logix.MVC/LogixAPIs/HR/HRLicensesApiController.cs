using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    public class HRLicensesApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        public HRLicensesApiController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.localization = localization;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(491, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrLicenseService.GetAll(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(await Result<List<HrLicenseDto>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrLicensesFilterVM filter)
        {
            var chk = await permission.HasPermission(491, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await hrServiceManager.HrLicenseService.GetAllVW(e => e.IsDeleted == false && e.StatusId == 1);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    if (!string.IsNullOrEmpty(filter.LicenseNo))
                    {
                        res = res.Where(c => (c.LicenseNo != null && c.LicenseNo.Contains(filter.LicenseNo)));
                    }
                    if (!string.IsNullOrEmpty(filter.EmpName))
                    {
                        res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)));
                    }
                    if (filter.EmpId >0)
                    {
                        res = res.Where(s => s.EmpId != null && s.EmpId.Equals(filter.EmpId));
                    }
                    if (filter.LicenseType >0)
                    {
                        res = res.Where(s => s.LicenseType != null && s.LicenseType.Equals(filter.LicenseType));
                    }
                    if (!string.IsNullOrEmpty(filter.IssuedDate))
                    {
                        res = res.Where(c => (c.IssuedDate != null && c.IssuedDate.Contains(filter.IssuedDate)));
                    }
                    if (!string.IsNullOrEmpty(filter.ExpiryDate))
                    {
                        res = res.Where(c => (c.ExpiryDate != null && c.ExpiryDate.Contains(filter.ExpiryDate)));
                    }

                    res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    return Ok(await Result<List<HrLicensesVw>>.SuccessAsync(final, ""));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrLicenseDto obj)
        {
            var chk = await permission.HasPermission(491, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            if (obj.EmpId <= 0)
            {
                return Ok(await Result<HrLicenseDto>.FailAsync("Please Enter Correct Employee Number"));

            }
            if (obj.JobCat <= 0)
            {
                return Ok(await Result<HrLicenseDto>.FailAsync("Please Choose Job Category"));

            }
            if (obj.LicenseType <= 0)
            {
                return Ok(await Result<HrLicenseDto>.FailAsync("Please Choose Licence Number"));

            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }

                var addRes = await hrServiceManager.HrLicenseService.Add(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result<HrLicenseDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrLicenseDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id=0)
        {
            setErrors();
            var chk = await permission.HasPermission(491, PermissionType.Edit);
            if (!chk)
            {
                return Ok(Result<HrLicenseEditDto>.FailAsync($"Access Denied"));
            }
            if (Id<=0)
            {
                return Ok(Result<HrLicenseEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
            }

            try
            {
                var getItem = await hrServiceManager.HrLicenseService.GetForUpdate<HrLicenseEditDto>(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    return Ok(getItem);
                }
                return Ok(Result<HrLicenseEditDto>.FailAsync(getItem.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(Result<HrLicenseEditDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrLicenseEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(491, PermissionType.Edit);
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

                var addRes = await hrServiceManager.HrLicenseService.Update(obj);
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
                return Ok(await Result<HrLicenseEditDto>.FailAsync($"{ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(491, PermissionType.Delete);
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
                var del = await hrServiceManager.HrLicenseService.Remove(Id);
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