using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Logix.MVC.LogixAPIs.HR
{
    //  الاجازات التعويضية
    public class HRCompensatoryVacationController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRCompensatoryVacationController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
            var chk = await permission.HasPermission(1788, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');
                List<HrVacationsFilterDto> resultList = new List<HrVacationsFilterDto>();
                var items = await hrServiceManager.HrCompensatoryVacationService.GetAllVW(e => e.IsDeleted == false&& BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }
                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                        }
                        if (filter.VacationTypeId != null && filter.VacationTypeId > 0)
                        {
                            res = res.Where(c => c.VacationTypeId != null && c.VacationTypeId.Equals(filter.VacationTypeId));
                        }
                        if (filter.LocationId != null && filter.LocationId > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location.Equals(filter.LocationId));
                        }

                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)) || (c.EmpName2 != null && c.EmpName2.ToLower().Contains(filter.EmpName.ToLower())));
                        }

                        if (!string.IsNullOrEmpty(filter.EmpCode))
                        {
                            res = res.Where(r => r.EmpCode != null && r.EmpCode.Equals(filter.EmpCode));
                        }
                        if (!string.IsNullOrEmpty(filter.StartDate)&& !string.IsNullOrEmpty(filter.EndDate))
                        {
                            res = res.Where(r => r.VacationSdate != null && r.VacationEdate != null &&
                            (DateHelper.StringToDate1(r.VacationSdate) >= DateHelper.StringToDate1(filter.StartDate) && DateHelper.StringToDate1(r.VacationSdate) <= DateHelper.StringToDate1(filter.EndDate)) &&
                            (DateHelper.StringToDate1(r.VacationEdate) >= DateHelper.StringToDate1(filter.StartDate) && DateHelper.StringToDate1(r.VacationEdate) <= DateHelper.StringToDate1(filter.EndDate)));
                        }
                        foreach (var item in res)
                        {
                            var newRecord = new HrVacationsFilterDto
                            {
                                VacationId = item.CompensatoryId,
                                EmpCode = item.EmpCode,
                                EmpName = item.EmpName,
                                BraName = item.BraName,
                                DeptName = item.DepName,
                                LocationName = item.LocationName,
                                VacationTypeName=item.VacationTypeName,
                                StartDate=item.VacationSdate,
                                EndDate=item.VacationEdate,
                                VacationAccountDay=item.VacationAccountDay
                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrVacationsFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrVacationsFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrVacationsFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrVacationsFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationsFilterDto>.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrCompensatoryVacationAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1788, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrCompensatoryVacationService.AddNewHrCompensatoryVacation(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add Hr Compensatory Vacation Service Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrCompensatoryVacationEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1788, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrCompensatoryVacationEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrCompensatoryVacationService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrCompensatoryVacationEditDto>.FailAsync($"====== Exp in Hr Compensatory Vacation Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(1788, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrCompensatoryVacationService.GetOneVW(x => x.CompensatoryId == Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrNoteEditDto>.FailAsync($"====== Exp in Hr Compensatory Vacation Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1788, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrCompensatoryVacationService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete Hr CompensatoryVacation Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("CompensatoryVacationApprove")]
        public async Task<IActionResult> CompensatoryVacationApprove(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(1788, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrCompensatoryVacationService.CompensatoryVacationApprove(Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrNoteEditDto>.FailAsync($"====== Exp in Hr Compensatory Vacation Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetDaysClick")]
        public async Task<IActionResult> GetDaysClick(string SDate,string EDate,int VacationTypeId)
        {
            try
            {
                var chk = await permission.HasPermission(1788, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (string.IsNullOrEmpty(SDate)|| string.IsNullOrEmpty(EDate))
                    return Ok(await Result.FailAsync("يجب ادخال تاريخ بداية ونهاية الاجازة "));

                var getCount = await hrServiceManager.HrCompensatoryVacationService.GetVacationDaysCount(SDate,EDate,VacationTypeId);
                return Ok(getCount);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp ::::: in  GetDaysClick in HrCompensatoryVacationController, MESSAGE: {ex.Message}"));
            }
        }
    }
}