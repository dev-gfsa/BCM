using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using AllowanceVM = Logix.Application.DTOs.HR.AllowanceVM;
using DeductionVM = Logix.Application.DTOs.HR.DeductionVM;

namespace Logix.MVC.LogixAPIs.HR
{

    //  تغيير المدير المباشر
    public class HRTransferManagerToManagerController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRTransferManagerToManagerController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        [HttpPost("Search")]
        public async Task<IActionResult> Search(EmployeeSubFilterDto filter)
        {
            List<EmployeeSubFilterDto> resultList = new List<EmployeeSubFilterDto>();        
            var chk = await permission.HasPermission(831, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                var items = await hrServiceManager.HrEmployeeService.GetAllVW(e => e.IsDeleted == false && e.Isdel == false&&e.StatusId==1&& BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();


                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }

                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)) || (c.EmpName2 != null && c.EmpName2.ToLower().Contains(filter.EmpName.ToLower())));
                        }

                        if (!string.IsNullOrEmpty(filter.EmpId))
                        {
                            res = res.Where(r => r.EmpId != null && r.EmpId.Equals(filter.EmpId));
                        }
                        if (filter.JobType != null && filter.JobType > 0)
                        {
                            res = res.Where(c => c.JobType != null && c.JobType.Equals(filter.JobType));
                        }

                        if (filter.JobCatagoriesId != null && filter.JobCatagoriesId > 0)
                        {
                            res = res.Where(c => c.JobCatagoriesId != null && c.JobCatagoriesId.Equals(filter.JobCatagoriesId));
                        }
                        if (filter.ManagerId != null && filter.ManagerId > 0)
                        {
                            res = res.Where(c => c.ManagerId != null && c.ManagerId.Equals(filter.ManagerId));
                        }
                        if (filter.Manager2Id != null && filter.Manager2Id > 0)
                        {
                            res = res.Where(c => c.Manager2Id != null && c.Manager2Id.Equals(filter.Manager2Id));
                        }
                        if (filter.Manager3Id != null && filter.Manager3Id > 0)
                        {
                            res = res.Where(c => c.Manager3Id != null && c.Manager3Id.Equals(filter.Manager3Id));
                        }
                        if (filter.NationalityId != null && filter.NationalityId > 0)
                        {
                            res = res.Where(c => c.NationalityId != null && c.NationalityId.Equals(filter.NationalityId));
                        }
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }
                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                        }
                        if (filter.LocationId != null && filter.LocationId > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location.Equals(filter.LocationId));
                        }
                        foreach (var item in res)
                        {
                            var newRecord = new EmployeeSubFilterDto { 
                            Id=item.Id,
                            EmpName=item.EmpName,
                            Manager2Name=item.Manager2Name,
                            Manager3Name=item.Manager3Name,
                            ManagerName=item.ManagerName,   
                            EmpId=item.EmpId,
                            };
                            resultList.Add(newRecord);

                        }
                        return Ok(await Result<List<EmployeeSubFilterDto>>.SuccessAsync(resultList, ""));
                    }

                 return Ok(await Result<List<EmployeeSubFilterDto>>.SuccessAsync(resultList) );

                }

                return Ok(await Result<HrEmployeeDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpGet("ManagerIdChanged")]
        public async Task<IActionResult> ManagerIdChanged(string EmpId )
        {
            setErrors();
            var chk = await permission.HasPermission(831, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(EmpId))
            {
                return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync("there is no id passed"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.GetOne(i=>i.EmpId==EmpId&&i.Isdel==false);
                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data != null)
                    {
                        var item = new EmpManagerIdChangedVM
                        {
                            EmpId = checkEmpId.Data.EmpId,
                            EmpName = checkEmpId.Data.EmpName,
                        };
                        return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync(item));

                    }
                    else
                    {
                        return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync(localization.GetResource1("EmployeeNotFound")));

                    }
                }
                return Ok(await Result<EmpManagerIdChangedVM>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpManagerIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }


        [HttpPost("AssignManager1")]
        public async Task<IActionResult> AssignManager1(string empId, List<long> employeesId)
        {
            setErrors();
            var chk = await permission.HasPermission(831, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(empId))
            {
                return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync("there is no id passed"));
            }
            if (!employeesId.Any())
            {
                return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync("there is no Employee Selected"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.ChangeEmployeeManager1(empId, employeesId);

                return Ok(checkEmpId);
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpManagerIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpPost("AssignManager2")]
        public async Task<IActionResult> AssignManager2(string empId, List<long> employeesId)
        {
            setErrors();
            var chk = await permission.HasPermission(831, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(empId))
            {
                return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync("there is no id passed"));
            }
            if (!employeesId.Any())
            {
                return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync("there is no Employee Selected"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.ChangeEmployeeManager2(empId, employeesId);

                return Ok(checkEmpId);
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpManagerIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpPost("AssignManager3")]
        public async Task<IActionResult> AssignManager3(string empId, List<long> employeesId)
        {
            setErrors();
            var chk = await permission.HasPermission(831, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(empId))
            {
                return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync("there is no id passed"));
            }
            if (!employeesId.Any())
            {
                return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync("there is no Employee Selected"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.ChangeEmployeeManager3(empId, employeesId);

                return Ok(checkEmpId);
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpManagerIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }

    }
}