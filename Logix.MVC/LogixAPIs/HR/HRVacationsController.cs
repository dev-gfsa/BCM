using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.MVC.LogixAPIs.HR
{
    //  الاجازات
    public class HRVacationsController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRVacationsController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrVacationsFilterDto filter)
        {
            List<HrVacationsFilterDto> resultList = new List<HrVacationsFilterDto>();
            var chk = await permission.HasPermission(169, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                var items = await hrServiceManager.HrVacationsService.GetAllVW(e => /*e.IsDeleted == false &&*/ e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    var getFromClearnce = await hrServiceManager.HrClearanceService.GetAll(x => x.VacationId,X=>X.IsDeleted==false);

                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();
                        if (filter.ClearnceId == 1 && filter.ClearnceId != null)
                        {
                            res = res.Where(x => getFromClearnce.Data.Contains(x.VacationId));

                        }
                        if (filter.ClearnceId == 2 && filter.ClearnceId != null)
                        {
                            res = res.Where(x =>!getFromClearnce.Data.Contains(x.VacationId));

                        }
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }

                    
                    if (!String.IsNullOrEmpty(filter.StartDate))
                    {
                        res = res.Where(c => DateHelper.StringToDate1(c.VacationSdate) >= DateHelper.StringToDate1(filter.StartDate));
                    }
                    if (!String.IsNullOrEmpty(filter.EndDate))
                    {
                        res = res.Where(c => DateHelper.StringToDate1(c.VacationEdate) <= DateHelper.StringToDate1(filter.EndDate));
                    }
                    if (!String.IsNullOrEmpty(filter.EmpCode))
                        {
                            res = res.Where(r => r.EmpCode != null && r.EmpCode.Equals(filter.EmpCode));
                        }
                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                        } 
                        if (filter.LocationId != null && filter.LocationId > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location.Equals(filter.DeptId));
                        }


                        foreach (var item in res)
                        {
                            var newRecord = new HrVacationsFilterDto
                            {
                                EmpCode = item.EmpCode,
                                EmpName= session.Language == 2 ? item.EmpName2 : item.EmpName,
                                BraName = session.Language == 2 ? item.BraName2 : item.BraName,
                               LocationName= session.Language == 2 ? item.LocationName2 : item.LocationName2,
                                DeptName = session.Language == 2 ? item.DepName2 : item.DepName,
                                VacationTypeName= session.Language == 2?item.VacationTypeName2:item.VacationTypeName,
                                 StartDate= item.VacationSdate,
                                 EndDate= item.VacationEdate,
                                VacationAccountDay = item.VacationAccountDay,
                                IsSalary = item.IsSalary,
                                Note = item.Note,
                              
                            };
                            resultList.Add(newRecord);

                        }
                        return Ok(await Result<List<HrVacationsFilterDto>>.SuccessAsync(resultList, ""));
                    }

                    return Ok(await Result<List<HrVacationsFilterDto>>.SuccessAsync(resultList));

                }

                return Ok(await Result<HrVacationsFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpGet("EmpIdChanged")]
        public async Task<IActionResult> EmpIdChanged(string EmpId, long VacationTypeId)
        {
            setErrors();
            var chk = await permission.HasPermission(169, PermissionType.Delete);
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
                var DateGregorian = DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                var checkEmpId = await hrServiceManager.HrEmployeeService.GetOne(x=>x.Id,i => i.EmpId == EmpId );

                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data>0)
                    {
                        var getBalance = await hrServiceManager.HrVacationsService.Vacation_Balance_FN(DateGregorian, checkEmpId.Data);

                        var getEmpData = await hrServiceManager.HrEmployeeService.GetOneVW(i => i.EmpId == EmpId&&i.IsDeleted==false&&i.Isdel==false);
                        var getVacationTypeId = await hrServiceManager.HrVacationsTypeService.GetOne(X=>X.VacationTypeId,i => i.VacationTypeId == VacationTypeId && i.IsDeleted==false);
                        if (getVacationTypeId.Data == 1)
                        {
                            return Ok(await Result<object>.SuccessAsync(new { balance = getBalance, empName = getEmpData.Data.EmpName }));
                        }
                        else return Ok(await Result<object>.SuccessAsync(new { balance = 0, empName = getEmpData.Data.EmpName }));


                    }
                    else
                    {
                        return Ok(await Result<object>.SuccessAsync($"There is No Employee with this Id:  {EmpId}"));

                    }
                }
                return Ok(await Result<object>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        } 

          [HttpGet("EmpNameChanged")]
        public async Task<IActionResult> EmpNameChanged(string EmpName, long VacationTypeId)
        {
            setErrors();
            var chk = await permission.HasPermission(169, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(EmpName))
            {
                return Ok(await Result<EmpIdChangedVM>.SuccessAsync("there is no Name passed"));
            }

            try
            {
                var DateGregorian = DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                var getEmpId = await hrServiceManager.HrEmployeeService.GetOne(x=>x.EmpId,i => i.EmpName == EmpName );
                var checkEmpId = await hrServiceManager.HrEmployeeService.GetOne(x=>x.Id,i => i.EmpId == getEmpId.Data);

                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data>0)
                    {
                        var getBalance = await hrServiceManager.HrVacationsService.Vacation_Balance_FN(DateGregorian, checkEmpId.Data);

                        var getEmpData = await hrServiceManager.HrEmployeeService.GetOneVW(i => i.EmpId == getEmpId.Data && i.IsDeleted==false&&i.Isdel==false);
                        var getVacationTypeId = await hrServiceManager.HrVacationsTypeService.GetOne(X=>X.VacationTypeId,i => i.VacationTypeId == VacationTypeId && i.IsDeleted==false);
                        if (getVacationTypeId.Data == 1)
                        {
                            return Ok(await Result<object>.SuccessAsync(new { balance = getBalance, empName = getEmpData.Data.EmpName }));
                        }
                        else return Ok(await Result<object>.SuccessAsync(new { balance = 0, empName = getEmpData.Data.EmpName }));


                    }
                    else
                    {
                        return Ok(await Result<object>.SuccessAsync($"There is No Employee with this Id:  {EmpName}"));

                    }
                }
                return Ok(await Result<object>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        } 

        [HttpGet("VacationTypeIdChange")]
        public async Task<IActionResult> VacationTypeIdChange(string EmpId, int VacationTypeId)
        {
            setErrors();
            var chk = await permission.HasPermission(169, PermissionType.Delete);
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
                var DateGregorian = DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                var checkEmpId = await hrServiceManager.HrEmployeeService.GetOne(x=>x.Id,i => i.EmpId == EmpId );

                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data>0)
                    {
                        var getBalance = await hrServiceManager.HrVacationsService.Vacation_Balance2_FN(DateGregorian, checkEmpId.Data,VacationTypeId);

                        var getEmpData = await hrServiceManager.HrEmployeeService.GetOneVW(i => i.EmpId == EmpId&&i.IsDeleted==false&&i.Isdel==false);
                        var getTotalSalary = await hrServiceManager.HrAllowanceDeductionService.GetAll(i => i.EmpId == checkEmpId.Data && i.IsDeleted==false&&i.TypeId==1&&i.FixedOrTemporary==1);
                        var sumSalary = getTotalSalary.Data.Sum(x => x.Amount);
                        //var salary = getTotalSalary.Data.FirstOrDefault()?.Salary ?? 0;

                        //var totalSalary = salary + sumSalary;
                        var getVacationTypeId = await hrServiceManager.HrVacationsTypeService.GetOne(X=>X.VacationTypeId,i => i.VacationTypeId == VacationTypeId && i.IsDeleted==false);
                        if (getVacationTypeId.Data != 0)
                        {
                            return Ok(await Result<object>.SuccessAsync(new { balance = getBalance, empId = getEmpData.Data.EmpId, empName = getEmpData.Data.EmpName, TotalSalary= sumSalary }));
                        }
                         else if  (VacationTypeId == 1)
                        {
                            return Ok(await Result<object>.SuccessAsync(new { balance = getBalance, empId = getEmpData.Data.EmpId, empName = getEmpData.Data.EmpName, TotalSalary = sumSalary }));
                        }
                        else { return Ok(await Result<object>.SuccessAsync(new { balance = 0, empName = getEmpData.Data.EmpName })); }
                        var DeductionDays = await hrServiceManager.HrVacationsTypeService.GetOne(X=>X.DeductionDays,i => i.VacationTypeId == VacationTypeId);
                        if (DeductionDays.Data == 1)
                        {

                        }
                        else { }
                       if (DeductionDays.Data==0 && DeductionDays.Data<1) {
                            return Ok(await Result<object>.SuccessAsync(new { DeductionDay = DeductionDays }));

                        }
                        else
                        {
                            return Ok(await Result<object>.SuccessAsync(new { DeductionDays =0 }));
                        }
                    }
                    else
                    {
                        return Ok(await Result<object>.SuccessAsync($"There is No Employee with this Id:  {EmpId}"));

                    }
                }
                return Ok(await Result<object>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpPost("AddVacations")]
        public async Task<IActionResult> AddVacations(HrVacationsDto obj)
        {
            var chk = await permission.HasPermission(169, PermissionType.Add);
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
                if (obj.EmpId == null || obj.VacationTypeId == null || obj.VacationSdate == null || obj.VacationEdate == null){
                    return Ok( await Result<HrVacationsDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                }
                var addRes = await hrServiceManager.HrVacationsService.AddVacations(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result<HrVacationsDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrVacationsDto>.FailAsync(ex.Message));
            }
        }
   
    }
}