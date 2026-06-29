using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Result = Logix.Application.Wrapper.Result;

namespace Logix.MVC.LogixAPIs.HR
{

    //   التأخيرات
    public class HRDelayController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;


        public HRDelayController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization, IApiDDLHelper ddlHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.localization = localization;
            this.ddlHelper = ddlHelper;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }

        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrDelayFilterDto filter)
        {
            var chk = await permission.HasPermission(177, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');

                List<HrDelayFilterDto> resultList = new List<HrDelayFilterDto>();
                var items = await hrServiceManager.HrDelayService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.EmpId))
                        {
                            res = res.Where(r => r.EmpCode != null && r.EmpCode.Equals(filter.EmpId));
                        }
                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)));
                        }
                        if (filter.LocationId != null && filter.LocationId > 0)
                        {
                            res = res.Where(c => c.Location != null && c.Location == filter.LocationId);
                        }
                        if (filter.TypeId != null && filter.TypeId > 0)
                        {
                            res = res.Where(c => c.TypeId != null && c.TypeId == filter.TypeId);
                        }
                        if (filter.BranchId != null && filter.BranchId > 0)
                        {
                            res = res.Where(c => c.BranchId != null && c.BranchId == filter.BranchId);
                        }

                        if (!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
                        {
                            res = res.Where(r => r.DelayDate != null && DateHelper.StringToDate1(r.DelayDate) >= DateHelper.StringToDate1(filter.FromDate) && DateHelper.StringToDate1(r.DelayDate) <= DateHelper.StringToDate1(filter.ToDate));
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new HrDelayFilterDto
                            {
                                Id = item.Id,
                                EmpName = item.EmpName,
                                EmpId = item.EmpCode,
                                Note = item.Note,
                                DeptName = item.DepName,
                                LocationName = item.LocationName,
                                DelayDate = item.DelayDate,
                                DelayTime = item.DelayTime.ToString(),
                                TypeName = item.TypeId == 2 ? "تقصير" : (item.TypeId == 1 ? "تاخير" : ""),
                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrDelayFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrDelayFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrDelayFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrDelayFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrDelayFilterDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(177, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrDelayService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HR delay Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("DeleteAllSelected")]
        public async Task<IActionResult> DeleteAllSelected(List<long> id)
        {
            try
            {
                var chk = await permission.HasPermission(177, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!id.Any())
                    return Ok(await Result.FailAsync($"قم بتحديد السجلات المراد حذفها"));

                var delete = await hrServiceManager.HrDelayService.DeleteAllSelected(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HR delay Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrDelayDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(177, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrDelayDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                
                if (obj.EmpId<=0|| obj.TypeId<=0)
                    return Ok(await Result<HrDelayDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                
                var add = await hrServiceManager.HrDelayService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrDelayDto>.FailAsync($"====== Exp in Add HR   Delay Controller  Add Method, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("DelayNonCheckout")]
        public async Task<ActionResult> DelayNonCheckout(HrDelayNonCheckoutDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(177, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrDelayNonCheckoutDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrDelayService.DelayNonCheckout(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrDelayNonCheckoutDto>.FailAsync($"====== Exp in Add HR   Delay Controller  Add Method, MESSAGE: {ex.Message}"));
            }
        }



        [HttpGet("DDLType")]
        public async Task<IActionResult> DDLType()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "0", Text = "الكل" });
                lististItems.Insert(1, new SelectListItem
                { Value = "1", Text = "تأخير" });
                lististItems.Insert(2, new SelectListItem
                { Value = "2", Text = "تقصير" });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }
    }
}