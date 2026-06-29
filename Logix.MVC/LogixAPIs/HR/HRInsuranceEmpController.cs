using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.HR;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.MVC.LogixAPIs.HR
{
    public class HRInsuranceEmpController : BaseHrApiController
        {
            private readonly IMainServiceManager mainServiceManager;
            private readonly IAccServiceManager accServiceManager;
            private readonly IPermissionHelper permission;
            private readonly IDDListHelper listHelper;
            private readonly ISessionHelper session;
            private readonly ILocalizationService localization;
            private readonly IHrServiceManager hrServiceManager;
            private readonly IHrArchiveFilesDetailService hrArchiveFilesDetailService;
           private readonly IMainRepositoryManager mainRepositoryManager;
        private readonly IHrRepositoryManager hrRepositoryManager;

        public HRInsuranceEmpController(IMainServiceManager mainServiceManager,
                IPermissionHelper permission,
                IHrRepositoryManager hrRepositoryManager,
                IDDListHelper listHelper,
                ILocalizationService localization,
                ISessionHelper session,
                 IMainRepositoryManager mainRepositoryManager,
                IHrServiceManager hrServiceManager,
                IAccServiceManager accServiceManager,
                IHrArchiveFilesDetailService hrArchiveFilesDetailService
                )
            {
                this.mainServiceManager = mainServiceManager;
                this.hrRepositoryManager = hrRepositoryManager;
                this.mainRepositoryManager = mainRepositoryManager;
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
                //var chk = await permission.HasPermission(1478, PermissionType.Show);
                //if (!chk)
                //{
                //    return Ok(await Result.AccessDenied("AccessDenied"));
                //}

                try
                {
                    var items = await hrServiceManager.HrInsuranceEmpService.GetAll(e => e.IsDeleted == false);
                    if (items.Succeeded)
                    {
                        var res = items.Data.AsQueryable();
                        res = res.OrderBy(e => e.Id);
                        return Ok(await Result<List<HrInsuranceEmpDto>>.SuccessAsync(res.ToList(), items.Status.message));
                    }
                    return Ok(items);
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
                var del = await hrServiceManager.HrInsuranceEmpService.Remove(Id);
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
        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrInsuranceEmpEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1252, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

               
                if (obj.Id <= 0)
                {
                     return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                }

                var addRes = await hrServiceManager.HrInsuranceEmpService.Update(obj);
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

        [HttpPost("EditAmount")]
        public async Task<ActionResult> EditAmount(HrInsuranceEmpEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1253, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                if (obj.Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                }
                var updateItem = await hrRepositoryManager.HrInsuranceEmpRepository.GetOne(e => e.Id == obj.Id);
                if (updateItem == null) return Ok( Result<HrInsuranceEmpEditDto>.FailAsync("no resulte"));

                var newsingleItem = new HrInsuranceEmp
                {
                   
                    InsuranceId = obj.Id,
                    Amount = obj.Amount,
                    ModifiedBy = session.UserId,
                    ModifiedOn = DateTime.Now,
                };

                hrRepositoryManager.HrInsuranceEmpRepository.Update(newsingleItem);
                return Ok( Result<HrInsuranceEmpEditDto>.SuccessAsync("Insurance Employee update successfully"));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRNoteController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("SearchForExclude")]

        public async Task<IActionResult> SearchForExclude(HrInsuranceEmpfilterDto filter)
        {
            List<HrInsuranceEmpVM> InsuranceList = new List<HrInsuranceEmpVM>();

            var chk = await permission.HasPermission(1253, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                if(filter.InsuranceType<=0 ||filter.PolicyId<=0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                }
                string? ToDependentsName = "";
                decimal? Amount = 0;
                var items = await hrServiceManager.HrInsuranceEmpService.GetAllVW(e => e.IsDeleted == false&&e.TransTypeId!=2);
                //var rahma = await hrServiceManager.HrInsuranceEmpService.GetAllVW();
                if (items.Succeeded)
                {
                  
                    var res = items.Data.AsQueryable();
                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(x => x.BranchId == filter.BranchId);
                        //res = res.Where(x => (x.Code != null && x.Code.Equals(filter.Code)));
                    }

                    if (filter.InsuranceType != null && filter.InsuranceType > 0)
                    {
                        res = res.Where(x => x.InsuranceType == filter.InsuranceType);

                    } 
                    if (filter.EmpId != null && filter.EmpId > 0)
                    {
                        var Employees = await mainRepositoryManager.InvestEmployeeRepository.GetOne(e => e.EmpId == filter.EmpId.ToString() && e.IsDeleted == false);

                        if (Employees == null)
                        {
                            return Ok(await Result.FailAsync("  الموظف غير موجود في قائمة الموظفين"));
                        }

                        res = res.Where(x => x.EmpId == Employees.Id);

                    }
                    if (filter.DeptId != null && filter.DeptId > 0)
                    {
                        res = res.Where(x => x.DeptId == filter.DeptId);

                    }
                   if (filter.Location != null && filter.Location > 0)
                    {
                        res = res.Where(x => x.Location == filter.Location);

                    }
                    if (!string.IsNullOrEmpty(filter.EmpName))
                    {
                        res = res.Where(x => (x.EmpName != null && x.EmpName.Contains(filter.EmpName)));
                    }

                    res = res.Where(x => x.Id != filter.RefranceInsEmpId);


                    res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    if (final.Any())
                    {
                        foreach (var item in final)
                        {
                            if (item.ToDependents == false)
                            {
                                ToDependentsName = "الموظف";
                                item.DependentName = "لايوجد";
                            }
                            else
                            {
                               
                                   ToDependentsName = "تابع";
                            }
                            Amount += item.Amount;
                            var newRow = new HrInsuranceEmpVM
                            {
                                Id = item.Id,
                                EmpName = item.EmpName,
                                EmpCode = item.EmpCode,
                                ToDependentsName = ToDependentsName,
                                DependentName = item.DependentName,
                                DependentId = item.DependentId,
                                ToDependents = item.ToDependents,
                                ClassId = item.ClassId,
                                ClassName = item.ClassName,
                                Note = item.Note,
                                Amount = item.Amount,
                               RefranceInsEmpId = item.RefranceInsEmpId,

                            };
                            InsuranceList.Add(newRow);
                        }
                        return Ok(await Result<List<HrInsuranceEmpVM>>.SuccessAsync(InsuranceList, ""));

                    }

                    return Ok(await Result<List<HrInsuranceEmpVM>>.SuccessAsync(InsuranceList, localization.GetResource1("NosearchResult")));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

    }
}




        
    

