using Microsoft.AspNetCore.Mvc;
using Logix.MVC.Helpers;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Application.DTOs.HR.EmployeeDto;
namespace Logix.MVC.LogixAPIs.HR
{
    public class HrEmployeeApiController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IFilesHelper filesHelper;
        private readonly ISysConfigurationHelper configHelper;
        private readonly IAccServiceManager accServiceManager;
        public HrEmployeeApiController(IHrServiceManager hrServiceManager,
            IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IFilesHelper filesHelper,
            ISysConfigurationHelper configHelper,
            IAccServiceManager accServiceManager
            )
        {
            this.hrServiceManager = hrServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
            this.filesHelper = filesHelper;
            this.configHelper = configHelper;
            this.accServiceManager = accServiceManager;
        }

        [HttpPost("SearchEmployee")]
        public async Task<IActionResult> GetAllSearch(EmployeeFilterDto filter)
        {
            var chk = await permission.HasPermission(28, PermissionType.Show);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await hrServiceManager.HrEmployeeService.GetAll(e => e.IsDeleted == false && e.IsSub == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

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
                        res = res.Where(r => r.EmpId.Equals(filter.EmpId));
                    }

                    if (!string.IsNullOrEmpty(filter.AccountNo))
                    {
                        res = res.Where(c => c.AccountNo != null && c.AccountNo.Contains(filter.AccountNo));
                    }

                    if (!string.IsNullOrEmpty(filter.Mobile))
                    {
                        res = res.Where(c => c.Mobile != null && c.Mobile.Contains(filter.Mobile));
                    }

                    if (!string.IsNullOrEmpty(filter.IdNo))
                    {
                        res = res.Where(c => c.IdNo != null && c.IdNo.Contains(filter.IdNo));
                    }

                    if (!string.IsNullOrEmpty(filter.Email))
                    {
                        res = res.Where(c => c.Email != null && c.Email.Contains(filter.Email));
                    }

                    if (filter.DeptId != null && filter.DeptId > 0)
                    {
                        res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                    }

                    if (filter.JobType != null && filter.JobType > 0)
                    {
                        res = res.Where(c => c.JobType != null && c.JobType.Equals(filter.JobType));
                    }

                    if (filter.JobCatagoriesId != null && filter.JobCatagoriesId > 0)
                    {
                        res = res.Where(c => c.JobCatagoriesId != null && c.JobCatagoriesId.Equals(filter.JobCatagoriesId));
                    }

                    res = res.OrderBy(e => e.EmpId);
                    var final = res.ToList();
                    return Ok(await Result<List<HrEmployeeDto>>.SuccessAsync(final,""));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetEmployeeById")]
        public async Task<IActionResult> GetEmployeeById(long Id)
        {
            var chk = await permission.HasPermission(28, PermissionType.Show);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var item = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == Id && e.IsDeleted == false && e.IsSub == false);
                if (item.Succeeded)
                {            
                    return Ok(item);
                }

                return Ok(item);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetEmployeeByEmpId")]
        public async Task<IActionResult> GetEmployeeByEmpId(string empId)
        {
            var chk = await permission.HasPermission(28, PermissionType.Show);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var item = await hrServiceManager.HrEmployeeService.GetOne(e => e.EmpId == empId && e.IsDeleted == false && e.IsSub == false);
                if (item.Succeeded)
                {
                    return Ok(item);
                }

                return Ok(item);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(28, PermissionType.Show);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
                
            try
            {
                var items = await hrServiceManager.HrEmployeeService.GetAllVW(e => e.IsDeleted == false && e.IsSub == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();                                       
                    res = res.OrderBy(e => e.EmpId);
                    return Ok(items);
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #region //======================== Edit Employee Apis =====================

        [HttpPost("EditEmployeeMainInfo")]
        public async Task<IActionResult> EditEmployeeMainInfo(EmployeeMainInfoDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeMainInfoDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateMain(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeMainInfoDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeeContactInfo")]
        public async Task<IActionResult> EditEmployeeContactInfo(EmployeeContactInfoDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeContactInfoDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateContact(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeContactInfoDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeeAdditionalProps")]
        public async Task<IActionResult> EditEmployeeAdditionalProps(EmployeeAdditionalPropsDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeAdditionalPropsDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateAdditionalProps(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeAdditionalPropsDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeeContractInfo")]
        public async Task<IActionResult> EditEmployeeContractInfo(EmployeeContractInfoDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeContractInfoDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateContract(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeContractInfoDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeeDependents")]
        public async Task<IActionResult> EditEmployeeDependents(EmployeeDependentsDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeDependentsDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateDependents(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeDependentsDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeeFollowers")]
        public async Task<IActionResult> EditEmployeeFollowers(EmployeeFollowersDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeFollowersDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateFollowers(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeFollowersDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeeJobInfo")]
        public async Task<IActionResult> EditEmployeeJobInfo(EmployeeJobInfoDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeJobInfoDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateJob(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeJobInfoDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }


        [HttpPost("EditEmployeeMedicalInsurance")]
        public async Task<IActionResult> EditEmployeeMedicalInsurance(EmployeeMedicalInsuranceDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeMedicalInsuranceDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateMedicalInsurance(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeMedicalInsuranceDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeePreparing")]
        public async Task<IActionResult> EditEmployeePreparing(EmployeePreparingDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeePreparingDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdatePreparing(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeePreparingDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }


        [HttpPost("EditEmployeeSalaryInfo")]
        public async Task<IActionResult> EditEmployeeSalaryInfo(EmployeeSalaryInfoDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeSalaryInfoDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateSalary(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeSalaryInfoDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }


        [HttpPost("EditEmployeeSocialInsurance")]
        public async Task<IActionResult> EditEmployeeSocialInsurance(EmployeeSocialInsuranceDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeSocialInsuranceDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateSocialInsurance(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeSocialInsuranceDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        [HttpPost("EditEmployeeTravelInfo")]
        public async Task<IActionResult> EditEmployeeTravelInfo(EmployeeTravelInfoDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Edit);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeTravelInfoDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                var edit = await mainServiceManager.InvestEmployeeService.UpdateTravel(obj);
                return Ok(edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeTravelInfoDto>.FailAsync($"======= Exp in Hr Employee edit: {ex.Message}"));
            }
        }

        #endregion



        [HttpPost("AddEmployeeFast")]
        public async Task<IActionResult> FastAdd(EmployeeFastAddDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Add);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<EmployeeFastAddDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                //chek if not auto numbering
                if (obj.AutoNumbering == false && string.IsNullOrEmpty(obj.EmpId))
                {
                    return Ok(await Result<EmployeeFastAddDto>.FailAsync($"ادخل رقم الموظف"));
                }

                var add = await mainServiceManager.InvestEmployeeService.FastAdd(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeFastAddDto>.FailAsync($"======= Exp in Hr Employee fast add: {ex.Message}"));
            }
        }

        [HttpPost("DeleteEmployee")]
        public async Task<IActionResult> DeleteEmployee(long Id)
        {
            var chk = await permission.HasPermission(28, PermissionType.Delete);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await mainServiceManager.InvestEmployeeService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeFastAddDto>.FailAsync($"======= Exp in Hr Employee fast add: {ex.Message}"));
            }
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> Add(InvestEmployeeAddDto obj)
        {
            var chk = await permission.HasPermission(28, PermissionType.Add);
            if (!chk)
            {
                return BadRequest(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<InvestEmployeeDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }

                //chek if not auto numbering
                if (obj.AutoNumbering == false && string.IsNullOrEmpty(obj.EmpId))
                {
                    return Ok(await Result<InvestEmployeeDto>.FailAsync($"ادخل رقم الموظف"));
                }

                var add = await mainServiceManager.InvestEmployeeService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<InvestEmployeeDto>.FailAsync($"======= Exp in Hr Employee fast add: {ex.Message}"));
            }
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDl(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            var groupIds = new List<int>();
            var getGroupIds = await configHelper.GetValue(105, session.FacilityId);
            if (!string.IsNullOrEmpty(getGroupIds))
            {
                foreach (var group in getGroupIds.Split(","))
                {
                    if(int.TryParse(group, out int gid))
                    {
                        groupIds.Add(gid);
                    }
                }
            }

            var ddlJobCategs = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlJobCategs), ddlJobCategs);

            var ddlBank = await listHelper.GetList(24, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlBank), ddlBank);


            var ddlContractType = await listHelper.GetList(15, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlContractType), ddlContractType);

            var ddlGender = await listHelper.GetList(12, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlGender), ddlGender);


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && (d.IsShare == true || d.FacilityId == session.FacilityId)) ?? new List<SysDepartmentDto>();
            var ddlDepartments = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlDepartments), ddlDepartments);


            var locs = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1 && (d.IsShare == true || d.FacilityId == session.FacilityId)) ?? new List<SysDepartmentDto>();
            var ddlLocations = listHelper.GetFromList<long>(locs.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlLocations), ddlLocations);


            var ddlNationality = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlNationality), ddlNationality);

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var ddlBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlBranches), ddlBranches);



            var ddlOthersRequirements = await listHelper.GetList(302, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlOthersRequirements), ddlOthersRequirements);

            var allGroups = await mainServiceManager.SysGroupService.GetAll(g => g.Isdel == false && g.FacilityId == session.FacilityId && groupIds.Contains(g.GroupId ?? 0));
            var groups = allGroups.Data.Where(d => d.Isdel == false);
            var ddlGroups = listHelper.GetFromList<int>(groups.Select(s => new DDListItem<int> { Name = s.GroupName, Value = s.GroupId??0 }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlGroups), ddlGroups);


            var allShifts = await hrServiceManager.HrEmployeeService.GetHrAttShift(g => g.IsDeleted == false);
            var shifts = allShifts.Data.Where(d => d.IsDeleted == false);
            var ddlShifts = listHelper.GetFromList<long>(shifts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlShifts), ddlShifts);

            var allPrograms = await hrServiceManager.HrEmployeeService.GetHrJobProgramVw(g => g.Id > 0);
            var programs = allPrograms.Data.Where(g => g.Id > 0);
            var ddlPrograms = listHelper.GetFromList<long>(programs.Select(s => new DDListItem<long> { Name = s.ProgramName, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlPrograms), ddlPrograms);


            var ddlPaymentTypes = await listHelper.GetList(319, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlPaymentTypes), ddlPaymentTypes);

            var ddlWagesProtection = await listHelper.GetList(320, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlWagesProtection), ddlWagesProtection);

            var ddlMarital = await listHelper.GetList(11, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlMarital), ddlMarital);

            var ddlReligions = await listHelper.GetList(41, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlReligions), ddlReligions);


