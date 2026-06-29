using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Logix.MVC.LogixAPIs.HR
{

    // الانتداب 
    public class HRMandateController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRMandateController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrMandateFilterDto filter)
        {
            var chk = await permission.HasPermission(593, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');
                List<HrMandateFilterDto> resultList = new List<HrMandateFilterDto>();
                var items = await hrServiceManager.HrMandateService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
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
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)) || (c.EmpName2 != null && c.EmpName2.ToLower().Contains(filter.EmpName.ToLower())));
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
                        if (filter.JobCategory != null && filter.JobCategory > 0)
                        {
                            res = res.Where(c => c.JobCatagoriesId != null && c.JobCatagoriesId.Equals(filter.JobCategory));
                        }
                        if (filter.MabdateCategory != null && filter.MabdateCategory > 0)
                        {
                            res = res.Where(c => c.CatId != null && c.CatId.Equals(filter.MabdateCategory));
                        }

                        if (!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
                        {
                            res = res.Where(r => r.FromDate != null && r.ToDate != null &&
                            (DateHelper.StringToDate1(r.FromDate) >= DateHelper.StringToDate1(filter.FromDate) &&
                            DateHelper.StringToDate1(r.FromDate) <= DateHelper.StringToDate1(filter.ToDate)) &&
                            (DateHelper.StringToDate1(r.ToDate) >= DateHelper.StringToDate1(filter.FromDate) &&
                            DateHelper.StringToDate1(r.ToDate) <= DateHelper.StringToDate1(filter.ToDate)));
                        }

                        if (!string.IsNullOrEmpty(filter.FromLocation))
                        {
                            res = res.Where(c => (c.FromLocation != null && c.FromLocation.ToLower().Contains(filter.FromLocation.ToLower())) );
                        }
                        if (!string.IsNullOrEmpty(filter.ToLocation))
                        {
                            res = res.Where(c => (c.ToLocation != null && c.ToLocation.ToLower().Contains(filter.ToLocation.ToLower())) );
                        }
                        foreach (var item in res)
                        {
                            var newRecord = new HrMandateFilterDto
                            {
                                Id=item.Id,
                                EmpCode = item.EmpCode,
                                EmpName = item.EmpName,
                                FromDate = item.FromDate,
                                ToDate = item.ToDate,
                                FromLocation = item.FromLocation,
                                ToLocation = item.ToLocation,
                                ActualExpenses=item.ActualExpenses,
                                Note=item.Note,

                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrMandateFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrMandateFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrMandateFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrMandateFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationsFilterDto>.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrMandateAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(593, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrMandateService.AddNewMandate(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add Hr Mandate  Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrCompensatoryVacationEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(593, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrCompensatoryVacationEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrCompensatoryVacationService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrCompensatoryVacationEditDto>.FailAsync($"====== Exp in Hr Mandate Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(593, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrMandateService.GetOneVW(x => x.Id == Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrMandateVw>.FailAsync($"====== Exp in Hr  Mandate Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(593, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrMandateService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete Hr Mandate Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("View")]
        public async Task<IActionResult> View(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(593, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrMandateService.GetOneVW(x => x.Id == Id);
                if (item.Succeeded)
                {
                    if (item.Data.PayrollId > 0)
                    {
                        var getPayPayroll = await hrServiceManager.HrPayrollService.GetOne(x=>x.MsId== item.Data.PayrollId&&x.IsDeleted==false);
                        if (getPayPayroll.Data != null)
                        {
                            return Ok(await Result<HrMandateVw>.SuccessAsync(item.Data, $"تم تحويل الانتداب الى مسير انتداب برقم  {item.Data.PayrollId} "));
                        }
                    }
                    return Ok(item);

                }
                return Ok(await Result<HrMandateVw>.FailAsync(item.Status.message));

            }
            catch (Exception ex)
            {
                return Ok(await Result<HrMandateVw>.FailAsync($"====== Exp in Hr  Mandate Controller getById, MESSAGE: {ex.Message}"));
            }
        }
    }
}