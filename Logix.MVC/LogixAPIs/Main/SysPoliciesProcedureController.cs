using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Main
{
    public class SysPoliciesProcedureController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IFilesHelper filesHelper;

        public SysPoliciesProcedureController(IMainServiceManager mainServiceManager,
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
        public async Task<IActionResult> Search(SysPoliciesProcedureFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(934, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysPoliciesProcedureService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    if (!string.IsNullOrEmpty(filter.Name))
                        res = res.Where(t => (!string.IsNullOrEmpty(t.Name) && t.Name.Contains(filter.Name)) || (!string.IsNullOrEmpty(t.Name2) && t.Name2.ToLower().Contains(filter.Name.ToLower())));

                    if (filter.TypeId > 0)
                        res = res.Where(r => r.TypeId != null && r.TypeId.Equals(filter.TypeId));


                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => (c.Name != null && c.Name.Contains(filter.Name)) || (c.Name2 != null && c.Name2.ToLower().Contains(filter.Name.ToLower())));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<SysPoliciesProceduresVw>>.SuccessAsync(final));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search SysPoliciesProcedureController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetSysGroups")]
        public async Task<IActionResult> GetSysGroups()
        {
            try
            {
                var sysGroups = await mainServiceManager.SysGroupService.GetAll(g => g.IsDeleted == false);
                if (sysGroups.Succeeded)
                {
                    List<SysGroupVM> list = new List<SysGroupVM>();
                    foreach (var item in sysGroups.Data)
                    {
                        var sysgroupVM = new SysGroupVM { GroupId = item.GroupId ?? 0, GroupName = item.GroupName };
                        list.Add(sysgroupVM);
                    }
                    return Ok(await Result<List<SysGroupVM>>.SuccessAsync(list));
                }
                return Ok(sysGroups);
            }
            catch(Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetSysGroups SysPoliciesProcedureController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(SysPoliciesProcedureDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(934, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                //string grpId = "";
                //foreach (var sysGroup in obj.SysGroupsList)
                //{
                //    if (sysGroup.IsSelected)
                //        grpId += sysGroup.GroupId + ",";
                //}

                ////remove the last comma "," from groupId
                //if (!string.IsNullOrEmpty(grpId))
                //    grpId = grpId.Remove(grpId.Length - 1);

                //obj.SysPoliciesProcedureDto.GroupsId = grpId;

                //save file and take its url
                //if (obj.SysPoliciesProcedureDto.FileUpload != null)
                //{
                //    var saveFile = await filesHelper.SaveFile(obj.SysPoliciesProcedureDto.FileUpload, "AllFiles");
                //    obj.SysPoliciesProcedureDto.FileUrl = saveFile;
                //}

                var add = await mainServiceManager.SysPoliciesProcedureService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add SysPoliciesProcedureController, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(934, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                ////get all sysGroups.. for grant premission checkboxes in the view
                //var sysGroups = await mainServiceManager.SysGroupService.GetAll(g => g.IsDeleted == false);
                //if (!sysGroups.Succeeded)
                //{
                //    return Ok(await Result.FailAsync($"{sysGroups.Status.message}"));
                //}

                //var getItem = await mainServiceManager.SysPoliciesProcedureService.GetForUpdate<SysPoliciesProcedureEditDto>(id);
                //if (!getItem.Succeeded)
                //{
                //    return Ok(await Result.FailAsync($"{getItem.Status.message}"));
                //}

                //var groupsId = getItem.Data.GroupsId;

                ////this array will save the split of 'groupsId'; beacuse this field in DB save data as '1,2,5,...'
                //string[] groupsIdArray = Array.Empty<string>();

                //if (groupsId != null)
                //{
                //    groupsIdArray = groupsId.Split(',');
                //}

                //var obj = new SysPoliciesProcedureEditVM();
                //foreach (var item in sysGroups.Data)
                //{
                //    //if this "sysPolicyProcedure" contains groupId of current item,we must display 'checked' checkbox for this group
                //    var sysgroupVM = new SysGroupVM { GroupId = item.GroupId ?? 0, GroupName = item.GroupName, IsSelected = (groupsIdArray.Contains(item.GroupId.ToString())) };
                //    obj.SysGroupsList.Add(sysgroupVM);
                //}
                //obj.SysPoliciesProcedureEditDto = getItem.Data;
                //return Ok(obj);

                var getItem = await mainServiceManager.SysPoliciesProcedureService.GetForUpdate<SysPoliciesProcedureEditDto>(id);
                return Ok(getItem);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit SysPoliciesProcedureController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(SysPoliciesProcedureEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(934, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                ////save groups id
                //string grpId = "";
                //foreach (var sysGroup in obj.SysGroupsList)
                //{
                //    if (sysGroup.IsSelected)
                //        grpId += sysGroup.GroupId + ",";
                //}
                ////remove the last comma "," from groupId
                //if (!string.IsNullOrEmpty(grpId))
                //    grpId = grpId.Remove(grpId.Length - 1);

                //obj.SysPoliciesProcedureEditDto.GroupsId = grpId;

                ////save file and take its url
                //if (obj.SysPoliciesProcedureEditDto.FileUpload != null)
                //{
                //    var saveFile = await filesHelper.SaveFile(obj.SysPoliciesProcedureEditDto.FileUpload, "AllFiles");
                //    obj.SysPoliciesProcedureEditDto.FileUrl = saveFile;
                //}

                //update object
                var update = await mainServiceManager.SysPoliciesProcedureService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit SysPoliciesProcedureController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(934, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await mainServiceManager.SysPoliciesProcedureService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete SysPoliciesProcedureController, MESSAGE: {ex.Message}"));
            }
        }
    }
}
