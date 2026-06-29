using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using System.Globalization;

namespace Logix.MVC.LogixAPIs.HR
{
    //الجزاءت 
    public class HrDisciplinaryCaseActionApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        private readonly ISysConfigurationHelper sysConfigurationHelper;
        private readonly ILocalizationService localization;

        public HrDisciplinaryCaseActionApiController(IHrServiceManager hrServiceManager, IDDListHelper listHelper, IMainServiceManager mainServiceManager, ISessionHelper session, IPermissionHelper permission, ISysConfigurationHelper sysConfigurationHelper, ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.sysConfigurationHelper = sysConfigurationHelper;
            this.localization = localization;   
        }
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }

        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrDisciplinaryCaseActionFilterVM filter)
        {
            var lang = session.Language;
            var chk = await permission.HasPermission(568, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                List<HrDisciplinaryCaseActionVM> DisciplinaryCaseActionVMList = new List<HrDisciplinaryCaseActionVM>();
                var items = await hrServiceManager.HrDisciplinaryCaseActionService.GetAllVW(x => x.IsDeleted == false);
                if (items.Data.Any())
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        foreach (var item in res)
                        {
                            var hrDisciplinaryCaseActionVM = new HrDisciplinaryCaseActionVM
                            {
                                Id = item.Id,
                                EmpId =item.EmpId,
                                EmpCode=item.EmpCode,
                                EmpName = item.EmpName==null ? item.EmpName2:item.EmpName,
                                ActionTypeName=item.ActionName==null? item.ActionName2: item.ActionName,
                                DeductionAmount=item.DeductedAmount.ToString(),
                                DeductionRate=item.DeductedRate.ToString(),
                                DisciplinaryCaseName=item.CaseName==null? item.CaseName2:item.CaseName,
                                Due_Date=item.DueDate,
                                NoOfRepeat=item.CountRept.ToString()
                            };
                            DisciplinaryCaseActionVMList.Add(hrDisciplinaryCaseActionVM);

                        }
                        return Ok(await Result<List<HrDisciplinaryCaseActionVM>>.SuccessAsync(DisciplinaryCaseActionVMList, ""));

                    }
                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                    }
                    else
                    {
                        res = res.Where(c => BranchesList.Contains(c.BranchId.ToString()));
                    }
                    if (filter.DisciplinaryCaseID > 0)
                    {
                        res = res.Where(c => c.DisciplinaryCaseId != null && c.DisciplinaryCaseId.Equals(filter.DisciplinaryCaseID));
                    }
                    if (filter.ActionTypeId > 0)
                    {
                        res = res.Where(c => c.ActionType != null && c.ActionType.Equals(filter.ActionTypeId));
                    }
                    if (filter.DeptId > 0)
                    {
                        res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                    }
                    if (filter.LocationProjectId > 0)
                    {
                        res = res.Where(c => c.Location != null && c.Location.Equals(filter.LocationProjectId));
                    }
                    if (!string.IsNullOrEmpty(filter.EmpCode))
                    {
                        res = res.Where(c => c.EmpCode != null && c.EmpCode==filter.EmpCode);

                    }

                    if (!string.IsNullOrEmpty(filter.FromDate))
                        res = res.Where(a => a.DueDate != null && DateHelper.StringToDate1(a.DueDate)  >= DateHelper.StringToDate1(filter.FromDate));

                    if (!string.IsNullOrEmpty(filter.ToDate))
                        res = res.Where(a => a.DueDate != null && DateHelper.StringToDate1(a.DueDate) <= DateHelper.StringDashToDate(filter.ToDate));

                    foreach (var item in res)
                    {
                        var hrDisciplinaryCaseActionVM = new HrDisciplinaryCaseActionVM
                        {
                            Id = item.Id,
                            EmpId = item.EmpId,
                            EmpCode=item.EmpCode,   
                            EmpName = item.EmpName == null ? item.EmpName2 : item.EmpName,
                            ActionTypeName = item.ActionName == null ? item.ActionName2 : item.ActionName,
                            DeductionAmount = item.DeductedAmount.ToString(),
                            DeductionRate = item.DeductedRate.ToString(),
                            DisciplinaryCaseName = item.CaseName == null ? item.CaseName2 : item.CaseName,
                            Due_Date = item.DueDate,
                            NoOfRepeat = item.CountRept.ToString()
                        };
                        DisciplinaryCaseActionVMList.Add(hrDisciplinaryCaseActionVM);

                    }
                   
                    return Ok(await Result<List<HrDisciplinaryCaseActionVM>>.SuccessAsync(DisciplinaryCaseActionVMList, ""));

                }

                return Ok(await Result<List<HrDisciplinaryCaseActionVM>>.SuccessAsync(DisciplinaryCaseActionVMList, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
       
        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrDisciplinaryCaseActionDto obj)
        {
            var chk = await permission.HasPermission(568, PermissionType.Add);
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
                var addRes = await hrServiceManager.HrDisciplinaryCaseActionService.Add(obj);
                return Ok(addRes);

            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id=0)
        {
            setErrors();
            var chk = await permission.HasPermission(568, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id<=0)
            {
                return Ok(await Result.FailAsync("You do not Enter Any Value"));
            }
            try
            {
                var getItem = await hrServiceManager.HrDisciplinaryCaseActionService.GetAllVW(x=>x.Id==Id);
                if (getItem.Succeeded && getItem.Data.Count()>0)
                {
                    var singleItem = getItem.Data.FirstOrDefault();

                    var ItemForEdit = new HrDisciplinaryCaseActionEditDto
                    {
                        Id = singleItem.Id,
                        ActionType= singleItem.ActionType,
                        CountRept= singleItem.CountRept,
                        DeductedAmount= singleItem.DeductedAmount,
                        DeductedRate= singleItem.DeductedRate,
                        Description= singleItem.Description,
                        EmpId=singleItem.EmpId,
                        EmpName=singleItem.EmpName,
                        DisciplinaryCaseId=singleItem.DisciplinaryCaseId,
                        DueDate= singleItem.DueDate,
                        StatusId=singleItem.StatusId,
                        
                    };
                    return Ok(await Result<object>.SuccessAsync(ItemForEdit));
                }
                return Ok(await Result.FailAsync("هناك خطأ في جلب البيانات  "));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message)); ;
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrDisciplinaryCaseActionEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(568, PermissionType.Edit);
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
                var addRes = await hrServiceManager.HrDisciplinaryCaseActionService.Update(obj);
                return Ok(addRes);
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(568, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id <= 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                // نتأكد من وجود الجزاء 
                var checkDisciplinaryCaseAction = await hrServiceManager.HrDisciplinaryCaseActionService.GetAllVW(e=>e.Id==Id);
                if (checkDisciplinaryCaseAction.Succeeded)
                {
                    if (checkDisciplinaryCaseAction.Data.Any())
                    {
                        var data = checkDisciplinaryCaseAction.Data.FirstOrDefault();
                        if (data.IsDeleted == true)
                        {
                            return Ok(await Result.FailAsync("الجزاء محذوف مسبقا"));

                        }
                        var IfEmpExistsInPayroll = await hrServiceManager.HrPayrollDService.GetAllVW(e => e.EmpId == data.EmpId && e.PayrollTypeId == 1);
                        if (IfEmpExistsInPayroll.Succeeded)
                        {
                            if (IfEmpExistsInPayroll.Data.Any())
                            {
                                var filterResult = IfEmpExistsInPayroll.Data.Where(e => DateHelper.StringToDate1(data.DueDate) >= DateHelper.StringToDate1(e.StartDate) && DateHelper.StringToDate1(data.DueDate) <= DateHelper.StringToDate1(e.EndDate));
                                if (filterResult.Any())
                                {
                                    return Ok(await Result.SuccessAsync("لم يتم حذف الجزاءات  بسبب ارتباطها بمسير رواتب للموظف "));

                                }
                            }
                                // هنا يحق لنا الحذف 
                                var items = await hrServiceManager.HrDisciplinaryCaseActionService.Remove(data.Id);
                                return Ok(items);

                        }
                        return Ok(await Result.FailAsync($"{IfEmpExistsInPayroll.Status.message}"));
                    }

                    return Ok(await Result.FailAsync($"There is no Disciplinary Action with id {Id} "));
                }
                return Ok(await Result.FailAsync($"{checkDisciplinaryCaseAction.Status.message}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
      
        
        [HttpPost("GetEmpDataByEmpIdOrDisciplinaryCaseIDChanged")]
        public async Task<IActionResult> GetEmpDataByEmpIdOrDisciplinaryCaseIDChanged(EmployeeIDChangedVM vM)
        {
            setErrors();
            var chk = await permission.HasPermission(568, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(vM.EmpCode) || vM.EmpCode == "")
            {
                return Ok(await Result.FailAsync("You do not Enter Any Value"));
            }
            if (string.IsNullOrEmpty(vM.Due_Date) || vM.Due_Date == "")
            {vM.Due_Date= DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);}

            try
            {
                var result = new EmpAutoDataVM();
                // string? parentCode;
                decimal TotalAllowance = 0;
                decimal TotalDeduction = 0;
                var getEmployeeData = await hrServiceManager.HrEmployeeService.GetOneVW(e => e.EmpId == vM.EmpCode);
                if (getEmployeeData.Succeeded)
                {
                    var getTotalAllowance = await hrServiceManager.HrAllowanceDeductionService.GetAllVW(e => e.EmpId == getEmployeeData.Data.Id && e.IsDeleted == false && e.TypeId == 1 && e.FixedOrTemporary == 1);
                    if (getTotalAllowance.Succeeded)
                    {
                        foreach (var item in getTotalAllowance.Data)
                        {
                            TotalAllowance += (item.Amount != null ? item.Amount.Value : 0);
                        }
                    }
                    var getTotalDeduction = await hrServiceManager.HrAllowanceDeductionService.GetAllVW(e => e.EmpId == getEmployeeData.Data.Id && e.IsDeleted == false && e.TypeId == 2 && e.FixedOrTemporary == 1);
                    if (getTotalDeduction.Succeeded)
                    {
                        foreach (var item in getTotalDeduction.Data)
                        {
                            TotalDeduction += (item.Amount != null ? item.Amount.Value : 0);
                        }
                    }
                    var NumberofRepetitionDays = "0";
                    var DeductionAmount = 0m;
                    var DeductionRate = 0m;
                    var RepeatCount = "0";
                    int ActionTypeId=0;
                    //  بمعنى تم اختيار نوع المخالفة

                    if (vM.DisciplinaryCaseID > 0)
                    {
                        var getNumOfRepetitionDays = await sysConfigurationHelper.GetValue(117);
                        if (!string.IsNullOrEmpty(getNumOfRepetitionDays))
                        {
                            NumberofRepetitionDays = getNumOfRepetitionDays;
                        }
                        var Due_Date2BeforeConvert = DateHelper.StringToDate1(vM.Due_Date).AddDays(-Convert.ToDouble(NumberofRepetitionDays));
                        var Due_Date2 = Due_Date2BeforeConvert.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
                        var getCountReptDisciplinaryCase = await hrServiceManager.HrDisciplinaryCaseActionService.GetAll(x => x.DisciplinaryCaseId == vM.DisciplinaryCaseID &&x.EmpId== getEmployeeData.Data.Id&&x.IsDeleted==false);
                        var getCountReptDisciplinaryCaseFilter = getCountReptDisciplinaryCase.Data.Where(x => x.DueDate != null && DateHelper.StringToDate1(x.DueDate) >= DateHelper.StringToDate1(Due_Date2) && DateHelper.StringToDate1(x.DueDate)<= DateHelper.StringToDate1(vM.Due_Date));
                        if (getCountReptDisciplinaryCaseFilter.Any())
                        {
                            RepeatCount = getCountReptDisciplinaryCaseFilter.Count().ToString();
                        }
                        //  الاستعلام من قاعدة البيانات
                        var Amount = await hrServiceManager.HrDisciplinaryCaseActionService.Apply_Policies(session.FacilityId, 8, getEmployeeData.Data.Id);

                        var getFromHrDisciplinaryRule = await hrServiceManager.HrDisciplinaryRuleService.GetOne(x => x.DisciplinaryCaseId == vM.DisciplinaryCaseID&&Convert.ToDecimal(RepeatCount)+1>=x.ReptFrom&& Convert.ToDecimal(RepeatCount) + 1 <= x.ReptTo);
                        if (getFromHrDisciplinaryRule.Data != null)
                        {
                            ActionTypeId = getFromHrDisciplinaryRule.Data.ActionType??0;
                            DeductionRate = (decimal)getFromHrDisciplinaryRule.Data.DeductedRate;
                            if (DeductionRate > 0)
                            {
                                DeductionAmount= Math.Round(Convert.ToDecimal(DeductionRate) * Convert.ToDecimal(Amount.Data) / 30);
                            }
                            else
                            {
                                DeductionAmount = Math.Round(Convert.ToDecimal(DeductionAmount),2);

                            }
                        }

                    }
                    result = new EmpAutoDataVM
                    {
                        EmpName = session.Language == 1 ? getEmployeeData.Data.EmpName : getEmployeeData.Data.EmpName2,
                        SalryAllownce = TotalAllowance,
                        SalryDeduction = TotalDeduction,
                        DueDate = DateTime.Now,
                        DeductionAmount=DeductionAmount,
                        DeductionRate=DeductionRate,
                        NetSalary = getEmployeeData.Data.Salary + TotalAllowance - TotalDeduction,
                        NumberofRepetitionDays = RepeatCount,
                        Salary = getEmployeeData.Data.Salary,
                        ActionTypeId= ActionTypeId
                    };

                    return Ok(await Result<EmpAutoDataVM>.SuccessAsync(result," "));
                }
                return Ok(await Result.FailAsync(getEmployeeData.Status.message));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
    }

}