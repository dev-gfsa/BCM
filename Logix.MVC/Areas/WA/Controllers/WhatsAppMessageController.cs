using Logix.Application.DTOs.WA;
using Logix.Application.Extensions;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.Domain.WA;
using Logix.MVC.Areas.WA.Models;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.WA.Controllers
{
    [Area("WA")]
    public class WhatsAppMessageController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IWaServiceManager waServiceManager;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IScreenPropertiesHelper screenPropertiesHelper;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISession _session;

        public WhatsAppMessageController(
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
        public async Task<DDLViewModel> GetDDlWithDefault(WaDirectMessageDto model)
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

        public async Task<IActionResult> Index(WaDirectMessageDto filter)
        {
            var testScrProp1 = await screenPropertiesHelper.GetById(19);
            var testScrProp2 = await screenPropertiesHelper.IsAllowed(19);
            var testScrProp3 = await screenPropertiesHelper.GetValue(19);
       
            var chk = await permission.HasPermission(632, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<WaDirectMessageDto, WaDirectMessageDto>(filter, new List<WaDirectMessageDto>());
            var ddl = await GetDDlWithDefault(filter);
            //var items = await mainServiceManager.SysSystemService.GetFacilities();
            var items = await waServiceManager.WaDirectMessageService.GetAll();
            if (items.Succeeded)
            {
                Console.WriteLine($"========== Returned Items Before Where: {items.Data.Count()} ====================");
                var res = items.Data.Where(s => s.IsDeleted == false).OrderBy(s => s.Id).AsQueryable();
                if (filter == null)
                {
                    model.ListModel = res.ToList();
                    return View(nameof(Index), model);
                }



                //    if (filter.IsActive != null)
                //    {
                //        res = res.Where(s => s.IsActive == filter.IsActive);
                //    }
                //    if (!string.IsNullOrEmpty(filter.Subject))
                //    {
                //        res = res.Where(s => s.Subject.Contains(filter.Subject));
                //    }
                //    if (filter.Type != null && filter.Type > 0)
                //    {
                //        res = res.Where(s => s.Type.Equals(filter.Type));
                //    }
                //    if (filter.LocationId != null && filter.LocationId > 0)
                //    {
                //        res = res.Where(s => s.LocationId.Equals(filter.LocationId));
                //    }
                //    if (filter.Type != null && filter.Type > 0)
                //    {
                //        res = res.Where(s => s.Type.Equals(filter.Type));
                //    }
                //    // start date
                //    // end date
                //    if (filter.BranchId != null && filter.BranchId > 0)
                //    {
                //        res = res.Where(s => s.BranchId.Equals(filter.BranchId));
                //    }
                //    if (filter.DeptLocationId != null && filter.DeptLocationId > 0)
                //    {
                //        res = res.Where(s => s.DeptLocationId.Equals(filter.DeptLocationId));
                //    }
                //    if (filter.DeptId != null && filter.DeptId > 0)
                //    {
                //        res = res.Where(s => s.DeptId.Equals(filter.DeptId));
                //    }

                //    model.ListModel = res.ToList();
                //    return View("Index", model);
                //}
                model.ListModel = res.ToList();
                return View("Index", model);
             
            }
            TempData["error"] = items.Status.message;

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
        public async Task<IActionResult> Add(WaDirectMessageDto obj)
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
                //obj.UsersId = $"{user.Id}";
                //obj.GroupsId = user.GroupsId;
                //obj.FacilityId = user.FacilityId;
              
                var addRes = await waServiceManager.WaDirectMessageService.Add(obj);
                if (addRes.Succeeded)
                {
                    //  var files = await filesHelper.SaveFiles(addRes.Data.Id, 14);
                    await waServiceManager.WhatsappBusinessService.SendWhatsappDirectMessage(
                          new WhatsappBusinessDataSendDto
                          {

                              DocumentUrl = addRes.Data.FileURl != null ? addRes.Data.FileURl : "",
                              RecipientPhoneNumber = addRes.Data.RecipientPhoneNumber,
                              DataMessage = addRes.Data,
                              HasDocument = addRes.Data.FileURl==null?false:true,
                              //WaTemplateMessageValue = new WaTemplateMessageValueDto {Message=addRes.Data.Message },
                              Message =addRes.Data.Message,

                          },2);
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
                var getItem = await waServiceManager.WaDirectMessageService.GetById(Id);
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
        public async Task<IActionResult> Edit(WaDirectMessageDto obj)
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

             
                var addRes = await waServiceManager.WaDirectMessageService.Update(obj);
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

        public async Task<IActionResult> Refrech(long Id)
        {   

            try {
                var temp = await waServiceManager.WaDirectMessageService.GetById(Id);
                if(temp.Succeeded)
                {
                  var resMsg = await waServiceManager.WhatsappBusinessService.SendWhatsappDirectMessage(
                      new WhatsappBusinessDataSendDto
                      {

                          DocumentUrl = temp.Data.FileURl != null ? temp.Data.FileURl : "",
                          RecipientPhoneNumber = temp.Data.RecipientPhoneNumber,
                          DataMessage = temp.Data,
                          HasDocument = temp.Data.FileURl == null ? false : true,
                          //WaTemplateMessageValue = new WaTemplateMessageValueDto {Message=addRes.Data.Message },
                          Message = temp.Data.Message,

                      }, 2);
                    TempData["msg"] = "تمت العملية بنجاح";
                    return RedirectToAction(nameof(Index));

                }
                TempData["error"] = "فشل عملية الارسال";
                return RedirectToAction(nameof(Index));


            }
            catch(Exception exp)
            {
                TempData["error"] = "فشل عملية الارسال";
                return RedirectToAction(nameof(Index));
            }
          
           
        }

    }  
}
