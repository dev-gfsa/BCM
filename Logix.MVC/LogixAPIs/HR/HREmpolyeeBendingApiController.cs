using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Runtime.CompilerServices;

namespace Logix.MVC.LogixAPIs.HR
{
    //الموظفين تحت الاجراء
    public class HREmpolyeeBendingApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;

        public HREmpolyeeBendingApiController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, IDDListHelper listHelper, ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.listHelper = listHelper;
            this.localization = localization;   
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(601, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                List<HrEmployeeBendingVM> EmployeeBendingList = new List<HrEmployeeBendingVM>();

                var BranchesList = session.Branches.Split(',');
                var getAllEmployees = await hrServiceManager.HrEmployeeService.GetAllVW(x => x.Isdel == false && x.IsDeleted == false &&x.StatusId==10&& BranchesList.Contains(x.BranchId.ToString()));
                if(getAllEmployees.Succeeded && getAllEmployees.Data.Any())
                {
                    var acivityItems = await mainServiceManager.SysActivityLogService.GetAll(a => a.TableId == 7);

                    if (acivityItems.Succeeded && acivityItems.Data.Any())
                    {
                        var acivityItemsTablePrimarykey = acivityItems.Data.Select(a => a.TablePrimarykey).ToList();
                        var allEmployee = getAllEmployees.Data.Where(e => acivityItemsTablePrimarykey.Contains(e.Id));

                        if(allEmployee.Any())
                        {
                            foreach (var item in allEmployee)
                            {
                                var hrEmployeeBendingVw = new HrEmployeeBendingVM
                                {
                                    Id = item.Id,
                                    EmpId = item.EmpId,
                                    EmpName = item.EmpName,
                                    EmpName2 = item.EmpName2,
                                    BraName = item.BraName,
                                    ByName = item.ByName,
                                    ContractDate = item.ContractData,
                                    ContractExpiryDate = item.ContractExpiryDate,
                                    IdNo = item.IdNo,
                                    DepName = item.DepName,
                                    LocationName = item.LocationName,
                                    ReasonStatus = item.ReasonStatus,
                                    StatusName = item.StatusName,
                                    theDate = item.CreatedOn == null ? item.ModifiedOn.ToString() : item.CreatedOn.ToString()
                                };
                                EmployeeBendingList.Add(hrEmployeeBendingVw);

                            }
                        }
                    }


                }
                return Ok(await Result<List<HrEmployeeBendingVM>>.SuccessAsync(EmployeeBendingList.ToList()));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrEmployeeBendingFilterVM filter)
        {
            var chk = await permission.HasPermission(601, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrEmployeeBendingVM> EmployeeBendingList = new List<HrEmployeeBendingVM>();

                var BranchesList = session.Branches.Split(',');
                var getAllEmployees = await hrServiceManager.HrEmployeeService.GetAllVW(x => x.Isdel == false && x.IsDeleted == false && x.StatusId == 10 && BranchesList.Contains(x.BranchId.ToString()));
                if (getAllEmployees.Succeeded && getAllEmployees.Data.Any())
                {
                    var acivityItems = await mainServiceManager.SysActivityLogService.GetAll(a => a.TableId == 7);

                    if (acivityItems.Succeeded && acivityItems.Data.Any())
                    {
                        var acivityItemsTablePrimarykey = acivityItems.Data.Select(a => a.TablePrimarykey).ToList();
                        var allEmployee = getAllEmployees.Data.Where(e => acivityItemsTablePrimarykey.Contains(e.Id));

                        if (allEmployee.Any())
                        {
                            var res = allEmployee.AsQueryable();
                            if (filter == null)
                            {
                                foreach (var item in allEmployee)
                                {
                                    var hrEmployeeBendingVw = new HrEmployeeBendingVM
                                    {
                                        Id = item.Id,
                                        EmpId = item.EmpId,
                                        EmpName = item.EmpName,
                                        EmpName2 = item.EmpName2,
                                        BraName = item.BraName,
                                        ByName = item.ByName,
                                        ContractDate = item.ContractData,
                                        ContractExpiryDate = item.ContractExpiryDate,
                                        IdNo = item.IdNo,
                                        DepName = item.DepName,
                                        LocationName = item.LocationName,
                                        ReasonStatus = item.ReasonStatus,
                                        StatusName = item.StatusName,
                                        theDate = item.CreatedOn == null ? item.ModifiedOn.ToString() : item.CreatedOn.ToString()
                                    };
                                    EmployeeBendingList.Add(hrEmployeeBendingVw);

                                }
                                return Ok(await Result<List<HrEmployeeBendingVM>>.SuccessAsync(EmployeeBendingList, ""));

                            }
                            if (filter.BranchId != null && filter.BranchId > 0)
                            {
                                res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                            }
                            else
                            {
                                res = res.Where(c => BranchesList.Contains(c.BranchId.ToString()));


                            }

                            if (filter.JobTypeId != null && filter.JobTypeId > 0)
                            {
                                res = res.Where(c => c.JobId != null && c.JobId.Equals(filter.JobTypeId));
                            }

                            if (filter.FacilityId != null && filter.FacilityId > 0)
                            {
                                res = res.Where(c => c.FacilityId != null && c.FacilityId.Equals(filter.FacilityId));
                            }
                            if (!string.IsNullOrEmpty(filter.EmpName))
                            {
                                res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)) || (c.EmpName2 != null && c.EmpName2.ToLower().Contains(filter.EmpName.ToLower())));
                            }
                            if (filter.NationalityId != null && filter.NationalityId > 0)
                            {
                                res = res.Where(c => c.NationalityId != null && c.NationalityId.Equals(filter.NationalityId));
                            }
                            if (filter.JobNameId != null && filter.JobNameId > 0)
                            {
                                res = res.Where(c => c.JobNo != null && c.JobNo.Equals(filter.JobNameId.ToString()));
                            }
                            if (filter.DeptId != null && filter.DeptId > 0)
                            {
                                res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                            }
                            if (!string.IsNullOrEmpty(filter.BorderID))
                            {
                                res = res.Where(c => c.EntryNo != null && c.EntryNo.Contains(filter.BorderID));
                            }
                            if (filter.LocationProjectId != null && filter.LocationProjectId > 0)
                            {
                                res = res.Where(c => c.Location != null && c.Location.Equals(filter.LocationProjectId));
                            }
                            if (!string.IsNullOrEmpty(filter.PassportID))
                            {
                                res = res.Where(c => c.PassportNo != null && c.PassportNo.Contains(filter.PassportID));
                            }
                            if (filter.SponsorsID != null && filter.SponsorsID > 0)
                            {
                                res = res.Where(c => c.SponsorsId != null && c.SponsorsId.Equals(filter.SponsorsID));
                            }
                            foreach (var item in res)
                            {
                                var hrEmployeeBendingVw = new HrEmployeeBendingVM
                                {
                                    Id = item.Id,
                                    EmpId = item.EmpId,
                                    EmpName = item.EmpName,
                                    EmpName2 = item.EmpName2,
                                    BraName = item.BraName,
                                    ByName = item.ByName,
                                    ContractDate = item.ContractData,
                                    ContractExpiryDate = item.ContractExpiryDate,
                                    IdNo = item.IdNo,
                                    DepName = item.DepName,
                                    LocationName = item.LocationName,
                                    ReasonStatus = item.ReasonStatus,
                                    StatusName = item.StatusName,
                                    theDate = item.CreatedOn == null ? item.ModifiedOn.ToString() : item.CreatedOn.ToString()
                                };
                                EmployeeBendingList.Add(hrEmployeeBendingVw);

                            }
                            return Ok(await Result<List<HrEmployeeBendingVM>>.SuccessAsync(EmployeeBendingList, ""));

                        }
                    }


                }
                return Ok(EmployeeBendingList);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpPost("ChanhgeStatus")]
        public async Task<IActionResult> ChanhgeStatus(int StatusId,List<long> employeesId)
        {
            setErrors();
            var chk = await permission.HasPermission(601, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (!employeesId.Any()||StatusId<=0)
            {
                return Ok(Result.SuccessAsync());
            }

            try
            {
                var getItem = await mainServiceManager.InvestEmployeeService.ChangeEmployeesStatus(StatusId, employeesId);
                if (getItem.Succeeded)
                {
                    return Ok(getItem);
                }
                return Ok(Result<bool>.FailAsync(getItem.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(Result<bool>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }


    }
}