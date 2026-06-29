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

    //   التذاكر 
    public class HRTicketController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRTicketController(IHrServiceManager hrServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrTicketFilterDto filter)
        {
            var chk = await permission.HasPermission(594, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');
                List<HrTicketFilterDto> resultList = new List<HrTicketFilterDto>();
                var items = await hrServiceManager.HrTicketService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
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
                        if (!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
                        {
                            res = res.Where(r => r.TicketDate != null &&
                            (DateHelper.StringToDate1(r.TicketDate) >= DateHelper.StringToDate1(filter.FromDate)) &&
                           (DateHelper.StringToDate1(r.TicketDate) <= DateHelper.StringToDate1(filter.ToDate))
                           );
                        }
                        if (!string.IsNullOrEmpty(filter.TicketNo))
                        {
                            res = res.Where(c => (c.TicketNo != null && c.TicketNo.Contains(filter.TicketNo)));
                        }
                        if (filter.IsBillable != null && filter.IsBillable > 0)
                        {
                            res = res.Where(c => c.IsBillable != null && c.IsBillable.Equals(filter.IsBillable));
                        }
                        if (filter.DeptId != null && filter.DeptId > 0)
                        {
                            res = res.Where(c => c.DeptId != null && c.DeptId.Equals(filter.DeptId));
                        }
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId.Equals(filter.BranchId));
                        }
                        if (filter.LocationId != null && filter.LocationId > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location.Equals(filter.LocationId));
                        }
                        foreach (var item in res)
                        {
                            var newRecord = new HrTicketFilterDto
                            {

                                Id = item.Id,
                                EmpCode = item.EmpCode,
                                EmpName = item.EmpName,
                                billableName = session.Language == 1 ? item.IsBillableName : item.IsBillableName2,
                                TicketDate = item.TicketDate,
                                TicketNo = item.TicketNo,
                                TicketCount = item.TicketCount,
                                TicketAmount = item.TicketAmount,

                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrTicketFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrTicketFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrTicketFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrTicketFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationsFilterDto>.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrTicketDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(594, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrTicketService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add Hr Ticket  Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrTicketEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(594, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrTicketEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrTicketService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrTicketEditDto>.FailAsync($"====== Exp in Hr Ticket Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(594, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrTicketService.GetOneVW(x => x.Id == Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrTicketVw>.FailAsync($"====== Exp in Hr  Ticket Controller getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(594, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrTicketService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete Hr Ticket Controller, MESSAGE: {ex.Message}"));
            }
        }
    }
}