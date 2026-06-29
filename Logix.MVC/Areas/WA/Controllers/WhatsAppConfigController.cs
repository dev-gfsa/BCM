using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.WA;
using Logix.Application.Extensions;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.WA.Controllers
{
    [Area("WA")]
    public class WhatsAppConfigController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IWaServiceManager waServiceManager;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IScreenPropertiesHelper screenPropertiesHelper;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISession _session;

        public WhatsAppConfigController(
                   IMainServiceManager mainServiceManager,
                   IWaServiceManager waServiceManager,
            ISysConfigurationHelper configurationHelper,
            IScreenPropertiesHelper screenPropertiesHelper, 
            IPermissionHelper permission,
                    IDDListHelper listHelper,
                      IHttpContextAccessor httpContextAccessor




            )
        {
            this.mainServiceManager = mainServiceManager;
            this.waServiceManager = waServiceManager;
            this.configurationHelper = configurationHelper;
            this.screenPropertiesHelper = screenPropertiesHelper;
            this.permission = permission;
            this.listHelper = listHelper;
              _session = httpContextAccessor.HttpContext.Session; 
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDl()
        {
            var ddlvm = new DDLViewModel();


            //var ddTypeList = await listHelper.GetList(313); // types
            //ddlvm.AddList(nameof(ddTypeList), ddTypeList);


            //var locations = await mainServiceManager.SysAnnouncementService.GetSysAnnouncementLocationVw();
            //var ddAnnouncementLocationList = listHelper.GetFromList<long>(locations.Data.Select(s => new DDListItem<long> { Name = s.LocationName, Value = s.Id.Value }));
            //ddlvm.AddList(nameof(ddAnnouncementLocationList), ddAnnouncementLocationList);


            //var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            //var depts = allDepts.Data.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1);
            //var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }));
            //ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


            //var deptLocations = allDepts.Data.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1).OrderBy(d => d.Name);
            //var ddDeptLocationsList = listHelper.GetFromList<long>(deptLocations.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }));
            //ddlvm.AddList(nameof(ddDeptLocationsList), ddDeptLocationsList);


            var allFacilities = await mainServiceManager.SysSystemService.GetFacilities();
            var facilities = allFacilities.Data.Where(d => d.FlagDelete == false);

            var facilityList = listHelper.GetFromList<long>(facilities.Select(s => new DDListItem<long> { Name = s.FacilityName, Value = s.FacilityId }));
            ddlvm.AddList(nameof(facilityList), facilityList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(WaWhatsappSettingDto model)
        {
            if (model == null)
            {
                return await GetDDl();
            }

            var ddlvm = new DDLViewModel();


            //var ddTypeList = await listHelper.GetList(313, selectedValue: model.Type ?? 0); // types
            //ddlvm.AddList(nameof(ddTypeList), ddTypeList);


            //var locations = await mainServiceManager.SysAnnouncementService.GetSysAnnouncementLocationVw();
            //var ddAnnouncementLocationList = listHelper.GetFromList<long>(locations.Data.Select(s => new DDListItem<long> { Name = s.LocationName, Value = s.Id.Value }), selectedValue: (long)(model.LocationId ?? 0));
            //ddlvm.AddList(nameof(ddAnnouncementLocationList), ddAnnouncementLocationList);


            //var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            //var depts = allDepts.Data.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1);
            //var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), selectedValue: (long)(model.DeptId ?? 0));
            //ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


            //var deptLocations = allDepts.Data.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1).OrderBy(d => d.Name);
            //var ddDeptLocationsList = listHelper.GetFromList<long>(deptLocations.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), selectedValue: (long)(model.DeptLocationId ?? 0));
            //ddlvm.AddList(nameof(ddDeptLocationsList), ddDeptLocationsList);


            var allFacilities = await mainServiceManager.SysSystemService.GetFacilities();
            var facilities = allFacilities.Data.Where(d => d.FlagDelete == false);
            var facilityList = listHelper.GetFromList<long>(facilities.Select(s => new DDListItem<long> { Name = s.FacilityName, Value = s.FacilityId }));
            ddlvm.AddList(nameof(facilityList), facilityList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<IActionResult> Index(WaWhatsappSettingDto filter)
        {
            var testScrProp1 = await screenPropertiesHelper.GetById(19);
            var testScrProp2 = await screenPropertiesHelper.IsAllowed(19);
            var testScrProp3 = await screenPropertiesHelper.GetValue(19);
            /* var testConfig1 = await configurationHelper.GetValue(57);
             var testConfig2 = await configurationHelper.GetValue(119);
             var testConfig3 = await configurationHelper.GetValue(60);
             Console.WriteLine($"==== Get Config(57): {testConfig1} =========");
             Console.WriteLine($"==== Get Config(119): {testConfig2} =========");
             Console.WriteLine($"==== Get Config(60): {testConfig3} =========");*/
            //return View("Index1");
            var chk = await permission.HasPermission(632, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<WaWhatsappSettingDto, WaWhatsappSettingDto>(filter, new List<WaWhatsappSettingDto>());
            var ddl = await GetDDlWithDefault(filter);
            //var items = await mainServiceManager.SysSystemService.GetFacilities();
            var items = await waServiceManager.WaWhatsappSettingService.GetAll();
            if (items.Succeeded)
            {
                Console.WriteLine($"========== Returned Items Before Where: {items.Data.Count()} ====================");
                var res = items.Data.Where(s => s.IsDeleted == false).OrderBy(s => s.FacilityId).AsQueryable();
                if (filter == null)
                {
                    model.ListModel = res.ToList();
                    return View(nameof(Index), model);
                }
                model.ListModel = res.ToList();
              //  TempData["error"] = items.Status.message;
                return View("Index", model);
             
            }
            return View("Index", model);
          //  return View("Index");
        }


        public async Task<IActionResult> Add()
        {
            var chk = await permission.HasPermission(632, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            await GetDDl();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(WaWhatsappSettingDto obj)
        {
            setErrors();
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl();
                return View(obj);
            }
            try
            {
                var user = _session.GetData<SysUser>("user");
                if (user == null)
                {
                    TempData["error"] = "error, current user has a problem";

                    var ddl = await GetDDl();
                    return View(obj);
                }
                //obj.UsersId = $"{user.Id}";
                //obj.GroupsId = user.GroupsId;
                //obj.FacilityId = user.FacilityId;
              
                var addRes = await waServiceManager.WaWhatsappSettingService.Add(obj);
                if (addRes.Succeeded)
                {
                  //  var files = await filesHelper.SaveFiles(addRes.Data.Id, 14);
                    TempData["msg"] = "تمت العملية بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData["error"] = addRes.Status.message;

                    var ddl = await GetDDl();
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData["error"] = ex.Message;

                var ddl = await GetDDl();
                return View(obj);
            }
        }

        public async Task<IActionResult> Edit(long Id)
        {
            var chk = await permission.HasPermission(632, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");
            }
            if (Id == 0)
            {
                TempData["error"] = "Please choose an entity to update it, there is no id passed";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var getItem = await waServiceManager.WaWhatsappSettingService.GetById(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var ddl = await GetDDl();
                    return View(getItem.Data);
                }
                TempData["error"] = "Error, there is no entity with the id passed";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception exp)
            {
                TempData["error"] = $"Exp in Edit Action: {exp.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(WaWhatsappSettingDto obj)
        {
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl();
                return View(obj);
            }
            try
            {
                var user = _session.GetData<SysUser>("user");
                if (user == null)
                {
                    TempData["error"] = "error, current user has a problem";
                    var ddl = await GetDDl();
                    return View(obj);
                }

             
                var addRes = await waServiceManager.WaWhatsappSettingService.Update(obj);
                if (addRes.Succeeded)
                {
                    TempData["msg"] = "تمت العملية بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData["error"] = addRes.Status.message;
                    var ddl = await GetDDl();
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData["error"] = ex.Message;

                var ddl = await GetDDl();
                return View(obj);
            }
        }
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }

        public async Task<IActionResult> Delete(long Id)
        {
            return View();
        }

    }     
}
