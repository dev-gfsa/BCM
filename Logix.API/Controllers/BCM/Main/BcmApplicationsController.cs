using System.Linq.Expressions;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Wrapper;
using Microsoft.AspNetCore.Mvc;

namespace Logix.API.Controllers.BCM.Main
{

    public class BcmApplicationsController : BaseBCMMainApiController //Application 
    {
        private readonly IBCMMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;
        //private readonly string[] _includes = {nameof(BcmApplicationDto.Parent), nameof(BcmApplicationDto.BcmDepartment),
        //                              nameof(BcmApplicationDto.BcmContact), nameof(BcmApplicationDto.BcmVendor)};
        private readonly string[] _includes ={ nameof(BcmApplicationDto.BcmVendor), nameof(BcmApplicationDto.BcmItdrpPlan) ,
                        nameof(BcmApplicationDto.TimeLineMTPD),  nameof(BcmApplicationDto.TimeLineRTO), nameof(BcmApplicationDto.TimeLineRPO)};

        private readonly int _permissionId = 40;

        public BcmApplicationsController(IBCMMainServiceManager mainServiceManager,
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

                var items = await mainServiceManager.BcmApplicationService.GetAll(c => c.IsDeleted == false, _includes);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll BcmApplication, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("GetAllPaginationFilter")]
        public async Task<ActionResult> GetAllPaginationFilter(Request<BcmApplicationFilterDto> request)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmApplicationDto, bool>> filterExpression;
                if (request.Filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                             && (string.IsNullOrEmpty(request.Filter.Name) || u.Name.Contains(request.Filter.Name))
                             && (string.IsNullOrEmpty(request.Filter.Description) || u.Description.Contains(request.Filter.Description))
                             && (string.IsNullOrEmpty(request.Filter.Version) || u.Version.Contains(request.Filter.Version))
                             && (string.IsNullOrEmpty(request.Filter.RTO) || u.RTO.Contains(request.Filter.RTO))
                             && (string.IsNullOrEmpty(request.Filter.BusinessImpact) || u.BusinessImpact.Contains(request.Filter.BusinessImpact))
                             && (string.IsNullOrEmpty(request.Filter.Comments) || u.Comments.Contains(request.Filter.Comments))
                            //&& (request.Filter.ParentId == null || u.ParentId == request.Filter.ParentId)
                            //&& (request.Filter.BcmDepartmentId == null || u.BcmDepartmentId == request.Filter.BcmDepartmentId)
                            //&& (request.Filter.BcmContactId == null || u.BcmContactId == request.Filter.BcmContactId)
                            && (request.Filter.TimeLineMTPDId == null || u.TimeLineMTPDId == request.Filter.TimeLineMTPDId)
                            && (request.Filter.TimeLineRTOId == null || u.TimeLineRTOId == request.Filter.TimeLineRTOId)
                            && (request.Filter.TimeLineRPOId == null || u.TimeLineRPOId == request.Filter.TimeLineRPOId)
                            && (request.Filter.BcmVendorId == null || u.BcmVendorId == request.Filter.BcmVendorId);
                }

