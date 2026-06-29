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
    // ملاحظات على الموظفين 
    public class HRNotesController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRNotesController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrNoteFilterDto filter)
        {
            var chk = await permission.HasPermission(262, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrNoteFilterDto> resultList = new List<HrNoteFilterDto>();
                var BranchesList = session.Branches.Split(',');
                var items = await hrServiceManager.HrNoteService.GetAllVW(e => e.IsDeleted == false && BranchesList.Contains(e.BranchId.ToString()));
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        var res = items.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.EmpCode))
                        {
                            res = res.Where(r => r.EmpCode != null && r.EmpCode.Equals(filter.EmpCode));
                        }
                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(c => (c.EmpName != null && c.EmpName.Contains(filter.EmpName)));
                        }
                        foreach (var item in res)
                        {
                            var newRecord = new HrNoteFilterDto
                            {
                              EmpName = item.EmpName,
                              EmpId=item.EmpId.ToString(),
                              NoteDate = item.NoteDate,
                              NoteId = item.NoteId,
                              NoteText=item.NoteText,   
                              EmpCode=item.EmpCode, 
                            };
                            resultList.Add(newRecord);
                        }
                        if(resultList.Any())
                        return Ok(await Result<List<HrNoteFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrNoteFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrNoteFilterDto>>.SuccessAsync(resultList,localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrNoteFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrNoteFilterDto>.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrNoteDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(262, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await hrServiceManager.HrNoteService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add HRNoteController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrNoteEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(262, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrNoteEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await hrServiceManager.HrNoteService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrNoteEditDto>.FailAsync($"====== Exp in Edit HrNoteController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long NoteId)
        {
            try
            {
                var chk = await permission.HasPermission(262, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (NoteId <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrNoteService.GetOneVW(x=>x.NoteId== NoteId);
                if (item.Succeeded)
                {
                    if (item.Data != null)
                    {
                        var result = new HrNoteEditDto
                        {
                            EmpId = item.Data.EmpId,
                            NoteId = item.Data.NoteId,
                            EmpCode = item.Data.EmpCode,
                            NoteDate = item.Data.NoteDate,
                            NoteText = item.Data.NoteText,
                        };
                        return Ok(await Result <HrNoteEditDto>.SuccessAsync(result));
                    }
                }
                return Ok(await Result<HrNoteEditDto>.FailAsync(item.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrNoteEditDto>.FailAsync($"====== Exp in HRNoteController getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(262, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrNoteService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HRNotesController, MESSAGE: {ex.Message}"));
            }
        }
    }
}