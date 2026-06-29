using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    //  مباشرة عمل
    public class HRJoinWorkController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRJoinWorkController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrDirectJobFilterDto filter)
        {
            var chk = await permission.HasPermission(434, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrDirectJobFilterDto> resultList = new List<HrDirectJobFilterDto>();
                var BranchesList = session.Branches.Split(',');

                var items = await hrServiceManager.HrDirectJobService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();


                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }

                        if (!string.IsNullOrEmpty(filter.EmpId))
                        {
                            res = res.Where(r => r.EmpId != null && r.EmpId.Equals(filter.EmpId));
                        }
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }

                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                        }

                        if (filter.LocationId != null && filter.LocationId > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location.Equals(filter.LocationId));
                        }

                        if (!string.IsNullOrEmpty(filter.From))
                        {
                            res = res.Where(r => r.DateDirect!=null &&DateHelper.StringToDate1(r.DateDirect) >= DateHelper.StringToDate1(filter.From));
                        }
                        if (!string.IsNullOrEmpty(filter.To))
                        {
                            res = res.Where(r => r.DateDirect!=null &&DateHelper.StringToDate1(r.DateDirect) <= DateHelper.StringToDate1(filter.To));
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new HrDirectJobFilterDto
                            {
                                Id = item.Id,
                                EmpId = item.EmpCode,
                                EmpName = item.EmpName,
                                TypeName = item.TypeName,
                                DepName = item.DepName,
                                DirectDate=item.DateDirect,
                                BraName=item.BraName,
                                LocName=item.LocationName,
                                Note=item.Note,
                            };
                            resultList.Add(newRecord);

                        }
                        return Ok(await Result<List<HrDirectJobFilterDto>>.SuccessAsync(resultList, ""));
                    }

                    return Ok(await Result<List<HrDirectJobFilterDto>>.SuccessAsync(resultList));

                }

                return Ok(await Result<HrDirectJobFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrDirectJobDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(434, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrDirectJobService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRJoinWorkController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(434, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrDirectJobService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HRJoinWorkController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrDirectJobEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(434, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrDirectJobEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrDirectJobService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrDirectJobEditDto>.FailAsync($"====== Exp in Edit HrDirectJobController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(434, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrDirectJobService.GetForUpdate<HrDirectJobEditDto>(Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrDirectJobEditDto>.FailAsync($"====== Exp in HRJoinWorkController getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("EmpIdChanged")]
        public async Task<IActionResult> EmpIdChanged(string EmpId)
        {
            setErrors();
            var chk = await permission.HasPermission(434, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(EmpId))
            {
                return Ok(await Result<HrVacationsVw>.SuccessAsync("there is no id passed"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.GetOne(i => i.EmpId == EmpId && i.Isdel == false);
                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data != null)
                    {

                        var getvacationsData = await hrServiceManager.HrVacationsService.GetOneVW(x => x.IsDeleted == false && x.NeedJoinRequest == true && (x.VacationRdate == null || x.VacationRdate == "") && x.EmpId == checkEmpId.Data.Id);
                        if (getvacationsData.Succeeded)
                        {
                            if (getvacationsData.Data != null)
                            {
                                return Ok(await Result<HrVacationsVw>.SuccessAsync(getvacationsData.Data));


                            }
                           
                        }
                        var item = new HrVacationsVw
                        {
                            EmpName = checkEmpId.Data.EmpName
                        };
                        return Ok(await Result<HrVacationsVw>.SuccessAsync(item));

                    }
                    else
                    {
                        return Ok(await Result<HrVacationsVw>.FailAsync(localization.GetResource1("EmployeeNotFound")));

                    }
                }

                return Ok(await Result<HrVacationsVw>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<HrVacationsVw>.FailAsync($"{exp.Message}"));
            }
        }

    }
}