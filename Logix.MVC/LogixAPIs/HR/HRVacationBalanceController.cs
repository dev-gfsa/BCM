using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{

    //     الرصيد الافتتاحي للإجازات
    public class HRVacationBalanceController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRVacationBalanceController(IHrServiceManager hrServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
        {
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
        public async Task<IActionResult> Search(HrVacationBalanceFilterDto filter)
        {
            var chk = await permission.HasPermission(175, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');
                List<HrVacationBalanceFilterDto> resultList = new List<HrVacationBalanceFilterDto>();
                var items = await hrServiceManager.HrVacationBalanceService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {

                        var res = items.Data.AsQueryable();
                        if (!string.IsNullOrEmpty(filter.EmpCode))
                        {
                            res = res.Where(c => c.EmpCode != null && c.EmpCode == filter.EmpCode);
                        }
                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)));
                        }
                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                        }
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }
                        if (filter.Location != null && filter.Location > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location.Equals(filter.Location));
                        }
                        if (filter.VacationTypeId != null && filter.VacationTypeId > 0)
                        {
                            res = res.Where(c => c.VacationTypeId != null && c.VacationTypeId.Equals(filter.VacationTypeId));
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new HrVacationBalanceFilterDto
                            {

                                Id = item.VacBalanceId,
                                EmpCode = item.EmpCode,
                                EmpName = item.EmpName,
                                LocationName = item.LocationName,
                                LocationName2 = item.LocationName2,
                                DepName = item.DepName,
                                DepName2 = item.DepName2,
                                BraName = item.BraName,
                                BraName2 = item.BraName2,   
                                StartDate = item.StartDate,
                                VacationBalance = item.VacationBalance,
                                Note = item.Note,
                                VacationTypeName = item.VacationTypeName,   
                                VacationTypeName2 = item.VacationTypeName2,
                

                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrVacationBalanceFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrVacationBalanceFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrVacationBalanceFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrVacationBalanceFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationBalanceFilterDto>.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrVacationBalanceDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(175, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrVacationBalanceService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add Hr VacationBalance  Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrVacationBalanceEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(175, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrVacationBalanceEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrVacationBalanceService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationBalanceEditDto>.FailAsync($"====== Exp in Hr VacationBalance Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(175, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrVacationBalanceService.GetOneVW(x => x.VacBalanceId == Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationBalanceVw>.FailAsync($"====== Exp in Hr VacationBalance Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(175, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrVacationBalanceService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete Hr VacationBalance Controller, MESSAGE: {ex.Message}"));
            }
        }
    }
}