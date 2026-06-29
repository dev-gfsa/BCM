using Logix.Application.Common;
using Logix.Application.DTOs.WA;
using Logix.Application.Extensions;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.MVC.Areas.WA.Models;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.WA.Controllers
{
    [Area("WA")]
    public class WaTemplateMessageValueController : Controller
    {
        private readonly IMainServiceManager mainServiceManager; 
        private readonly IWaServiceManager waServiceManager;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IScreenPropertiesHelper screenPropertiesHelper;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly IWhatsappService whatsappService;
        private readonly ISessionHelper _session;

        public WaTemplateMessageValueController(
                   IMainServiceManager mainServiceManager,
                   IWaServiceManager waServiceManager,
            ISysConfigurationHelper configurationHelper,
            IScreenPropertiesHelper screenPropertiesHelper, 
            IPermissionHelper permission,
                    IDDListHelper listHelper,
                      ISessionHelper session




            )
        {
            this.mainServiceManager = mainServiceManager;
            this.waServiceManager = waServiceManager;
            this.configurationHelper = configurationHelper;
            this.screenPropertiesHelper = screenPropertiesHelper;
            this.permission = permission;
            this.listHelper = listHelper;
            this.whatsappService = whatsappService;
            _session = session; 
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDl()
        {
            var ddlvm = new DDLViewModel();


            
            var allFacilities = await mainServiceManager.SysSystemService.GetFacilities();
            var facilities = allFacilities.Data.Where(d => d.FlagDelete == false);

            var facilityList = listHelper.GetFromList<long>(facilities.Select(s => new DDListItem<long> { Name = s.FacilityName, Value = s.FacilityId }));
            ddlvm.AddList(nameof(facilityList), facilityList);

            var allSystems = await mainServiceManager.SysSystemService.GetAll();
            var systems = allSystems.Data.Where(d => d.Isdel == false);

            var systemList = listHelper.GetFromList<long>(systems.Select(s => new DDListItem<long> { Name = s.SystemName, Value = s.SystemId }));
            ddlvm.AddList(nameof(systemList), systemList);
            
            var allScreens = await mainServiceManager.SysScreenService.GetAll();
            var screens = allScreens.Data.Where(d => d.Isdel == false);
            
            var screenList = listHelper.GetFromList<long>(screens.Select(s => new DDListItem<long> { Name = s.ScreenName, Value = s.ScreenId ?? 0 }));
            ddlvm.AddList(nameof(screenList), screenList);

            var allTemplateMessage = await waServiceManager.WaTemplateMessageService.GetAll();
            var templateMessages = allTemplateMessage.Data.Where(d => d.IsDeleted == false);
            var templateMessageList = listHelper.GetFromList<long>(templateMessages.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }));
            ddlvm.AddList(nameof(templateMessageList), templateMessageList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(WaTemplateMessageValueDto model)
        {
            if (model == null)
            {
                return await GetDDl();
            }

            var ddlvm = new DDLViewModel();

            var allFacilities = await mainServiceManager.SysSystemService.GetFacilities();
            var facilities = allFacilities.Data.Where(d => d.FlagDelete == false);
            var facilityList = listHelper.GetFromList<long>(facilities.Select(s => new DDListItem<long> { Name = s.FacilityName, Value = s.FacilityId }));
            ddlvm.AddList(nameof(facilityList), facilityList);


            var allSystems = await mainServiceManager.SysSystemService.GetAll();
            var systems = allSystems.Data.Where(d => d.Isdel == false);

            var systemList = listHelper.GetFromList<long>(systems.Select(s => new DDListItem<long> { Name = s.SystemName, Value = s.SystemId }));
            ddlvm.AddList(nameof(systemList), systemList);

            var allScreens = await mainServiceManager.SysScreenService.GetAll();
            var screens = allScreens.Data.Where(d => d.Isdel == false);

            var screenList = listHelper.GetFromList<long>(screens.Select(s => new DDListItem<long> { Name = s.ScreenName, Value = s.ScreenId ?? 0 }));
            ddlvm.AddList(nameof(screenList), screenList);


            var allTemplateMessage = await waServiceManager.WaTemplateMessageService.GetAll();
            var templateMessages = allTemplateMessage.Data.Where(d => d.IsDeleted == false);
            var templateMessageList = listHelper.GetFromList<long>(templateMessages.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }));
            ddlvm.AddList(nameof(templateMessageList), templateMessageList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<IActionResult> Index(WaTemplateMessageValueDto filter)
        {

            var chk = await permission.HasPermission(1914, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<WaTemplateMessageValueDto, WaTemplateMessageValueDto>(filter, new List<WaTemplateMessageValueDto>());
            var ddl = await GetDDlWithDefault(filter);
            //var items = await mainServiceManager.SysSystemService.GetFacilities();
            var items = await waServiceManager.WaTemplateMessageValueService.GetAll();
            if (items.Succeeded)
            {
                Console.WriteLine($"========== Returned Items Before Where: {items.Data.Count()} ====================");
                var res = items.Data.Where(s => s.IsDeleted == false).OrderBy(s => s.FacilityId).AsQueryable();
                if (filter == null)
                {
                    model.ListModel = res.ToList();
                    return View(nameof(Index), model);
                }



                if (filter.WaTemplateMessageId != null)
                {
                    res = res.Where(s => s.WaTemplateMessageId == filter.WaTemplateMessageId);
                   
                }
                
                model.ListModel = res.ToList();
          
                return View("Index", model);
             
            }
            TempData.AddErrorMessage($"{items.Status.message}");
            return View("Index", model);
          //  return View("Index");
        }


        public async Task<IActionResult> Add()
        {
            var chk = await permission.HasPermission(1914, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            await GetDDl();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(WaTemplateMessageValueDto obj)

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
              
                var addRes = await waServiceManager.WaTemplateMessageValueService.Add(obj);
                if (addRes.Succeeded)
                {
                    //  var files = await filesHelper.SaveFiles(addRes.Data.Id, 14);

                    var waResult = await waServiceManager.WhatsappBusinessService.SendWhatsappMessage(

                        new WhatsappBusinessDataSendDto
                        {

                            DocumentUrl = "https://www.pdf995.com/samples/pdf.pdf",
                            RecipientPhoneNumber = "967775699645",
                            DataMessage = addRes.Data,
                            HasDocument = false,
                           // WaTemplateMessageValue = addRes.Data,
                        }, 250);


                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");

                    var ddl = await GetDDl();
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDl();
                return View(obj);
            }
        }

        public async Task<IActionResult> Edit(long Id)
        {
            var chk = await permission.HasPermission(1914, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");
            }
            if (Id == 0)
            {
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var getItem = await waServiceManager.WaTemplateMessageValueService.GetById(Id);

                if (getItem.Succeeded && getItem.Data != null)
                {
                    var ddl = await GetDDl();
                    return View(getItem.Data);
                }
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return RedirectToAction(nameof(Index));
            }
        }
   public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1914, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");
            }
            if (Id == 0)
            {
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var getItem = await waServiceManager.WaTemplateMessageValueService.Remove(Id);

                if (getItem.Succeeded)
                {
                    var ddl = await GetDDl();
                    return RedirectToAction(nameof(Index));
                }
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(WaTemplateMessageValueDto obj)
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
                    TempData.AddErrorMessage($"user not found");
                    var ddl = await GetDDl();
                    return View(obj);
                }

             
                var addRes = await waServiceManager.WaTemplateMessageValueService.Update(obj);
                if (addRes.Succeeded)
                {
                    //

                    TempData.AddSuccessMessage("success");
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
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDl();
                return View(obj);
            }
        }

    }
}
