using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class SysDepartmentController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        private readonly IAccServiceManager accServiceManager;
        private readonly IPMServiceManager pmServiceManager;
        private readonly IHrServiceManager hrServiceManager;

        public SysDepartmentController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IAccServiceManager accServiceManager,
            IPMServiceManager pmServiceManager,
            IHrServiceManager hrServiceManager
            )
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;

            this.accServiceManager = accServiceManager;
            this.pmServiceManager = pmServiceManager;
            this.hrServiceManager = hrServiceManager;
        }

        public async Task<IActionResult> Index(SysDepartmentDto filter)
        {
            var chk = await permission.HasPermission(1959, PermissionType.Show);
            if (!chk)
                return View("AccessDenied");

            //await GetDDl(true, "all");
            await GetDDlSelected(filter, true, "all");
            var model = new SearchVM<SysDepartmentDto, SysDepartmentVw>(filter, new List<SysDepartmentVw>());
            try
            {
                var items = await mainServiceManager.SysDepartmentService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        model.ListModel = res.ToList();
                        return View(nameof(Index), model);
                    }

                    if (filter.TypeId > 0)
                        res = res.Where(r => r.TypeId != null && r.TypeId.Equals(filter.TypeId));

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => (c.Name != null && c.Name.Contains(filter.Name)) || (c.Name2 != null && c.Name2.ToLower().Contains(filter.Name.ToLower())));
                    }

                    if (filter.StatusId > 0)
                        res = res.Where(c => c.StatusId != null && c.StatusId.Equals(filter.StatusId));

                    model.ListModel = res.ToList();
                    if (!model.ListModel.Any())
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Index", model);
                }
                TempData.AddErrorMessage($"{items.Status.message}");
                return View("Index", model);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View("Index", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            try
            {
                var chk = await permission.HasPermission(1959, PermissionType.Add);
                if (!chk)
                    return View("AccessDenied");

                SetErrors();
                await GetDDl(true, "Tselect");

                return View();
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(SysDepartmentDto obj)
        {
            try
            {
                SetErrors();
                await GetDDl(true, "Tselect");
                if (!ModelState.IsValid)
                    return View(obj);

                var add = await mainServiceManager.SysDepartmentService.Add(obj);
                if (add.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData.AddErrorMessage($"{add.Status.message}");
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View(obj);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1959, PermissionType.Edit);
                if (!chk)
                    return View("AccessDenied");

                SetErrors();
                await GetDDl(false);
                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInUpdate")}");
                    return RedirectToAction("Index");
                }
                long id = EncryptionHelper.Decrypt<long>(encId);

                var getItem = await mainServiceManager.SysDepartmentService.GetForUpdate<SysDepartmentEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;

                    //get costCenterCode & name if CcId not null
                    if (obj.CcId != null && obj.CcId != 0)
                    {
                        var costCenter = await accServiceManager.AccCostCenterService.GetOne(c => c.CcId == obj.CcId && c.IsDeleted == false && c.FacilityId == session.FacilityId);
                        if (costCenter.Succeeded && costCenter != null)
                        {
                            obj.CostCenterCode = costCenter.Data.CostCenterCode;
                            obj.CostCenterName = (session.Language == 1) ? costCenter.Data.CostCenterName : (costCenter.Data.CostCenterName ?? costCenter.Data.CostCenterName);
                        }
                    }

                    //العميل
                    if (obj.CustomerID != null && obj.CustomerID != 0)
                    {
                        var Customer = await mainServiceManager.SysCustomerService.GetOne(c => c.Id == obj.CustomerID && c.IsDeleted == false && c.FacilityId == session.FacilityId);
                        if (Customer.Succeeded && Customer != null)
                        {
                            obj.CustomerCode = Customer.Data.Code;
                            obj.CustomerName = (session.Language == 1) ? Customer.Data.CustomerName : (Customer.Data.CustomerName ?? Customer.Data.CustomerName);
                        }
                    }

                    //get EmpCode & name if DepMangerId not null
                    if (obj.DepMangerId != null && obj.DepMangerId != 0)
                    {
                        var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == obj.DepMangerId && e.FacilityId == session.FacilityId && e.IsDeleted == false);
                        if (employee.Succeeded && employee != null)
                        {
                            obj.EmpCode = employee.Data.EmpCode2;
                            obj.EmpName = (session.Language == 1) ? employee.Data.EmpName : (employee.Data.EmpName2 ?? employee.Data.EmpName);
                        }
                    }

                    //get ProjectCode & name if DepMangerId not null
                    if (obj.ProjectId != null && obj.ProjectId != 0)
                    {
                        var project = await pmServiceManager.PMProjectsService.GetOne(p => p.Id == obj.ProjectId && p.FacilityId == session.FacilityId && p.IsDeleted == false);
                        if (project.Succeeded && project != null)
                        {
                            obj.ProjectCode = project.Data.Code.ToString();
                            obj.ProjectName = (session.Language == 1) ? project.Data.Name : (project.Data.Name2 ?? project.Data.Name);
                        }
                    }

                    return View(obj);
                }
                else
                {
                    TempData.AddErrorMessage($"{getItem.Status.message}");
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(SysDepartmentEditDto obj)
        {
            SetErrors();
            await GetDDl(false);
            if (!ModelState.IsValid)
                return View(obj);
            try
            {
                var update = await mainServiceManager.SysDepartmentService.Update(obj);
                if (update.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction("Edit", routeValues: new { encId = EncryptionHelper.Encrypt(obj.Id) });
                }
                else
                {
                    TempData.AddErrorMessage($"{update.Status.message}");
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View(nameof(Index));
            }
        }

        public async Task<ActionResult> Delete(long Id = 0)
        {
            try
            {
                var chk = await permission.HasPermission(1959, PermissionType.Delete);
                if (!chk)
                    return View("AccessDenied");

                if (Id == 0)
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                    return RedirectToAction(nameof(Index));
                }

                var delete = await mainServiceManager.SysDepartmentService.Remove(Id);
                if (delete.Succeeded)
                    TempData.AddSuccessMessage("success");
                else
                    TempData.AddErrorMessage($"{delete.Status.message}");
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDl(bool hasDefault, string text = "")
        {
            var ddlvm = new DDLViewModel();

            //ddTypesList,
            var allTypes = await mainServiceManager.SysDepartmentCatagoryService.GetAll();
            var ddTypesList = listHelper.GetFromList<int>(allTypes.Data.Select(s => new DDListItem<int> { Name = s.CatName, Value = s.Id }), hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(ddTypesList), ddTypesList);

            //ddParentsList,
            //now get all departments for DDList of parentId, but when DDList of TypeId change we refill this list according the TypeId & facilityId
            var allDepartments = await mainServiceManager.SysDepartmentService.GetAll(d => d.FacilityId == session.FacilityId && d.IsDeleted == false && d.Id != d.ParentId);
            var ddParentsList = listHelper.GetFromList<long>(allDepartments.Data.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.Name : s.Name2, Value = s.Id }), hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(ddParentsList), ddParentsList);

            ////ddCitiesList
            //var ddCitiesList = await listHelper.GetList(27, hasDefault: hasDefault, defaultText: text);
            //ddlvm.AddList(nameof(ddCitiesList), ddCitiesList);

            var AllCity = await mainServiceManager.SysCitesService.GetAll();
            var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            var ddCitiesList = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(ddCitiesList), ddCitiesList);

            //ddStatusList,
            var ddStatusList = await listHelper.GetList(443, hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);
            //---------------------------------------------------
            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //--------------------------------------------------------
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlSelected(SysDepartmentDto filter, bool hasDefault = true, string defaultText = "all")
        {
            if (filter == null)
            {
                return await GetDDl(hasDefault, defaultText);
            }

            var ddlvm = new DDLViewModel();

            //ddTypesList,
            var allTypes = await mainServiceManager.SysDepartmentCatagoryService.GetAll();
            var ddTypesList = listHelper.GetFromList<int>(allTypes.Data.Select(s => new DDListItem<int> { Name = s.CatName, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.TypeId ?? 0);
            ddlvm.AddList(nameof(ddTypesList), ddTypesList);

            //ddParentsList,
            //now get all departments for DDList of parentId, but when DDList of TypeId change we refill this list according the TypeId & facilityId
            var allDepartments = await mainServiceManager.SysDepartmentService.GetAll(d => d.FacilityId == session.FacilityId && d.IsDeleted == false && d.Id != d.ParentId);
            var ddParentsList = listHelper.GetFromList<long>(allDepartments.Data.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.Name : s.Name2, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentsList), ddParentsList);

            var AllCity = await mainServiceManager.SysCitesService.GetAll();
            var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            var ddCitiesList = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddCitiesList), ddCitiesList);

            //ddStatusList,
            var ddStatusList = await listHelper.GetList(443, hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.StatusId ?? 0);
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);
            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), selectedValue: filter.BranchId ?? 0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [HttpGet]
        public async Task<IActionResult> GetParentsDepartment(string typeId)
        {
            var allDepartments = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == Convert.ToInt32(typeId) && d.FacilityId == session.FacilityId && d.IsDeleted == false && d.Id != d.ParentId);
            var parentsDepartments = listHelper.GetFromList<long>(allDepartments.Data.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.Name : s.Name2, Value = s.Id }), hasDefault: true, defaultText: "Tselect");

            return Json(new { parentsDepartments });
        }

        [NonAction]
        private void SetErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }
    }
}