            var allFacilities = await mainServiceManager.SysSystemService.GetFacilities();
            var facilities = allFacilities.Data.Where(g => g.FlagDelete == false && g.FacilityId == session.FacilityId) ?? new List<AccFacilitiesVw>();
            var ddlFacilities = listHelper.GetFromList<long>(facilities.Select(s => new DDListItem<long> { Name = s.FacilityName, Value = s.FacilityId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlFacilities), ddlFacilities);


            var allJobs = await hrServiceManager.HrEmployeeService.GetHrJobProgramVw(g => g.Id > 0);
            var jobs = allJobs.Data.Where(g => g.Id > 0);
            var ddlJobs = listHelper.GetFromList<long>(jobs.Select(s => new DDListItem<long> { Name = s.ProgramName, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlJobs), ddlJobs);


            var allSalaryGroups= await hrServiceManager.HrEmployeeService.GetHrJobProgramVw(g => g.Id > 0);
            var salaryGroups = allSalaryGroups.Data.Where(g => g.Id > 0);
            var ddlSalaryGroups = listHelper.GetFromList<long>(salaryGroups.Select(s => new DDListItem<long> { Name = s.ProgramName, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlSalaryGroups), ddlSalaryGroups);




            var ddlAttendanceType = await listHelper.GetList(275, hasDefault: hasDefault, defaultText: defaultText); 
            ddlvm.AddList(nameof(ddlAttendanceType), ddlAttendanceType);


            

            // ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> FastAddDDl(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();

            var ddlJobCategs = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlJobCategs), ddlJobCategs);

          
            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var ddlBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddlBranches), ddlBranches);
            // ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        /*[HttpGet("GetAllDDL")]
        public async Task<IActionResult> GetAllDDL()
        {
            var chk = await permission.HasPermission(632, PermissionType.Show);
            if (!chk)
            {
                return BadRequest("AccessDenied");
            }
            // var model = new SearchVM<SysAnnouncementDto, SysAnnouncementVw>(filter, new List<SysAnnouncementVw>());
            var ddl = await GetDDl();
            var ddTypeLists = ddl.AllLists;
            if (ddTypeLists != null)
            {
                // model.ListModel = res.ToList();
                return Ok(ddTypeLists);
            }
            // TempData["error"] = items.Status.message;
            return BadRequest("no data founds");
        }

        [HttpGet("GetFastAddDDL")]
        public async Task<IActionResult> GetFastAddDDL()
        {
            var chk = await permission.HasPermission(632, PermissionType.Show);
            if (!chk)
            {
                return BadRequest("AccessDenied");
            }
            // var model = new SearchVM<SysAnnouncementDto, SysAnnouncementVw>(filter, new List<SysAnnouncementVw>());
            var ddl = await FastAddDDl();
            var ddTypeLists = ddl.AllLists;
            if (ddTypeLists != null)
            {
                // model.ListModel = res.ToList();
                return Ok(ddTypeLists);
            }
            // TempData["error"] = items.Status.message;
            return BadRequest("no data founds");
        }*/
    }
}
