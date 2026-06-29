using Microsoft.AspNetCore.Mvc;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;

using Logix.Application.Interfaces.IServices;

using Logix.MVC.Helpers;
using Logix.Application.DTOs.HR;
using Logix.Application.Wrapper;
using Logix.Application.DTOs.Main;
using Logix.Domain.ACC;

namespace Logix.MVC.LogixAPIs.Main
{
    //[Route("api/[controller]")]
    // [ApiController]
    public class PopupApiController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPMServiceManager pmServiceManager;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        public PopupApiController(
            IMainServiceManager mainServiceManager,
            IHrServiceManager hrServiceManager,
            IAccServiceManager accServiceManager,
            IPMServiceManager pmServiceManager,
            ISessionHelper session,
            ILocalizationService localization

            )
        {
            this.mainServiceManager = mainServiceManager;
            this.hrServiceManager = hrServiceManager;
            this.accServiceManager = accServiceManager;
            this.pmServiceManager = pmServiceManager;
            this.session = session;
            this.localization = localization;
        }

        [HttpGet("GetProjectNameByCode")]
        public async Task<IActionResult> GetProjectNameByCode(long code)
        {
            try
            {
                if (code<=0)
                {
                    return Ok(await Result<string>.FailAsync(localization.GetResource1("ErrorOccurredDuring")));
                }
                var getProject = await pmServiceManager.PMProjectsService.GetOne(a => a.Code == code);
                if (getProject.Succeeded && getProject.Data != null)
                {
                    var ProjectName = "";
                    if (session.Language== 2)
                    {
                        ProjectName = getProject.Data.Name2 ?? getProject.Data.Name ?? "";
                    }
                    else
                    {
                        ProjectName = getProject.Data.Name ?? getProject.Data.Name2 ?? "";
                    }

                    return Ok(await Result<string>.SuccessAsync(ProjectName, ""));
                }

                return Ok(getProject);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }



        [HttpGet("GetAccountNameByCode")]
        public async Task<IActionResult> GetAccountNameById(string code, int lang = 1)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                {
                    return Ok(await Result<object>.FailAsync($"Code is null or empty!"));
                }
                var getAcc = await accServiceManager.AccAccountService.GetOne(a => a.AccAccountCode == code);
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    var accName = "";
                    if (lang == 2)
                    {
                        accName = getAcc.Data.AccAccountName2 ?? getAcc.Data.AccAccountName ?? "";
                    }
                    else
                    {
                        accName = getAcc.Data.AccAccountName ?? getAcc.Data.AccAccountName2 ?? "";
                    }

                    return Ok(await Result<string>.SuccessAsync(accName, ""));
                }

