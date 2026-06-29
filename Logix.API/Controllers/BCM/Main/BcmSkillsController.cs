using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Main
{

    public class BcmSkillsController : BaseBCMMainApiController
    {
        private readonly IBCMMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        private readonly int _permissionId = 38;

        public BcmSkillsController(IBCMMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.localization = localization;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        #region test
        //[HttpGet("GetAllPagination")]
        //public async Task<ActionResult> GetAllPagination(int take, int skip)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false, skip, take);
        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in GetAll BcmSkill, MESSAGE: {ex.Message}"));
        //    }
        //}
        //[HttpGet("GetAllPaginationFilter")]
        //public async Task<ActionResult> GetAllPaginationFilter(int take, int skip ,string filterName)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false && c.Name.Contains(filterName), skip, take);
        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in GetAll BcmSkill, MESSAGE: {ex.Message}"));
        //    }
        //}

        //[HttpGet("GetAllPaginationFilters")]
        //public async Task<ActionResult> GetAllPaginationFilters(int take, int skip, string? filterName)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));


        //        //Expression<Func<BcmSkillDto, bool>> filterExpression = u => u.IsDeleted == false 
        //        //                   && (u.ID == model.Model.ID || !model.Model.ID.HasValue || model.Model.ID == 0)
        //        //                   && (u.Branch_ID == model.Model.Branch_ID || !model.Model.Branch_ID.HasValue || model.Model.Branch_ID == 0)
        //        //                   && (u.Group_ID == model.Model.Group_ID || !model.Model.Group_ID.HasValue || model.Model.Group_ID == 0)
        //        //                   && (u.Emp_ID == model.Model.Emp_ID || !model.Model.Emp_ID.HasValue || model.Model.Emp_ID == 0)
        //        //                   && (u.Fullname.Contains(model.Model.Fullname) || string.IsNullOrEmpty(model.Model.Fullname))
        //        //                   && (u.UserName.Contains(model.Model.UserName) || string.IsNullOrEmpty(model.Model.UserName))
        //        //                   && (u.Email.Contains(model.Model.Email) || string.IsNullOrEmpty(model.Model.Email));

        //        if (string.IsNullOrEmpty(filterName))
        //        {
        //            var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false, skip, take);
        //            return Ok(items);
        //        }
        //        else
        //        {
        //            var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false && ( (c.Name.Contains(filterName))), skip, take);
        //        //var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false && (string.IsNullOrEmpty((c.Name.Contains(filterName))), skip, take);
        //            return Ok(items);
        //        }
        //        #region test

        //        //var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false, skip, take);
        //        //if (items.Succeeded)
        //        //{
        //        //    if (filterName == null)
        //        //        return Ok(items);

        //        //    var res = items.Data;

        //        //    if (!string.IsNullOrEmpty(filterName))
        //        //    {
        //        //        res = res.Where(c => c.Name.Contains(filterName));
        //        //    }

        //        //    var final = res.ToList();

        //        //    return Ok(await Result<List<BcmSkillDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
        //        //}
        //        //return Ok(items);
        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in GetAll BcmSkill, MESSAGE: {ex.Message}"));
        //    }
        //}

        #endregion

        [HttpPost("GetAll")]
        public async Task<ActionResult> GetAll(BcmSkillFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmSkillDto, bool>> filterExpression = u => u.IsDeleted == false
                                   && (u.Name.Contains(filter.Name) || string.IsNullOrEmpty(filter.Name));

                var items = await mainServiceManager.BcmSkillService.GetAll(filterExpression);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmSkillFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmSkillDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                            && (u.Name.Contains(request.Filter.Name) || string.IsNullOrEmpty(request.Filter.Name));
                }
                var itemsAll = await mainServiceManager.BcmSkillService.GetAll(filterExpression);
                IResult<IEnumerable<BcmSkillDto>> items = new Result<IEnumerable<BcmSkillDto>>
                {
                    Data = itemsAll.Data.Skip(request.Skip).Take(request.Take),
                    RowCount = itemsAll.Data.Count(),
                    Status = itemsAll.Status,
                    Succeeded = itemsAll.Succeeded,
                };
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmSkillFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var items = await mainServiceManager.BcmSkillService.GetAll(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (filter == null)
                        return Ok(items);

                    var res = items.Data;

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => c.Name.Contains(filter.Name));
                    }

                    var final = res.ToList();

                    return Ok(await Result<List<BcmSkillDto>>.SuccessAsync(final, $"{localization.GetMessagesResource("recordsRetrieved")}"));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmSkillDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await mainServiceManager.BcmSkillService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmSkillEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await mainServiceManager.BcmSkillService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.BcmSkillService.GetOne(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await mainServiceManager.BcmSkillService.GetForUpdate<BcmSkillEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await mainServiceManager.BcmSkillService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmSkill, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetScreenId")]
        public async Task<IActionResult> GetScreenId()
        {
            try
            {
                var per = await permission.ScreenAllTPermission(_permissionId);
                return Ok(per);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetScreenId, MESSAGE: {ex.Message}"));
            }
        }
    }
}
