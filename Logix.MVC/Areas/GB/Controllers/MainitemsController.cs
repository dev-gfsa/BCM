using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Extensions;

using Logix.Domain.Main;
using Logix.MVC.DataTableModel;
using Logix.MVC.Extentions;

using Logix.MVC.ViewModels;
using Logix.Application.DTOs.ACC;
using Logix.Application.Common;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class  MainitemsController : Controller
    {
        // GET: ACCGroupController

        private readonly IAccServiceManager accServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper _session;

        public MainitemsController(
            IAccServiceManager accServiceManager,
            IHrServiceManager hrServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
             ILocalizationService localization
            , ISessionHelper session
            )
        {
            this.accServiceManager = accServiceManager;
            this.hrServiceManager = hrServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            this.localization = localization;
            this._session = session;
        }

        #region "transactions_load"
     
        #endregion "transactions_load"

        #region "transactions"
        public async Task<ActionResult> Index()
        {
            var chk = await permission.HasPermission(1927, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            try
            {
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

                string GetGroupId = null;
                if (itemsExpenses.Succeeded)
                {
                    GetGroupId += itemsExpenses.Data + ",";

                }
                if (itemsIncome.Succeeded)
                {
                    if(itemsIncome != null)
                    {
                        GetGroupId += itemsIncome.Data + ",";
                    }
                   
                }
                var AccGroupId = GetGroupId.Split(',');
             
                var Acc = await accServiceManager.AccGroupService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                if (Acc.Succeeded)
                {
                    return View(Acc.Data.Where(x => AccGroupId != null && AccGroupId.Contains(x.AccGroupId.ToString()) ).ToList());

                }
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View();
                }
            }


            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View();
            }

        }

        #region "transactions_ADD"
        public async Task<ActionResult> Add()
        {
          
            var chk = await permission.HasPermission(1927, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }


            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AccGroupDto obj)
        {
            if (!ModelState.IsValid)
            {

                return View(obj);
            }
            try
            {

                obj.CreatedBy = (int)_session.UserId;
                obj.FacilityId = _session.FacilityId;
                obj.CreatedOn = DateTime.UtcNow;

                var addRes = await accServiceManager.AccGroupService.Add(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");


                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");


                return View(obj);
            }
        }
        #endregion "transactions_Add"
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {
           
            var chk = await permission.HasPermission(1927, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            if (string.IsNullOrEmpty(encId))
            {
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                long mainId = EncryptionHelper.Decrypt<long>(encId);
                var getItem = await accServiceManager.AccGroupService.GetForUpdate<AccGroupEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {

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

        [HttpPost]
        public async Task<IActionResult> Edit(AccGroupEditDto obj)
        {
            if (!ModelState.IsValid)
            {

                return View(obj);
            }
            try
            {



                var addRes = await accServiceManager.AccGroupService.Update(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");

                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                return View(obj);
            }
        }

        #endregion "transactions_Update"
        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1927, PermissionType.Delete);
            if (!chk)
            {
                return View("AccessDenied");
            }
            if (Id == 0)
            {
                TempData.AddErrorMessage("ChooseDelete");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var del = await accServiceManager.AccGroupService.Remove(Id);
                if (del.Succeeded)
                {

                    TempData.AddSuccessMessage("DeletedSuccess");
                    return RedirectToAction(nameof(Index));
                }
                TempData.AddErrorMessage($"{del.Status.message}");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return RedirectToAction(nameof(Index));
            }
        }


        #endregion "transactions_Delete"
        #endregion "transactions"







    }
}

