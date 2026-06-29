using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    public class HRNotificationsTypeApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;

        public HRNotificationsTypeApiController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, IDDListHelper listHelper)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.listHelper = listHelper;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }

        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrNotificationsTypeFilterDto filter)
        {
            var chk = await permission.HasPermission(1473, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await hrServiceManager.HrNotificationsTypeService.GetAllVW(e => e.IsDeleted == false && e.FacilityId == session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    if (filter.IsActive != null)
                    {
                        res = res.Where(c => c.IsActive != null && c.IsActive.Equals(filter.IsActive));
                    }
                    if (filter.Id != null && filter.Id > 0)
                    {
                        res = res.Where(c => c.Id.Equals(filter.Id));
                    }
                    if (!string.IsNullOrEmpty(filter.MsgSubject))
                    {
                        res = res.Where(c => (c.MsgSubject != null && c.MsgSubject.Contains(filter.MsgSubject)));
                    }

                    res = res.OrderBy(e => e.Id);
                    var final = res.ToList();
                    return Ok(await Result<List<HrNotificationsTypeVw>>.SuccessAsync(final, ""));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrNotificationsTypeDto obj)
        {
            var chk = await permission.HasPermission(1473, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrNotificationsTypeService.Add(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result<HrNotificationsTypeDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrNotificationsTypeDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(1473, PermissionType.Edit);
            if (!chk)
            {
                return Ok(Result<HrNotificationsTypeEditDto>.FailAsync($"Access Denied"));
            }
            if (Id.Equals(null))
            {
                return Ok(Result<HrNotificationsTypeEditDto>.FailAsync($"There is No Id"));
            }

            try
            {
                var getItem = await hrServiceManager.HrNotificationsTypeService.GetForUpdate<HrNotificationsTypeEditDto>(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {


                    return Ok(getItem);
                }
                return Ok(Result<HrNotificationsTypeEditDto>.FailAsync($"No Id InUpdate"));
            }
            catch (Exception exp)
            {
                return Ok(Result<HrNotificationsTypeEditDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrNotificationsTypeEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(1473, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrNotificationsTypeService.Update(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result.FailAsync($"{addRes.Status.message}"));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrNotificationsTypeEditDto>.FailAsync($"{ex.Message}"));
            }
        }

        [HttpGet("DDSubjectForEdit")]
        public async Task<IActionResult> DDSubjectForEdit(long typeId = 0)
        {
            try
            {
                var getList = await mainServiceManager.SysLookupDataService.GetAllVW(d => d.Isdel == false && d.Code == typeId && d.CatagoriesId == 469);
                if (getList.Succeeded && getList.Data != null)
                {
                    var list = getList.Data.Select(s => new { Id = s.Code, Name1 = s.Name, Name2 = s.Name2 });
                    return Ok(await Result<object>.SuccessAsync(list, "قائمة"));
                }

                return Ok(await Result<SysLookupDataDto>.SuccessAsync(getList.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDSubjectForAdd")]
        public async Task<IActionResult> DDSubjectForAdd()
        {
            var lang = session.Language;

            try
            {
                var getallSubjectsTypes = await hrServiceManager.HrNotificationsTypeService.GetAll(n => n.IsDeleted == false && n.FacilityId == session.FacilityId);
                var getallSubjectsTypesId = getallSubjectsTypes.Data.Select(x => x.SubjectType).ToList();

                if (getallSubjectsTypes.Succeeded && getallSubjectsTypes.Data != null)
                {
                    var getfromLookUp =  await mainServiceManager.SysLookupDataService.GetAllVW(d => d.Isdel == false && d.CatagoriesId == 469 &&d.Code!=null&& !getallSubjectsTypesId.Contains((int)(d.Code) ));
                    var list = listHelper.GetFromList<long>(getfromLookUp.Data.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name ?? "" : s.Name2 ?? "", Value = (long)s.Code }), hasDefault: false);

                    return Ok(await Result<object>.SuccessAsync(list, "قائمة"));
                }

                return Ok(await Result<HrNotificationsTypeDto>.SuccessAsync(getallSubjectsTypes.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }



    }
}