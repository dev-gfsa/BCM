using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Logix.MVC.LogixAPIs.Main
{
    public class SysDynamicAttributeController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IWFServiceManager wfServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IApiDDLHelper ddlHelper;

        public SysDynamicAttributeController(IMainServiceManager mainServiceManager,
            IWFServiceManager wfServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IApiDDLHelper ddlHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.wfServiceManager = wfServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
            this.ddlHelper = ddlHelper;
        }

        [HttpPost("GetAll")]
        public async Task<ActionResult> GetAll(SysScreenDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(1004, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysScreenService.GetAllVW(s => s.Isdel == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAlll SysDynamicAttributeController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(SysScreenDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(1004, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysScreenService.GetAllVW(s => s.Isdel == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    var res = items.Data;

                    if (filter.SystemId > 0)
                        res = res.Where(s => s.SystemId != null && s.SystemId.Equals(filter.SystemId));

                    if (!string.IsNullOrEmpty(filter.ScreenName))
                        res = res.Where(s => s.ScreenName != null && s.ScreenName.Contains(filter.ScreenName));

                    if (!string.IsNullOrEmpty(filter.ScreenName2))
                        res = res.Where(s => s.ScreenName2 != null && s.ScreenName2.ToLower().Contains(filter.ScreenName2.ToLower()));


                    var final = res.ToList();

                    return Ok(await Result<List<SysScreenVw>>.SuccessAsync(final));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysDynamicAttributeController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetScreenDataForAdd")]
        public async Task<ActionResult> GetScreenDataForAdd(long screenId)
        {
            try
            {
                var chk = await permission.HasPermission(1004, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (screenId <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var items = await mainServiceManager.SysScreenService.GetOne(s => s.ScreenId == screenId && s.Isdel == false);
                if (items.Succeeded)
                {
                    SysDynamicAttributeVM obj = new SysDynamicAttributeVM()
                    {
                        ScreenId = items.Data.ScreenId ?? 0,
                        ScreenName = items.Data.ScreenName ?? "",
                        ScreenName2 = items.Data.ScreenName2 ?? "",
                        SystemId = items.Data.SystemId ?? 0
                    };

                    return Ok(await Result<SysDynamicAttributeVM>.SuccessAsync(obj));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetScreenDataForAdd SysDynamicAttributeController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("DDLDynamicAttributeDataType")]
        public async Task<IActionResult> DDLDynamicAttributeDataType()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysDynamicAttributeDataType>>());
                list = await ddlHelper.GetAnyLis<SysDynamicAttributeDataType, int>("Id", (session.Language == 1) ? "DataTypeCaption" : "DataTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in DDLDynamicAttributeDataType SysDynamicAttributeController, MESSAGE: {ex.Message}"));
            }
        }

    }
}