                var itemsAll = await mainServiceManager.BcmApplicationService.GetAll(filterExpression, _includes);
                IResult<IEnumerable<BcmApplicationDto>> items = new Result<IEnumerable<BcmApplicationDto>>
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
                return Ok(await Result.FailAsync($"====== Exp in Search BcmApplication, MESSAGE: {ex.Message}"));
            }
        }

        #region Test

        //[HttpPost("GetAll")]
        //public async Task<ActionResult> GetAll(BcmApplicationFilterDto filter)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (!ModelState.IsValid)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

        //        Expression<Func<BcmApplicationDto, bool>> filterExpression = u => u.IsDeleted == false
        //                           && (u.Name.Contains(filter.Name) || string.IsNullOrEmpty(filter.Name))
        //                           && (u.Description.Contains(filter.Description) || string.IsNullOrEmpty(filter.Description))
        //                           && (u.Version.Contains(filter.Version) || string.IsNullOrEmpty(filter.Version))
        //                           && (u.RTO.Contains(filter.RTO) || string.IsNullOrEmpty(filter.RTO))
        //                           && (u.BusinessImpact.Contains(filter.BusinessImpact) || string.IsNullOrEmpty(filter.BusinessImpact))
        //                           && (u.Comments.Contains(filter.Comments) || string.IsNullOrEmpty(filter.Comments))

        //                           && (u.ParentId == filter.ParentId || !filter.ParentId.HasValue)
        //                           && (u.BcmDepartmentId == filter.BcmDepartmentId || !filter.BcmDepartmentId.HasValue)
        //                           && (u.BcmContactId == filter.BcmContactId || !filter.BcmContactId.HasValue)
        //                           && (u.BcmVendorId == filter.BcmVendorId || !filter.BcmVendorId.HasValue);

        //        var items = await mainServiceManager.BcmApplicationService.GetAll(filterExpression, _includes);
        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Search BcmApplication, MESSAGE: {ex.Message}"));
        //    }
        //}

        //[HttpPost("GetAllPaginationFilter2")]
        //public async Task<ActionResult> GetAllPaginationFilter2([FromBody] BcmApplicationFilterDto filter, [FromQuery] BaseRequest request)
        //{
        //    try
        //    {
        //        var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
        //        if (!chk)
        //            return Ok(await Result.AccessDenied("AccessDenied"));

        //        if (!ModelState.IsValid)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

        //        Expression<Func<BcmApplicationDto, bool>> filterExpression = u => u.IsDeleted == false
        //                           && (u.Name.Contains(filter.Name) || string.IsNullOrEmpty(filter.Name))
        //                           && (u.Description.Contains(filter.Description) || string.IsNullOrEmpty(filter.Description))
        //                           && (u.Version.Contains(filter.Version) || string.IsNullOrEmpty(filter.Version))
        //                           && (u.RTO.Contains(filter.RTO) || string.IsNullOrEmpty(filter.RTO))
        //                           && (u.BusinessImpact.Contains(filter.BusinessImpact) || string.IsNullOrEmpty(filter.BusinessImpact))
        //                           && (u.Comments.Contains(filter.Comments) || string.IsNullOrEmpty(filter.Comments))

        //                           && (u.ParentId == filter.ParentId || !filter.ParentId.HasValue)
        //                           && (u.BcmDepartmentId == filter.BcmDepartmentId || !filter.BcmDepartmentId.HasValue)
        //                           && (u.BcmContactId == filter.BcmContactId || !filter.BcmContactId.HasValue)
        //                           && (u.BcmVendorId == filter.BcmVendorId || !filter.BcmVendorId.HasValue);

        //        var itemsAll = await mainServiceManager.BcmApplicationService.GetAll(filterExpression, _includes);
        //        IResult<IEnumerable<BcmApplicationDto>> items = new Result<IEnumerable<BcmApplicationDto>>
        //        {
        //            Data = itemsAll.Data.Skip(request.Skip).Take(request.Take),
        //            RowCount = itemsAll.Data.Count(),
        //            Status = itemsAll.Status,
        //            Succeeded = itemsAll.Succeeded,
        //        };
        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync($"====== Exp in Search BcmApplication, MESSAGE: {ex.Message}"));
        //    }
        //}

        #endregion

        [HttpPost("Search")]
        public async Task<ActionResult> Search(BcmApplicationFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                Expression<Func<BcmApplicationDto, bool>> filterExpression;
                if (filter == null)
                {
                    filterExpression = u => u.IsDeleted == false;
                }
                else
                {
                    filterExpression = u => u.IsDeleted == false
                    && (string.IsNullOrEmpty(filter.Name) || u.Name.Contains(filter.Name))
                    && (string.IsNullOrEmpty(filter.Description) || u.Description.Contains(filter.Description))
                    && (string.IsNullOrEmpty(filter.Version) || u.Version.Contains(filter.Version))
                    && (string.IsNullOrEmpty(filter.RTO) || u.RTO.Contains(filter.RTO))
                    && (string.IsNullOrEmpty(filter.BusinessImpact) || u.BusinessImpact.Contains(filter.BusinessImpact))
                    && (string.IsNullOrEmpty(filter.Comments) || u.Comments.Contains(filter.Comments))
                    //&& (filter.ParentId == null || u.ParentId == filter.ParentId)
                    //&& (filter.BcmDepartmentId == null || u.BcmDepartmentId == filter.BcmDepartmentId)
                    //&& (filter.BcmContactId == null || u.BcmContactId == filter.BcmContactId)
                    && (filter.BcmVendorId == null || u.BcmVendorId == filter.BcmVendorId);
                }
                var items = await mainServiceManager.BcmApplicationService.GetAll(filterExpression);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search BcmApplication, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(BcmApplicationAddDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var add = await mainServiceManager.BcmApplicationService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add BcmApplication, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(BcmApplicationEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(_permissionId, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await mainServiceManager.BcmApplicationService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit BcmApplication, MESSAGE: {ex.Message}"));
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
                var item = await mainServiceManager.BcmApplicationService.GetOneVW(c => c.Id == id && c.IsDeleted == false);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById BcmApplication, MESSAGE: {ex.Message}"));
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

                var item = await mainServiceManager.BcmApplicationService.GetForUpdate<BcmApplicationEditDto>(id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit BcmApplication, MESSAGE: {ex.Message}"));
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

                var delete = await mainServiceManager.BcmApplicationService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete BcmApplication, MESSAGE: {ex.Message}"));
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
