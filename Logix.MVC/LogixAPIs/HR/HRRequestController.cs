using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{

    // طلبات الموارد البشرية 
    public class HRRequestController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRRequestController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrRequestFilteVM filter)
        {
            List<HrRequestFilteVM> resultList = new List<HrRequestFilteVM>();
            var chk = await permission.HasPermission(1414, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                var items = await hrServiceManager.HrRequestService.GetAllVW(e => e.IsDeleted == false  && BranchesList.Contains(e.BranchId.ToString())&&e.FacilityId==session.FacilityId);
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();


                        if (filter.Id != null)
                        {
                            res = res.Where(c => c.Id.Equals(filter.Id));
                        }

                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }


                        if (!string.IsNullOrEmpty(filter.DateFrom))
                        {
                            res = res.Where(c => (DateHelper.StringToDate1(filter.DateFrom)>= DateHelper.StringToDate1(c.ReDate)));
                        }
                        if (!string.IsNullOrEmpty(filter.DateTo))
                        {
                            res = res.Where(c => (DateHelper.StringToDate1(filter.DateTo) <= DateHelper.StringToDate1(c.ReDate)));
                        }
                        if (filter.StatusId!=null&&filter.StatusId>=0)
                        {
                            res = res.Where(c =>c.StatusId==filter.StatusId);
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new HrRequestFilteVM
                            {

                                Id = item.Id,
                                StatusId = item.StatusId,
                                BraName = item.BraName,
                                ReDate = item.ReDate,   
                                ApplicationCode = item.ApplicationCode, 
                                Subject = item.Subject, 
                                RequestName = item.RequestName, 
                                StatusName  =item.StatusName,
                                Note = item.Note,
                                
                            };
                            resultList.Add(newRecord);

                        }
                        return Ok(await Result<List<HrRequestFilteVM>>.SuccessAsync(resultList, ""));
                    }

                    return Ok(await Result<List<HrRequestFilteVM>>.SuccessAsync(resultList,localization.GetResource1("NosearchResult")));

                }

                return Ok(await Result<HrRequestFilteVM>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrRequestFilteVM>.FailAsync(ex.Message));
            }
        }
        //[HttpPost("Add")]
        //public async Task<IActionResult> Add(EmployeeSubDto obj)
        //{
        //    var chk = await permission.HasPermission(1414, PermissionType.Add);
        //    if (!chk)
        //    {
        //        return Ok(await Result.AccessDenied("AccessDenied"));
        //    }
        //    setErrors();
        //    if (!ModelState.IsValid)
        //    {
        //        return Ok(obj);
        //    }
        //    try
        //    {
        //        var user = session.GetData<Domain.Main.SysUser>("user");
        //        if (user == null)
        //        {
        //            return Ok(obj);
        //        }
        //        var addRes = await mainServiceManager.InvestEmployeeService.AddEmployeeSub(obj);
        //        if (addRes.Succeeded)
        //        {
        //            return Ok(addRes);
        //        }
        //        else
        //        {
        //            return Ok(await Result<EmployeeSubDto>.FailAsync(addRes.Status.message));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result<EmployeeSubDto>.FailAsync(ex.Message));
        //    }
        //}

        //[HttpGet("GetById")]
        //public async Task<IActionResult> Edit(long Id)
        //{
        //    setErrors();
        //    var chk = await permission.HasPermission(1414, PermissionType.Edit);
        //    if (!chk)
        //    {
        //        return Ok(await Result<HrEmployeeDto>.FailAsync($"Access Denied"));
        //    }
        //    if (Id.Equals(null))
        //    {
        //        return Ok(await Result<HrEmployeeDto>.FailAsync($"There is No Id"));
        //    }
        //    try
        //    {
        //        List<AllowanceVM>? allowance = new List<AllowanceVM>();
        //        List<DeductionVM>? deduction = new List<DeductionVM>();
        //        var hrEmployeeDto = new EmployeeSubDto();
        //        long? ShiftId = 0;

        //        var getItem = await hrServiceManager.HrEmployeeService.GetOneVW(g => g.IsDeleted == false && g.Id == Id);
        //        if (getItem.Succeeded && getItem.Data != null)
        //        {
        //            var getAllowance = await hrServiceManager.HrAllowanceVwService.GetAll(e => e.EmpId == getItem.Data.Id && e.IsDeleted == false && e.TypeId == 1 && e.FixedOrTemporary == 1 && e.Status == true);
        //            var getDeduction = await hrServiceManager.HrDeductionVwService.GetAll(e => e.EmpId == getItem.Data.Id && e.IsDeleted == false && e.TypeId == 2 && e.FixedOrTemporary == 1 && e.Status == true);
        //            var gethrAttShiftEmp = await hrServiceManager.HrAttShiftEmployeeService.GetOne(e => e.EmpId == getItem.Data.Id);
        //            if (getAllowance.Data.Any())
        //            {
        //                foreach (var item in getAllowance.Data)
        //                {
        //                    var newRecord = new AllowanceVM
        //                    {
        //                        TypeId = item.AdId,
        //                        Id = item.Id,
        //                        AllowanceAmount = item.Amount,
        //                        AllowanceRate = item.Rate,
        //                    };
        //                    allowance.Add(newRecord);
        //                }
        //            }
        //            if (getDeduction.Data.Any())
        //            {
        //                foreach (var item in getDeduction.Data)
        //                {
        //                    var newRecord = new DeductionVM
        //                    {
        //                        TypeId = item.AdId,
        //                        Id = item.Id,
        //                        DeductionAmount = item.Amount,
        //                        DeductionRate = item.Rate,
        //                    };
        //                    deduction.Add(newRecord);
        //                }

        //            }
        //            if (gethrAttShiftEmp.Succeeded && gethrAttShiftEmp.Data != null)
        //            {
        //                ShiftId = gethrAttShiftEmp.Data.ShitId;
        //            }
        //            var empData = new EmployeeSubDto
        //            {
        //                allowance = allowance,
        //                deduction = deduction,
        //                EmpId = getItem.Data.EmpId,
        //                EmpName = getItem.Data.EmpName,
        //                IdNo = getItem.Data.IdNo,
        //                BranchId = getItem.Data.BranchId,
        //                NationalityId = getItem.Data.NationalityId,
        //                Salary = getItem.Data.Salary,
        //                SalaryGroupId = getItem.Data.SalaryGroupId,
        //                BankId = getItem.Data.BankId,
        //                Iban = getItem.Data.Iban,
        //                JobCatagoriesId = getItem.Data.JobCatagoriesId,
        //                Doappointment = getItem.Data.Doappointment,
        //                DeptId = getItem.Data.DeptId,
        //                Location = getItem.Data.Location,
        //                ManagerId = getItem.Data.ManagerId,
        //                DailyWorkingHours = getItem.Data.DailyWorkingHours,
        //                ContractData = getItem.Data.ContarctDate,
        //                ContractExpiryDate = getItem.Data.ContractExpiryDate,
        //                ShitID = ShiftId
        //            };

        //            return Ok(await Result<EmployeeSubDto>.SuccessAsync(empData));
        //        }
        //        return Ok(await Result<EmployeeSubDto>.FailAsync(getItem.Status.message));
        //    }
        //    catch (Exception exp)
        //    {
        //        return Ok(await Result<HrEmployeeDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
        //    }
        //}

        //[HttpPost("Edit")]
        //public async Task<IActionResult> Edit(EmployeeSubDto obj)
        //{
        //    setErrors();
        //    var chk = await permission.HasPermission(1414, PermissionType.Edit);
        //    if (!chk)
        //    {
        //        return Ok(await Result.AccessDenied("AccessDenied"));
        //    }
        //    if (!ModelState.IsValid)
        //    {
        //        return Ok(obj);
        //    }
        //    try
        //    {
        //        var addRes = await mainServiceManager.InvestEmployeeService.UpdateEmployeeSub(obj);
        //        if (addRes.Succeeded)
        //        {
        //            return Ok(addRes);
        //        }

        //        else
        //        {
        //            return Ok(await Result.FailAsync($"{addRes.Status.message}"));
        //        }
        //    }

        //    catch (Exception ex)
        //    {
        //        return Ok(await Result<HrCompetenceEditDto>.FailAsync($"{ex.Message}"));
        //    }
        //}

        //[HttpGet("DeleteRequest")]
        //public async Task<IActionResult> DeleteRequest(long Id = 0)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(1414, PermissionType.Delete);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (Id <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

        //        var delete = await hrServiceManager.HrRequestService.Remove(Id);
        //        return Ok(delete);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Delete HrRequestController, MESSAGE: {ex.Message}"));
        //    }
        //}     
        //[HttpGet("DeleteEmployee")]
        //public async Task<IActionResult> DeleteEmployee(long Id = 0)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(1414, PermissionType.Delete);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (Id <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

        //        var delete = await hrServiceManager.HrRequestService.Remove(Id);
        //        return Ok(delete);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Delete HrRequestController, MESSAGE: {ex.Message}"));
        //    }
        //}

        //[HttpGet("DeleteDocument")]
        //public async Task<IActionResult> DeleteDocument(long Id = 0)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(1414, PermissionType.Delete);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (Id <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

        //        var delete = await hrServiceManager.HrRequestService.Remove(Id);
        //        return Ok(delete);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Delete HrRequestController, MESSAGE: {ex.Message}"));
        //    }
        //}

        //[HttpPost("AddEmployeeOnEdit")]
        //public async Task<IActionResult> AddEmployeeOnEdit(HrAllowanceDeductionExtraVM vM)
        //{
        //    setErrors();
        //    var chk = await permission.HasPermission(1414, PermissionType.Delete);
        //    if (!chk)
        //    {
        //        return Ok(await Result.AccessDenied("AccessDenied"));
        //    }
        //    try
        //    {
        //        var del = await hrServiceManager.HrAllowanceDeductionService.AddOneEdit(vM);
        //        return Ok(del);
        //    }
        //    catch (Exception exp)
        //    {
        //        return Ok(await Result<object>.FailAsync($"{exp.Message}"));
        //    }
        //}

        //[HttpPost("AddFileOnEdit")]
        //public async Task<IActionResult> AddFileOnEdit(HrAllowanceDeductionExtraVM vM)
        //{
        //    setErrors();
        //    var chk = await permission.HasPermission(1414, PermissionType.Delete);
        //    if (!chk)
        //    {
        //        return Ok(await Result.AccessDenied("AccessDenied"));
        //    }
        //    try
        //    {
        //        var del = await hrServiceManager.HrAllowanceDeductionService.AddOneEdit(vM);
        //        return Ok(del);
        //    }
        //    catch (Exception exp)
        //    {
        //        return Ok(await Result<object>.FailAsync($"{exp.Message}"));
        //    }
        //}

    }
}