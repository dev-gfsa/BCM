using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.WA;
using Logix.Application.Extensions;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Logix.MVC.DataTableModel;
using Logix.MVC.Extentions;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.MVC.LogixAPIs.Main
{
    public class AnnouncementApiController : BaseMainApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IScreenPropertiesHelper screenPropertiesHelper;
        private readonly ISessionHelper _session;
        private readonly ILocalizationService localization;

        public AnnouncementApiController(
            IMainServiceManager mainServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            ISessionHelper session,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
            ISysConfigurationHelper configurationHelper,
            IScreenPropertiesHelper screenPropertiesHelper,
            ILocalizationService localization
            )
        {
            this.mainServiceManager = mainServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            this.configurationHelper = configurationHelper;
            this.screenPropertiesHelper = screenPropertiesHelper;
            _session = session;
            this.localization = localization;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDl(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();


            var ddTypeList = await listHelper.GetList(313, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddTypeList), ddTypeList);


            var locations = await mainServiceManager.SysAnnouncementService.GetSysAnnouncementLocationVw();
            var ddAnnouncementLocationList = listHelper.GetFromList<long>(locations.Data.Select(s => new DDListItem<long> { Name = s.LocationName, Value = s.Id.Value }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddAnnouncementLocationList), ddAnnouncementLocationList);


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptLocationsList = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptLocationsList), ddDeptLocationsList);


            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var ddBranchesList = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddBranchesList), ddBranchesList);

            // ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var chk = await permission.HasPermission(632, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysAnnouncementService.GetAllVW(a => a.IsDeleted == false);
                return Ok(items.Data);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetAll AnnouncementApiController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<ActionResult> Search(SysAnnouncementFilterDto filter)
        {
            try
            {
                var chk = await permission.HasPermission(632, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                var items = await mainServiceManager.SysAnnouncementService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data;
                    if (filter.IsActive != null)
                        res = res.Where(s => s.IsActive == filter.IsActive);

                    if (!string.IsNullOrEmpty(filter.Subject))
                        res = res.Where(s => !string.IsNullOrEmpty(s.Subject) && s.Subject.Contains(filter.Subject));

                    if (filter.Type != null && filter.Type > 0)
                        res = res.Where(s => s.Type.Equals(filter.Type));

                    if (filter.LocationId != null && filter.LocationId > 0)
                        res = res.Where(s => s.LocationId.Equals(filter.LocationId));

                    if (filter.Type != null && filter.Type > 0)
                        res = res.Where(s => s.Type.Equals(filter.Type));

                    if (filter.StartDate != null)
                    {
                        DateTime startDate = DateTime.ParseExact(filter.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        res = res.Where(s => !string.IsNullOrEmpty(s.StartDate) && DateTime.ParseExact(s.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture) >= startDate);
                    }

                    if (filter.EndDate != null)
                    {
                        DateTime endDate = DateTime.ParseExact(filter.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        res = res.Where(s => !string.IsNullOrEmpty(s.EndDate) && DateTime.ParseExact(s.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture) <= endDate);
                    }

                    if (filter.BranchId != null && filter.BranchId > 0)
                        res = res.Where(s => s.BranchId.Equals(filter.BranchId));

                    if (filter.DeptLocationId != null && filter.DeptLocationId > 0)
                        res = res.Where(s => s.DeptLocationId.Equals(filter.DeptLocationId));

                    if (filter.DeptId != null && filter.DeptId > 0)
                        res = res.Where(s => s.DeptId.Equals(filter.DeptId));

                    var final = res.ToList();
                    return Ok(await Result<List<SysAnnouncementVw>>.SuccessAsync(final));
                }
                else
                {
                    return Ok(items);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Search AnnouncementApiController, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(SysAnnouncementDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(632, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));


                var add = await mainServiceManager.SysAnnouncementService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Add AnnouncementApi, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(632, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));

                var getAnnounce = await mainServiceManager.SysAnnouncementService.GetOne(a => a.Id == id);
                return Ok(getAnnounce);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetById AnnouncementApi, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(632, PermissionType.Show);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));
                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getAnnounce = await mainServiceManager.SysAnnouncementService.GetForUpdate<SysAnnouncementEditDto>(id);
                return Ok(getAnnounce);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in GetByIdForEdit AnnouncementApi, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(SysAnnouncementEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(632, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var update = await mainServiceManager.SysAnnouncementService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Edit AnnouncementApi, MESSAGE: {ex.Message}"));
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(632, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));
                }

                var delete = await mainServiceManager.SysAnnouncementService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete AnnouncementApi, MESSAGE: {ex.Message}"));
            }
        }


        //[HttpPost("GetData")]
        //public async Task<IActionResult> GetData(DataTableRequestModel request)
        //{
        //    await Task.Delay(1000);
        //    var systems = await mainServiceManager.SysAnnouncementService.GetAllVW();
        //    if (systems.Succeeded)
        //    {
        //        var query = systems.Data.Where(s => s.IsDeleted == false && s.IsActive == true).OrderBy(s => s.Id).AsQueryable();

        //        // query = ApplyMyColumnFilters(query, request.columns, request.search.value);

        //        // Get total record count before pagination
        //        var totalRecords = query.Count();

        //        // Apply ordering
        //        //var orderColumn = request.columns[request.order[0].column].data;
        //        //  var orderDirection = request.order[0].dir;
        //        //  query = query.OrderByProperty(orderColumn, orderDirection);

        //        // Apply pagination
        //        var filteredRecords = query.Skip(request.start).Take(request.length).ToList();

        //        // Prepare the response
        //        var response = new DataTableResponseModel<SysAnnouncementVw>
        //        {
        //            draw = request.draw,
        //            recordsTotal = totalRecords,
        //            recordsFiltered = totalRecords,
        //            data = filteredRecords
        //        };

        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(systems.Status);
        //    }
        //}


        //[HttpGet("GetDDL")]
        //public async Task<IActionResult> GetDdlItems(int categoryId)
        //{
        //    var chk = await permission.HasPermission(632, PermissionType.Show);
        //    if (!chk)
        //    {
        //        return BadRequest("AccessDenied");
        //    }
        //    // var model = new SearchVM<SysAnnouncementDto, SysAnnouncementVw>(filter, new List<SysAnnouncementVw>());
        //    // var ddl = await GetDDlWithDefault(filter);
        //    var ddTypeList = await listHelper.GetList(categoryId, selectedValue: 0, hasDefault: true, defaultText: "الكل"); // types
        //    if (ddTypeList != null)
        //    {
        //        // model.ListModel = res.ToList();
        //        return Ok(ddTypeList);
        //    }
        //    // TempData["error"] = items.Status.message;
        //    return BadRequest("no data founds");
        //}

        //[HttpGet("GetAllDDL")]
        //public async Task<IActionResult> GetAllDDL()
        //{
        //    var chk = await permission.HasPermission(632, PermissionType.Show);
        //    if (!chk)
        //    {
        //        return BadRequest("AccessDenied");
        //    }
        //    // var model = new SearchVM<SysAnnouncementDto, SysAnnouncementVw>(filter, new List<SysAnnouncementVw>());
        //    var ddl = await GetDDl();
        //    var ddTypeLists = ddl.AllLists;
        //    if (ddTypeLists != null)
        //    {
        //        // model.ListModel = res.ToList();
        //        return Ok(ddTypeLists);
        //    }
        //    // TempData["error"] = items.Status.message;
        //    return BadRequest("no data founds");
        //}

    }
}
