using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using AllowanceVM = Logix.Application.DTOs.HR.AllowanceVM;
using DeductionVM = Logix.Application.DTOs.HR.DeductionVM;

namespace Logix.MVC.LogixAPIs.HR
{
    //   الوظائف الاضافية 
    public class HREmployeeSubController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HREmployeeSubController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
            var chk = await permission.HasPermission(763, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                var items = await hrServiceManager.HrEmployeeService.GetAllVW(e => e.IsDeleted == false && e.Isdel == false&&e.IsSub==true&& BranchesList.Contains(e.BranchId.ToString()));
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
                        if (!string.IsNullOrEmpty(filter.EntryNo))
                        {
                            res = res.Where(r => r.EntryNo != null && r.EntryNo.Contains(filter.EntryNo));
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new EmployeeSubFilterDto { 
                            Id=item.Id,
                            BraName=item.BraName,
                            BranchId=item.BranchId,
                            CatName=item.CatName,
                            DepName=item.DepName,
                            DeptId =item.DeptId,
                            DrpjobTypeId=item.JobType,
                            JobType=item.JobType,
                            EmpId=item.EmpId,
                            EmpName=item.EmpName,
                            EmpName2=item.EmpName2,
                            EmpStatusName=item.StatusName,
                            LocName=item.LocationName,
                            EntryNo=item.EntryNo,   
                            FacilityId=item.FacilityId,
                            JobCatagoriesId=item.JobCatagoriesId,
                            
                            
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
        [HttpPost("Add")]
        public async Task<IActionResult> Add(EmployeeSubDto obj)
        {
            var chk = await permission.HasPermission(763, PermissionType.Add);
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
                var addRes = await mainServiceManager.InvestEmployeeService.AddEmployeeSub(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }
                else
                {
                    return Ok(await Result<EmployeeSubDto>.FailAsync(addRes.Status.message));
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeSubDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result<HrEmployeeDto>.FailAsync($"Access Denied"));
            }
            if (Id.Equals(null))
            {
                return Ok(await Result<HrEmployeeDto>.FailAsync($"There is No Id"));
            }
            try
            {
                List<AllowanceVM>? allowance = new List<AllowanceVM>();
                List<DeductionVM>? deduction = new List<DeductionVM>();
                var hrEmployeeDto = new EmployeeSubDto();
                long? ShiftId = 0;

                var getItem = await hrServiceManager.HrEmployeeService.GetOneVW(g=>g.IsDeleted==false&&g.Id==Id);
                if (getItem.Succeeded && getItem.Data!=null)
                { 
                    var getAllowance = await hrServiceManager.HrAllowanceVwService.GetAll(e =>e.EmpId == getItem.Data.Id && e.IsDeleted == false && e.TypeId == 1 && e.FixedOrTemporary == 1&&e.Status==true);
                    var getDeduction = await hrServiceManager.HrDeductionVwService.GetAll(e => e.EmpId== getItem.Data.Id && e.IsDeleted == false && e.TypeId == 2 && e.FixedOrTemporary == 1 && e.Status == true);
                    var gethrAttShiftEmp = await hrServiceManager.HrAttShiftEmployeeService.GetOne(e=>e.EmpId== getItem.Data.Id);
                    if (getAllowance.Data.Any())
                    {
                        foreach (var item in getAllowance.Data)
                        {
                            var newRecord = new AllowanceVM
                            {
                                TypeId = item.AdId,
                                Id = item.Id,
                                AllowanceAmount = item.Amount,
                                AllowanceRate = item.Rate,
                            };
                            allowance.Add(newRecord);
                        }
                    }
                    if (getDeduction.Data.Any())
                    {
                        foreach (var item in getDeduction.Data)
                        {
                            var newRecord = new DeductionVM
                            {
                                TypeId = item.AdId, 
                                Id = item.Id,
                                DeductionAmount = item.Amount,
                                DeductionRate = item.Rate,
                            };
                            deduction.Add(newRecord);
                        }

                    }
                    if(gethrAttShiftEmp.Succeeded&& gethrAttShiftEmp.Data != null)
                    {
                        ShiftId = gethrAttShiftEmp.Data.ShitId;
                    }
                    var empData = new EmployeeSubDto
                    {
                    allowance = allowance,
                    deduction = deduction,
                    EmpId = getItem.Data.EmpId,
                    EmpName = getItem.Data.EmpName,
                    IdNo = getItem.Data.IdNo,
                    BranchId = getItem.Data.BranchId,
                    NationalityId = getItem.Data.NationalityId,
                    Salary = getItem.Data.Salary,
                    SalaryGroupId = getItem.Data.SalaryGroupId,
                    BankId = getItem.Data.BankId,
                    Iban = getItem.Data.Iban,
                    JobCatagoriesId = getItem.Data.JobCatagoriesId,
                    Doappointment = getItem.Data.Doappointment,
                    DeptId = getItem.Data.DeptId,
                    Location = getItem.Data.Location,
                    ManagerId = getItem.Data.ManagerId,
                    DailyWorkingHours = getItem.Data.DailyWorkingHours,
                    ContractData = getItem.Data.ContarctDate,
                    ContractExpiryDate = getItem.Data.ContractExpiryDate,
                    ShitID= ShiftId
                    };

                    return Ok(await Result<EmployeeSubDto>.SuccessAsync(empData));
                }
                return Ok(await Result<EmployeeSubDto>.FailAsync(getItem.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(await Result<HrEmployeeDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(EmployeeSubDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Edit);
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
                var addRes = await mainServiceManager.InvestEmployeeService.UpdateEmployeeSub(obj);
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
                return Ok(await Result<HrCompetenceEditDto>.FailAsync($"{ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id <= 0)
            {
                return Ok(await Result<object>.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
            }

            try
            {
                var del = await mainServiceManager.InvestEmployeeService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result<object>.SuccessAsync("Item deleted successfully"));
                }
                return Ok(await Result<object>.FailAsync($"{del.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpGet("DeleteAllowanceOrDeduction")]
        public async Task<IActionResult> DeleteAllowanceOrDeduction(long id=0)
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var del = await hrServiceManager.HrAllowanceDeductionService.Remove(id);
                    return Ok(del);
                
         
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }
       
        
        
        [HttpPost("AddAllowanceOrDeductionOnEdit")]
        public async Task<IActionResult> AddAllowanceOrDeductionOnEdit(HrAllowanceDeductionExtraVM vM)
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await hrServiceManager.HrAllowanceDeductionService.AddOneEdit(vM);
                return Ok(add);
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }



        [HttpGet("EmpIdChanged")]
        public async Task<IActionResult> EmpIdChanged(string EmpId)
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(EmpId))
            {
                return Ok(await Result<EmpIdChangedVM>.SuccessAsync("there is no id passed"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.GetOne(i => i.EmpId == EmpId && i.Isdel == false);
                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data != null)
                    {
                        var item = new EmpIdChangedVM
                        {
                            EmpId = checkEmpId.Data.EmpId,
                            EmpName = checkEmpId.Data.EmpName,
                            BankId = checkEmpId.Data.BankId,
                            BranchId = checkEmpId.Data.BranchId,
                            Gender = checkEmpId.Data.Gender,
                            Iban = checkEmpId.Data.Iban,
                            IdNo = checkEmpId.Data.IdNo,
                            NationalityId=checkEmpId.Data.NationalityId,    
                            
                        };
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync(item));

                    }
                    else
                    {
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync($"There is No Employee with this Id:  {EmpId}"));

                    }
                }
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpGet("EmpManagerIdChanged")]
        public async Task<IActionResult> EmpManagerIdChanged(string EmpId )
        {
            setErrors();
            var chk = await permission.HasPermission(763, PermissionType.Delete);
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
                        return Ok(await Result<EmpManagerIdChangedVM>.SuccessAsync($"There is No Employee of this Id{EmpId}"));

                    }
                }
                return Ok(await Result<EmpManagerIdChangedVM>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpManagerIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }
    }
}