using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IRepositories;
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
    public class RPInsuranceEmpController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IMainRepositoryManager mainRepositoryManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IHrArchiveFilesDetailService hrArchiveFilesDetailService;

        public RPInsuranceEmpController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            IMainRepositoryManager mainRepositoryManager,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IHrServiceManager hrServiceManager,
            IAccServiceManager accServiceManager,
            IHrArchiveFilesDetailService hrArchiveFilesDetailService
            )
        {
            this.mainServiceManager = mainServiceManager;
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
        //[HttpGet("GetAll")]
        //public async Task<IActionResult> GetAll()
        //{

        //    try
        //    {
        //        var items = await hrServiceManager.HrInsuranceService.GetAll(e => e.IsDeleted == false);
        //        if (items.Succeeded)
        //        {
        //            var res = items.Data.AsQueryable();
        //            res = res.OrderBy(e => e.Id);
        //            return Ok(await Result<List<HrInsuranceDto>>.SuccessAsync(res.ToList(), items.Status.message));
        //        }
        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}

        [HttpPost("Search")]

        public async Task<IActionResult> Search(HrInsuranceEmpfilterRPDto filter)
        {
            List<HrInsuranceEmpResulteDto> InsuranceList = new List<HrInsuranceEmpResulteDto>();

            var chk = await permission.HasPermission(1254, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                decimal? Amount = 0;
                var BranchesList = session.Branches.Split(',');

                var items = await hrServiceManager.HrInsuranceEmpService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded && items.Data != null)
                {

                    var res = items.Data.AsQueryable();
                    var RefranceInsEmpID = await hrServiceManager.HrInsuranceEmpService.GetAll(x => x.RefranceInsEmpId);


                    res = res.Where(x =>!RefranceInsEmpID.Data.Contains(x.Id));

                    if (filter.StatusId != null && filter.StatusId > 0)
                    {
                        res = res.Where(x => x.StatusId == filter.StatusId);

                    }

                    if (filter.ClassId != null && filter.ClassId > 0)
                    {
                        res = res.Where(x => x.ClassId == filter.ClassId);

                    }
                    if (filter.EmpId != null && filter.EmpId > 0)
                    {
                        var Employees = await mainServiceManager.InvestEmployeeService.GetOne(e => e.EmpId == filter.EmpId.ToString() && e.IsDeleted == false);

                        if (Employees == null)
                        {
                            return Ok(await Result<HrInsuranceEmpfilterRPDto>.FailAsync("  الموظف غير موجود في قائمة الموظفين"));

                        }
                        res = res.Where(x => x.EmpId == Employees.Data.Id);

                    }
                    if (filter.PolicyId != null && filter.PolicyId > 0)
                    {
                        res = res.Where(x => x.PolicyId == filter.PolicyId);

                    }
                    if (filter.DeptId != null && filter.DeptId > 0)
                    {
                        res = res.Where(x => x.DeptId == filter.DeptId);

                    }
                    if (filter.Location != null && filter.Location > 0)
                    {
                        res = res.Where(x => x.Location == filter.Location);

                    }
                    if (filter.InsuranceType != null && filter.InsuranceType > 0)
                    {
                        res = res.Where(x => x.InsuranceType == filter.InsuranceType);

                    }
                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(x => x.BranchId == filter.BranchId);

                    }
                    if (!String.IsNullOrEmpty(filter.StartDate))
                    {
                        res = res.Where(x => DateHelper.StringToDate1(x.InsuranceDate) >= DateHelper.StringToDate1(filter.StartDate));
                    }
                    if (!String.IsNullOrEmpty(filter.EndDate))
                    {
                        res = res.Where(x => DateHelper.StringToDate1(x.InsuranceDate) <= DateHelper.StringToDate1(filter.EndDate));
                    }



                    //res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    if (final.Any())
                    {
                        foreach (var item in final)
                        {
                            Amount+=item.Amount;
                              var newRow = new HrInsuranceEmpResulteDto
                              {
                               
                                EmpCode=item.EmpCode,
                                EmpName=item.EmpName,
                                CreatedOn=item.CreatedOn,
                                DependentName=item.DependentName,
                                DepName=item.DepName,
                                LocationName=item.LocationName,
                                StatusName=item.StatusName,
                                PolicyCode=item.PolicyCode,
                                ClassName=item.ClassName,
                                Amount=item.Amount,
                            };

                            InsuranceList.Add(newRow);
                        }
                        return Ok(await Result<List<HrInsuranceEmpResulteDto>>.SuccessAsync(InsuranceList, ""));

                    }

                    return Ok(await Result<List<HrInsuranceEmpResulteDto>>.SuccessAsync(InsuranceList, localization.GetResource1("NosearchResult")));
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