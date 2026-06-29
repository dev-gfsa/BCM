using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualBasic;
using System.Reflection.Emit;
using ZXing;
using Result = Logix.Application.Wrapper.Result;

namespace Logix.MVC.LogixAPIs.HR
{

    //   بدلات  سنوية
    public class HRYearlyAllowancesController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;


        public HRYearlyAllowancesController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization, IApiDDLHelper ddlHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.localization = localization;
            this.ddlHelper = ddlHelper; 
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrAllowanceDeductionFilterDto filter)
        {
            var chk = await permission.HasPermission(575, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrAllowanceDeductionFilterDto> resultList = new List<HrAllowanceDeductionFilterDto>();
                var items = await hrServiceManager.HrAllowanceDeductionService.GetAllVW(e => e.IsDeleted == false && e.Status==true&&e.FixedOrTemporary>2);
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();

                        if (filter.EmpId!=null&& filter.EmpId>0)
                        {
                            res = res.Where(r => r.EmpId != null && r.EmpId==filter.EmpId);
                        }
                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)));
                        }
                        if (!string.IsNullOrEmpty(filter.From))
                        {
                            res = res.Where(c =>c.DueDate!=null&&DateHelper.StringToDate1(filter.From)<= DateHelper.StringToDate1(c.DueDate));
                        }
                        if (!string.IsNullOrEmpty(filter.To))
                        {
                            res = res.Where(c => c.DueDate != null && DateHelper.StringToDate1(filter.To)>= DateHelper.StringToDate1(c.DueDate));
                        }
                        foreach (var item in res)
                        {
                            var newRecord = new HrAllowanceDeductionFilterDto
                            {
                                EmpName = item.EmpName,
                                EmpId = item.EmpId,
                                DueDate=item.DueDate,
                                EmpCode=item.EmpCode,   
                                TypeName = item.Name,
                                Amount = item.Amount,
                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrAllowanceDeductionFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrAllowanceDeductionFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrAllowanceDeductionFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrAllowanceDeductionFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrAllowanceDeductionFilterDto>.FailAsync(ex.Message));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrAllowanceDeductionDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(575, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid || obj.FixedOrTemporary <= 0)
                    return Ok(await Result<HrAllowanceDeductionDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                var add = await hrServiceManager.HrAllowanceDeductionService.AddYearlyAllowanceDeduction(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRYearlySalaryController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("EmpIdChanged")]
        public async Task<IActionResult> EmpIdChanged(string EmpId)
        {
            try
            {
                var chk = await permission.HasPermission(575, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (string.IsNullOrEmpty(EmpId))
                {
                    return Ok(await Result<HrAllowanceDeductionAutoDataDto>.SuccessAsync(""));
                }

                decimal TotalAllowance = 0;
                decimal TotalDeduction = 0;
                var getEmployees = await hrServiceManager.HrEmployeeService.GetOneVW(e => e.EmpId == EmpId);
                if (getEmployees.Succeeded)
                {
                    if (getEmployees.Data != null)
                    {
                        var getTotalAllowance = await hrServiceManager.HrAllowanceDeductionService.GetAllVW(e => e.EmpId == getEmployees.Data.Id && e.IsDeleted == false && e.TypeId == 1 && e.FixedOrTemporary == 1);
                        if (getTotalAllowance.Succeeded)
                        {
                            foreach (var item in getTotalAllowance.Data)
                            {
                                TotalAllowance += (item.Amount != null ? item.Amount.Value : 0);
                            }


                        }
                        var getTotalDeduction = await hrServiceManager.HrAllowanceDeductionService.GetAllVW(e => e.EmpId == getEmployees.Data.Id && e.IsDeleted == false && e.TypeId == 2 && e.FixedOrTemporary == 1);
                        if (getTotalDeduction.Succeeded)
                        {
                            foreach (var item in getTotalDeduction.Data)
                            {
                                TotalDeduction += (item.Amount != null ? item.Amount.Value : 0);
                            }
                        }

                        var result = new HrAllowanceDeductionAutoDataDto
                        {

                            allowanceAmount = TotalAllowance,
                            deductionAmount = TotalDeduction,
                            salary=getEmployees.Data.Salary,
                            totalSalary= getEmployees.Data.Salary+(TotalAllowance- TotalDeduction),
                            EmpName = getEmployees.Data.EmpName,
                            EmpId= EmpId


                        };
                        return Ok(await Result<HrAllowanceDeductionAutoDataDto>.SuccessAsync(result,""));

                    }
                    else
                    {
                        return Ok(await Result<HrAllowanceDeductionAutoDataDto>.SuccessAsync(""));

                    }

                }
                return Ok(await Result<HrAllowanceDeductionAutoDataDto>.FailAsync(getEmployees.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrAllowanceDeductionAutoDataDto>.FailAsync($"====== Exp in HRNoteController getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(575, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrAllowanceDeductionService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HR Yearly Allowance DeductionController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetRadioButtons")]
        public async Task<IActionResult> GetRadioButtons()
        {
            try
            {
                List<DDLItem<int>> resultList = new List<DDLItem<int>>();
                var chk = await permission.HasPermission(575, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var result = new DDLItem<int>()
                {
                    Name = localization.GetHrResource("Allownce"),
                    Value = 20
                };
                resultList.Add(result);
                var result2 = new DDLItem<int>()
                {
                    Name = localization.GetHrResource("Deduction"),
                    Value = 21
                };
                resultList.Add(result2);

                return Ok(await Result<List<DDLItem<int>>>.SuccessAsync(resultList,""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Allowance DeductionController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("DDLAllowanceDeductionTempOrFix")]
        public async Task<IActionResult> DDLAllowanceDeductionTempOrFix()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrAllowanceDeductionTempOrFix, int>(d=>d.Id>2,"Id", "TypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
    }
}