                return Ok(getAcc);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }
        }

        [HttpPost("GetAccountsPopUp")]
        public async Task<IActionResult> GetAccountsPopUp(AccAccountFilterDto filter)
        {
            var list = new List<AccAccountDto>();

            if (filter != null)
            {
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.AccAccountCode))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.StartsWith(filter.AccAccountCode)).ToList();
                }

                return Ok(await Result<List<AccAccountDto>>.SuccessAsync(list));
            }
            else
            {
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return Ok(await Result<List<AccAccountDto>>.SuccessAsync(accounts.Data.Where(a => a.IsDeleted == false).ToList()));

                }

            }

            return Ok(await Result.SuccessAsync("no account founds"));

        }

        [HttpPost("GetEmployeesPopUp")]
        public async Task<IActionResult> GetEmployeesPopUp(EmployeeFilterDto filter)
        {
            try
            {
                if (filter != null)
                {
                    var list = new List<HrEmployeeDto>();
                    var screens = await hrServiceManager.HrEmployeeService.GetAll();
                    if (screens.Succeeded && screens.Data != null)
                    {
                        list.AddRange(screens.Data);
                    }

                    if (!string.IsNullOrEmpty(filter.EmpName))
                    {
                        list = list.Where(e => e.EmpName != null && e.EmpName.ToLower().Contains(filter.EmpName.ToLower())).ToList();
                    }

                    if (filter.DeptId != null && filter.DeptId > 0)
                    {
                        list = list.Where(e => e.DeptId == filter.DeptId).ToList();
                    }
                    return Ok(await Result<object>.SuccessAsync(list.Select(s => new { Id = s.Id, EmpId = s.EmpId, EmpName = s.EmpName, EmpName2 = s.EmpName2 }), ""));
                }
                else
                {
                    var screens = await hrServiceManager.HrEmployeeService.GetAll(e => e.Isdel == false && e.IsDeleted == false);
                    if (screens.Succeeded && screens.Data != null)
                    {
                        return Ok(await Result<object>.SuccessAsync(screens.Data.Select(s => new { Id = s.Id, EmpId = s.EmpId, EmpName = s.EmpName, EmpName2 = s.EmpName2 }), ""));
                    }
                    return Ok(screens);
                }
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"EXP, Message: {exp.Message}"));
            }



        }

        [HttpPost("GetEmployeeAllDataPopUp")]
        public async Task<IActionResult> GetEmployeeAllDataPopUp(EmployeeFilterDto filter)
        {
            var list = new List<HrEmployeeDto>();

            try
            {
                var empData = await hrServiceManager.HrEmployeeService.GetAll(e => e.Isdel == false && e.IsDeleted == false);
                if (empData.Succeeded)
                {
                    if (empData.Data != null)
                    {
                        list.AddRange(empData.Data);
                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            list = list.Where(e => e.EmpName != null && e.EmpName.ToLower().Contains(filter.EmpName.ToLower())).ToList();
                        }
                        if (!string.IsNullOrEmpty(filter.EmpId))
                        {
                            list = list.Where(e => e.EmpId != null && e.EmpId==filter.EmpId).ToList();
                        }

                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            list = list.Where(e => e.DeptId == filter.DeptId).ToList();
                        }
                        if(list.Any())
                        return Ok(await Result<List<HrEmployeeDto>>.SuccessAsync(list));
                        return Ok(await Result<List<HrEmployeeDto>>.SuccessAsync(list, localization.GetResource1("NosearchResult")));
                    }

                    return Ok(await Result<List<HrEmployeeDto>>.SuccessAsync(localization.GetResource1("NosearchResult")));

                }
                return Ok(await Result<List<HrEmployeeDto>>.FailAsync(empData.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(await Result<HrEmployeeDto>.FailAsync($"EXP, Message: {exp.Message}"));
            }



        }


        [HttpPost("GetCostCentersPopUp")]
        public async Task<IActionResult> GetCostCentersPopUp(AccCostCenterFilterDto filter)
        {
            try
            {
                if (filter != null)
                {
                    var list = new List<AccCostCenteHelpVw>();
                    var costCenters = await accServiceManager.AccCostCenteHelpVwService.GetAll(c => c.Isdel == false);
                    if (costCenters.Succeeded && costCenters.Data != null)
                    {
                        list.AddRange(costCenters.Data.ToList());
                    }

                    if (!string.IsNullOrEmpty(filter.CostCenterName))
                    {
                        list = list.Where(e => e.CostCenterName != null && e.CostCenterName.ToLower().Contains(filter.CostCenterName.ToLower())).ToList();
                    }

                    if (!string.IsNullOrEmpty(filter.CostCenterCode))
                    {
                        list = list.Where(e => e.CostCenterCode != null && e.CostCenterCode == filter.CostCenterCode).ToList();
                    }
                    return Ok(await Result<object>.SuccessAsync(list.Select(s => new { Id = s.CcId, Code = s.CostCenterCode, CostCenterName = s.CostCenterName, CostCenterName2 = s.CostCenterName2 }), ""));
                }
                else
                {
                    var getdata = await accServiceManager.AccCostCenterService.GetAll(e => e.IsDeleted == false);
                    if (getdata.Succeeded && getdata.Data != null)
                    {
                        return Ok(await Result<object>.SuccessAsync(getdata.Data.Select(s => new { Id = s.CcId, Code = s.CostCenterCode, CostCenterName = s.CostCenterName, CostCenterName2 = s.CostCenterName2 }), ""));
                    }
                    return Ok(getdata);
                }
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"EXP, Message: {exp.Message}"));
            }



        }


        [HttpGet("GetCostCenterNameByCode")]
        public async Task<IActionResult> GetCostCenterNameByCode(string costCenterCode)
        {
            try
            {
                if (string.IsNullOrEmpty(costCenterCode))
                {
                    return Ok(await Result<object>.FailAsync($"costCenterCode is null or empty!"));
                }
                var getCostCenter = await accServiceManager.AccCostCenteHelpVwService.GetOneVW(a => a.CostCenterCode != null && a.CostCenterCode == costCenterCode && a.Isdel == false);
                if (getCostCenter.Succeeded && getCostCenter.Data != null)
                {
                    return Ok(await Result<object>.SuccessAsync(new { Id = getCostCenter.Data.CcId, Code = getCostCenter.Data.CostCenterCode, CostCenterName1 = getCostCenter.Data.CostCenterName, CostCenterName2 = getCostCenter.Data.CostCenterName2 }, ""));
                }

                return Ok(getCostCenter);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }

        [HttpGet("GetEmployeeNameByEmpId")]
        public async Task<IActionResult> GetEmployeeNameById(string empId)
        {
            var lang = session.Language;
            try
            {
                if (string.IsNullOrEmpty(empId))
                {
                    return Ok(await Result<object>.FailAsync($"EmpId is null or empty!"));
                }
                var getEmp = await mainServiceManager.InvestEmployeeService.GetOne(a => a.EmpId == empId);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    var empName = "";
                    if (lang == 2)
                    {
                        empName = getEmp.Data.EmpName2 ?? getEmp.Data.EmpName ?? "";
                    }
                    else
                    {
                        empName = getEmp.Data.EmpName ?? getEmp.Data.EmpName2 ?? "";
                    }

                    return Ok(await Result<string>.SuccessAsync(empName, ""));
                }

                return Ok(getEmp);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }
        [HttpGet("GetEmployeeNameByEmpId")]
        public async Task<IActionResult> GetEmployeeNameById(long? empId)
        {
            var lang = session.Language;
            try
            {
                if (empId == null)
                {
                    return Ok(await Result<object>.FailAsync($"EmpId is null or empty!"));
                }
                var getEmp = await mainServiceManager.InvestEmployeeService.GetOne(a => a.Id == empId);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    var empName = "";
                    if (lang == 2)
                    {
                        empName = getEmp.Data.EmpName2 ?? getEmp.Data.EmpName ?? "";
                    }
                    else
                    {
                        empName = getEmp.Data.EmpName ?? getEmp.Data.EmpName2 ?? "";
                    }

                    return Ok(await Result<string>.SuccessAsync(empName, ""));
                }

                return Ok(getEmp);
            }
            catch (Exception exp)
            {
                return Ok(await Result<string>.FailAsync($"EXP, Message: {exp.Message}"));
            }

        }

     

    }
}
