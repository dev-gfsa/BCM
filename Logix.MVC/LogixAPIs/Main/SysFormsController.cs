using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Main
{
    public class SysFormsController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IFilesHelper filesHelper;

        public SysFormsController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization,
            ISessionHelper session,
            IFilesHelper filesHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.localization = localization;
            this.filesHelper = filesHelper;
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(SysFormDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(329, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                var items = await mainServiceManager.SysFormService.GetAllVW(t => t.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    if (!string.IsNullOrEmpty(filter.Name1))
                        res = res.Where(f => (f.Name1 != null && f.Name1.Contains(filter.Name1)) || (f.Name2 != null && f.Name2.ToLower().Contains(filter.Name1.ToLower())));

                    if (filter.SystemId > 0)
                        res = res.Where(f => f.SystemId != null && f.SystemId.Equals(filter.SystemId));

                    var final = res.ToList();

                    return Ok(await Result<List<SysFormsVw>>.SuccessAsync(final));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysFormsController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Add")]
        public async Task<ActionResult> Add(SysFormDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(329, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                if (obj.FileUploaded != null && obj.FileUploaded.Length > 0)
                {
                    if (obj.FileUploaded.ContentType == "application/pdf")
                    {
                        var addFile = await filesHelper.SaveFile(obj.FileUploaded, "AllFiles/Forms");
                        obj.Url = addFile;
                    }
                    else
                    {
                        return Ok(await Result.FailAsync("خطأ الملف ليس بصيغة PDF"));
                    }
                }

                var add = await mainServiceManager.SysFormService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysFormsController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(329, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.SysFormService.GetForUpdate<SysFormEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysFormsController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(SysFormEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(329, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                if (obj.FileUploaded != null && obj.FileUploaded.Length > 0)
                {
                    if (obj.FileUploaded.ContentType == "application/pdf")
                    {
                        var addFile = await filesHelper.SaveFile(obj.FileUploaded, "AllFiles/Forms");
                        obj.Url = addFile;
                    }
                    else
                    {
                        return Ok(await Result.FailAsync("خطأ الملف ليس بصيغة PDF"));
                    }
                }

                var update = await mainServiceManager.SysFormService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysFormsController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(329, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await mainServiceManager.SysFormService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysFormsController, MESSAGE: {ex.Message}"));
            }
        }

    }
}
