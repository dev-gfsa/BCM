using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.HR;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Logix.MVC.LogixAPIs.HR
{
    public class HRInsuranceController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IHrArchiveFilesDetailService hrArchiveFilesDetailService;

        public HRInsuranceController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IHrServiceManager hrServiceManager,
            IAccServiceManager accServiceManager,
            IHrArchiveFilesDetailService hrArchiveFilesDetailService
            )
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
            this.hrServiceManager = hrServiceManager;
            this.accServiceManager = accServiceManager;
            this.hrArchiveFilesDetailService = hrArchiveFilesDetailService;
        }
        [NonAction]
        private void setErrors()
        {

            var errors = new ErrorsHelper(ModelState);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {

            try
            {
                var items = await hrServiceManager.HrInsuranceService.GetAll(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(await Result<List<HrInsuranceDto>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpPost("Search")]

        public async Task<IActionResult> Search(HrInsuranceFilterDto filter)
        {
            List<HrInsuranceFilterDto> InsuranceList = new List<HrInsuranceFilterDto>();

            var chk = await permission.HasPermission(1252, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrInsuranceService.GetAll(e => e.IsDeleted == false && e.TransTypeId == 1);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter.Code != null && filter.Code > 0)
                    {
                        res = res.Where(x => x.Code == filter.Code);

                    }

                    if (filter.Total != null && filter.Total > 0)
                    {
                        res = res.Where(x => x.Total == filter.Total);

                    }
                    if (!String.IsNullOrEmpty(filter.StartDate))
                    {
                        res = res.Where(x => DateHelper.StringToDate1(x.InsuranceDate) >= DateHelper.StringToDate1(filter.StartDate));
                    }
                    if (!String.IsNullOrEmpty(filter.EndDate))
                    {
                        res = res.Where(x => DateHelper.StringToDate1(x.InsuranceDate) <= DateHelper.StringToDate1(filter.EndDate));
                    }



                    res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    if (final.Any())
                    {
                        foreach (var item in final)
                        {
                            var newRow = new HrInsuranceFilterDto
                            {
                                Id = item.Id,
                                Code = item.Code,
                                InsuranceDate = item.InsuranceDate,
                                Total = item.Total,
                                Note = item.Note,




                            };
                            InsuranceList.Add(newRow);
                        }
                        return Ok(await Result<List<HrInsuranceFilterDto>>.SuccessAsync(InsuranceList, ""));

                    }

                    return Ok(await Result<List<HrInsuranceFilterDto>>.SuccessAsync(InsuranceList, localization.GetResource1("NosearchResult")));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrInsuranceDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1252, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                if (String.IsNullOrEmpty(obj.InsuranceDate) || obj.InsuranceType <= 0 || obj.Total <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                }

                var add = await hrServiceManager.HrInsuranceService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRNoteController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(1252, PermissionType.Delete);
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
                var del = await hrServiceManager.HrInsuranceService.Remove(Id);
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

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(1252, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result<HrInsuranceEditDto>.FailAsync($"Access Denied"));
            }
            if (Id.Equals(null))
            {
                return Ok(await Result<HrInsuranceEditDto>.FailAsync($"There is No Id"));
            }
            try
            {
                List<HrInsuranceEmpVM>? HrInsuranceEmp = new List<HrInsuranceEmpVM>();
                string ToDependentName = "";
                string DependentName = "";

                var getInsurance = await hrServiceManager.HrInsuranceService.GetOne(g => g.Id == Id);
                if (getInsurance.Succeeded && getInsurance.Data != null)
                {
                    var InsuranceData = new HrInsuranceEditDto
                    {
                        PolicyId = getInsurance.Data.PolicyId,
                        InsuranceType = getInsurance.Data.InsuranceType,
                        InsuranceDate = getInsurance.Data.InsuranceDate,
                        Total = getInsurance.Data.Total,
                        Note = getInsurance.Data.Note,
                        Code = getInsurance.Data.Code,

                    };


                    var getInsuranceEmp = await hrServiceManager.HrInsuranceEmpService.GetAllVW(e => e.InsuranceId == Id && e.IsDeleted == false && e.Id != e.RefranceInsEmpId);
                    if (getInsuranceEmp.Data.Any())
                    {
                        foreach (var item in getInsuranceEmp.Data)
                        {
                            if (item.ToDependents == false)
                            {
                                ToDependentName = "الموظف";
                                DependentName = "لايوجد";
                            }
                            else { ToDependentName = "تابع";
                                DependentName = item.DependentName; }
                            var newRecord = new HrInsuranceEmpVM
                            {
                                Id = item.Id,
                                EmpCode = item.EmpCode,
                                EmpName = item.EmpName,
                                DependentId = item.DependentId,
                                ToDependents = item.ToDependents,
                                ToDependentsName = ToDependentName,
                                DependentName = DependentName,
                                ClassId = item.ClassId,
                                Note = item.Note,
                                Amount = item.Amount,
                                InsuranceCardNo = item.InsuranceCardNo,
                            };
                            HrInsuranceEmp.Add(newRecord);
                        }
                    }

                    //var connectionString = "YourConnectionString"; 
                    //using (var connection = new SqlConnection(connectionString))
                    //{
                    //    await connection.OpenAsync();

                    //    var sql = "SELECT * FROM HR_Insurance_Emp_VW WHERE IsDeleted=0 AND Insurance_ID=@Insurance_ID AND ID NOT IN (SELECT Refrance_Ins_Emp_ID FROM HR_Insurance_Emp_VW)";

                    //    using (var command = new SqlCommand(sql, connection))
                    //    {
                    //        command.Parameters.AddWithValue("@Insurance_ID", Id);

                    //        using (var reader = await command.ExecuteReaderAsync())
                    //        {
                    //            while (reader.Read())
                    //            { 

                    //            }
                    //        }
                    //    }
                    //}


                    var returnItem = new HrInsuranceEditDto
                    {
                        PolicyId = getInsurance.Data.PolicyId,
                        InsuranceType = getInsurance.Data.InsuranceType,
                        InsuranceDate = getInsurance.Data.InsuranceDate,
                        Total = getInsurance.Data.Total,
                        Note = getInsurance.Data.Note,
                        Code = getInsurance.Data.Code,

                        InsuranceEmp = HrInsuranceEmp,
                    };
                    return Ok(await Result<HrInsuranceEditDto>.SuccessAsync(returnItem));
                }
                return Ok(await Result<HrInsuranceEditDto>.FailAsync(getInsurance.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(await Result<HrInsuranceEditDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrInsuranceEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1252, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                if (String.IsNullOrEmpty(obj.InsuranceDate) || obj.InsuranceType <= 0 || obj.Total <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                }

                var addRes = await hrServiceManager.HrInsuranceService.Update(obj);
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
                return Ok(await Result.FailAsync($"====== Exp in Add HRNoteController, MESSAGE: {ex.Message}"));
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
                List<HrDependentDto> DependentList = new List<HrDependentDto>();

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
                            NationalityId = checkEmpId.Data.NationalityId,

                        };

                        var DependentID = await hrServiceManager.HrDependentService.GetAll(e => e.IsDeleted == false && e.EmpId == checkEmpId.Data.Id);
                        if (DependentID.Succeeded && DependentID.Data != null)
                        {
                            var res = DependentID.Data.AsQueryable();

                            res = res.OrderBy(e => e.Id);
                            var final = res.ToList();

                            foreach (var items in final)
                            {
                                var newRow = new HrDependentDto
                                {
                                    Id = items.Id,
                                    Name = items.Name,



                                };
                                DependentList.Add(newRow);

                            }
                        }
                        return Ok(await Result<object>.SuccessAsync(new { Dependent = DependentList, empName = checkEmpId.Data.EmpName }));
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

    

}
}




