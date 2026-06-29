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
    //  حالة الموظفين
    public class HREmployeeStatusController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HREmployeeStatusController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
            var chk = await permission.HasPermission(611, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                var items = await hrServiceManager.HrEmployeeService.GetAllVW(e => /*e.IsDeleted == false &&*/ e.Isdel == false && BranchesList.Contains(e.BranchId.ToString()));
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
                        if (filter.StatusId != null && filter.StatusId > 0)
                        {
                            res = res.Where(c => c.StatusId != null && c.StatusId.Equals(filter.StatusId));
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
                        if (filter.FacilityId != null && filter.FacilityId > 0)
                        {
                            res = res.Where(c => c.FacilityId != null && c.FacilityId.Equals(filter.FacilityId));
                        }
                        if (filter.SponsorsId != null && filter.SponsorsId > 0)
                        {
                            res = res.Where(c => c.SponsorsId != null && c.SponsorsId.Equals(filter.SponsorsId));
                        }

                        if (!string.IsNullOrEmpty(filter.PassportNo))
                        {
                            res = res.Where(r => r.PassportNo != null && r.PassportNo.Contains(filter.PassportNo));
                        }
                        if (!string.IsNullOrEmpty(filter.IdNo))
                        {
                            res = res.Where(r => r.IdNo != null && r.IdNo.Contains(filter.IdNo));
                        }
                        if (!string.IsNullOrEmpty(filter.EntryNo))
                        {
                            res = res.Where(r => r.EntryNo != null && r.EntryNo.Contains(filter.EntryNo));
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new EmployeeSubFilterDto
                            {
                                Id = item.Id,
                                BraName = item.BraName,
                                BranchId = item.BranchId,
                                CatName = item.CatName,
                                DepName = item.DepName,
                                DeptId = item.DeptId,
                                DrpjobTypeId = item.JobType,
                                JobType = item.JobType,
                                EmpId = item.EmpId,
                                EmpName = item.EmpName,
                                EmpName2 = item.EmpName2,
                                EmpStatusName = item.StatusName,
                                LocName = item.LocationName,
                                EntryNo = item.EntryNo,
                                FacilityId = item.FacilityId,
                                JobCatagoriesId = item.JobCatagoriesId,
                                IdNo = item.IdNo,
                            };
                            resultList.Add(newRecord);

                        }
                        return Ok(await Result<List<EmployeeSubFilterDto>>.SuccessAsync(resultList, ""));
                    }

                    return Ok(await Result<List<EmployeeSubFilterDto>>.SuccessAsync(resultList));

                }

                return Ok(await Result<HrEmployeeDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpPost("ChanhgeStatus")]
        public async Task<IActionResult> ChanhgeStatus(int StatusId, List<long> employeesId)
        {
            setErrors();
            var chk = await permission.HasPermission(601, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (!employeesId.Any() || StatusId <= 0)
            {
                return Ok(Result.SuccessAsync());
            }

            try
            {
                var getItem = await mainServiceManager.InvestEmployeeService.ChangeEmployeesStatus(StatusId, employeesId);
                if (getItem.Succeeded)
                {
                    return Ok(getItem);
                }
                return Ok(Result<bool>.FailAsync(getItem.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(Result<bool>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

    }
}