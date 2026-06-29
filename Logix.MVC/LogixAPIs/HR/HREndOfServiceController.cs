using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{

    //   إنهاء الخدمة للموظفين
    public class HREndOfServiceController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HREndOfServiceController(IHrServiceManager hrServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrLeaveFilterDto filter)
        {
            var chk = await permission.HasPermission(263, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');
                List<HrLeaveFilterDto> resultList = new List<HrLeaveFilterDto>();
                var items = await hrServiceManager.HrLeaveService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString())&&e.FacilityId==session.FacilityId);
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
                        if (!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
                        {
                            res = res.Where(r => r.LeaveDate != null &&
                            (DateHelper.StringToDate1(r.LeaveDate) >= DateHelper.StringToDate1(filter.FromDate)) &&
                           (DateHelper.StringToDate1(r.LeaveDate) <= DateHelper.StringToDate1(filter.ToDate))
                           );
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
                        if (filter.LeaveType != null && filter.LeaveType > 0)
                        {
                            res = res.Where(c => c.LeaveType != null && c.LeaveType.Equals(filter.LeaveType));
                        }


                        foreach (var item in res)
                        {
                            var newRecord = new HrLeaveFilterDto
                            {

                                Id = item.Id,
                                EmpCode = item.EmpCode,
                                EmpName = item.EmpName,
                                BranchName = item.BraName,
                                DepName = item.DepName,
                                LocationName = item.LocationName,
                                LeaveDate = item.LeaveDate,
                                TypeName = item.TypeName,
                                WorkYear = item.WorkYear,


                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrLeaveFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrLeaveFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrLeaveFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrLeaveFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrLeaveFilterDto>.FailAsync(ex.Message));
            }
        }
       
        
        
        //[HttpPost("Add")]
        //public async Task<ActionResult> Add(HrVisaDto obj)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(263, PermissionType.Add);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (!ModelState.IsValid || obj.VisaType <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

        //        var add = await hrServiceManager.HrVisaService.Add(obj);
        //        return Ok(add);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Add Hr Visa  Controller, MESSAGE: {ex.Message}"));
        //    }
        //}

        //[HttpPost("Edit")]
        //public async Task<ActionResult> Edit(HrVisaEditDto obj)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(263, PermissionType.Edit);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (!ModelState.IsValid || obj.VisaType <= 0)
        //            return Ok(await Result<HrVisaEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

        //        var update = await hrServiceManager.HrVisaService.Update(obj);
        //        return Ok(update);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result<HrVisaEditDto>.FailAsync($"====== Exp in Hr Visa Controller getById, MESSAGE: {ex.Message}"));
        //    }
        //}

        //[HttpGet("GetById")]
        //public async Task<IActionResult> Edit(long Id)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(263, PermissionType.Edit);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (Id <= 0)
        //        {
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
        //        }

        //        var item = await hrServiceManager.HrVisaService.GetOneVW(x => x.Id == Id);
        //        return Ok(item);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result<HrTicketVw>.FailAsync($"====== Exp in Hr  Visa Controller getById, MESSAGE: {ex.Message}"));
        //    }
        //}

        //[HttpGet("Delete")]
        //public async Task<IActionResult> Delete(long id)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(263, PermissionType.Delete);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (id <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

        //        var delete = await hrServiceManager.HrVisaService.Remove(id);
        //        return Ok(delete);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Delete Hr Visa Controller, MESSAGE: {ex.Message}"));
        //    }
        //}
    }
}