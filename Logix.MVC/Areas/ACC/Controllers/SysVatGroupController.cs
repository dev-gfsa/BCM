using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.ACC;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.ACC.Controllers
{
    public class SysVatGroupController : Controller

    {
        private readonly IAccServiceManager accServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper _session;
        private readonly ILocalizationService localization;

        public SysVatGroupController(
            IAccServiceManager accServiceManager,
           IMainServiceManager mainServiceManager,
            IHrServiceManager hrServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper
            , ISessionHelper session,
             ILocalizationService localization

            )
        {

            this.accServiceManager = accServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.hrServiceManager = hrServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            _session = session;
            this.localization = localization;
        }
        #region "transactions_load"


        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }

     

        #endregion "transactions_load"
        #region "transactions"
        //=============transactions_ٍ========

        //#region "transactions_Search"
        //public async Task<IActionResult> Index(SysVatGroupDto filter)
        //{
        //    ViewData["SysId"] = 2;
        //    var chk = await permission.HasPermission(63, PermissionType.Show);
        //    if (!chk)
        //    {
        //        return View("AccessDenied");
        //    }
        //    var model = new SearchVM<SysVatGroupDto,SysVatGro>(filter, new List<SysVatGroupVw>());
        //    try
        //    {
        //        var res = await Filter(filter);
        //        if (res != null && res.Count() > 0)
        //        {
        //            model.ListModel = res.ToList();
        //            return View("Index", model);
        //        }
        //        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

        //        return View("Index", model);
        //    }
        //    catch (Exception exp)
        //    {
        //        TempData.AddErrorMessage($"{exp.Message}");
        //        return View("Index", model);
        //    }
        //}

        //public async Task<IActionResult> IndexFilter(SysVatGroupDto filter)
        //{
        //    var chk = await permission.HasPermission(63, PermissionType.Show);
        //    if (!chk)
        //    {
        //        return View("AccessDenied");
        //    }
        //    var model = new SearchVM<SysVatGroupDto, SysVatGroupVw>(filter, new List<SysVatGroupVw>());
        //    await GetDDl(localization.GetResource1("All"));
        //    try
        //    {
        //        var res = await Filter(filter);
        //        if (res != null && res.Count() > 0)
        //        {
        //            model.ListModel = res.ToList();
        //            return View("Index", model);
        //        }
        //        return View("Index", model);
        //    }
        //    catch (Exception exp)
        //    {
        //        TempData.AddErrorMessage($"{exp.Message}");
        //        return View("Index", model);
        //    }
        //}
        //public async Task<IQueryable<SysVatGroupVw>?> Filter(SysVatGroupDto filter)
        //{
        //    try
        //    {
        //        var items = await accServiceManager.SysVatGroupService.GetAllVW(a => a.FlagDelete == false);
        //        if (items.Succeeded)
        //        {
        //            var res = items.Data.AsQueryable();
        //            if (filter.BranchId != null && filter.BranchId > 0)
        //            {
        //                res = res.Where(s => s.BranchId.Equals(filter.BranchId));
        //            }
        //            if (filter.Bank != null && filter.Bank > 0)
        //            {
        //                res = res.Where(s => s.Bank.Equals(filter.Bank));
        //            }

        //            if (!string.IsNullOrEmpty(filter.BankName))
        //            {
        //                res = res.Where(s => s.BankName != null && s.BankName.Contains(filter.BankName) || s.BankName2 != null && s.BankName2.Contains(filter.BankName));
        //            }

        //            if (!string.IsNullOrEmpty(filter.BankName))
        //            {
        //                res = res.Where(s => s.BankName != null && s.BankName.Contains(filter.BankName) || s.BankName2 != null && s.BankName2.Contains(filter.BankName));
        //            }
        //            if (filter.StatusId != null && filter.StatusId > 0)
        //            {
        //                res = res.Where(s => s.StatusId.Equals(filter.StatusId));
        //            }


        //            return res;
        //        }


        //        TempData.AddErrorMessage($"{items.Status.message}");

        //        return null;
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData.AddErrorMessage($"{ex.Message}");
        //        return null;
        //    }
        //}


        //#endregion "transactions_Search"
        ////=============transactions_ٍADD========
        //#region "transactions_ٍADD"
        //public async Task<ActionResult> Add()
        //{
        //    setErrors();
        //    var chk = await permission.HasPermission(63, PermissionType.Add);
        //    if (!chk)
        //    {
        //        return View("AccessDenied");
        //    }

        //    return View();
        //}
        //[HttpPost]
        //public async Task<IActionResult> Add(SysVatGroupDto obj)
        //{
        //    setErrors();
        //    if (!ModelState.IsValid)
        //    {
        //        return View(obj);

        //    }
        //    try
        //    {




        //        obj.CreatedBy = (int)_session.UserId;
        //        obj.FacilityId = _session.FacilityId;
        //        obj.CreatedOn = DateTime.UtcNow;

        //        var addRes = await accServiceManager.SysVatGroupService.Add(obj);
        //        if (addRes.Succeeded)
        //        {

        //            TempData.AddSuccessMessage("success");


        //            return RedirectToAction(nameof(Index));
        //        }

        //        else
        //        {
        //            TempData.AddErrorMessage($"{addRes.Status.message}");

        //            var ddl = await GetDDl(localization.GetResource1("Choose"));
        //            return View(obj);
        //        }
        //    }

        //    catch (Exception ex)
        //    {
        //        TempData.AddErrorMessage($"{ex.Message}");
        //        var ddl = await GetDDl(localization.GetResource1("Choose"));

        //        return View(obj);
        //    }
        //}
        //#endregion "transactions"
        ////=============transactions_ٍEdit========
        //#region "transactions_ٍEdit"
        //public async Task<IActionResult> Edit(string encId)
        //{
        //    setErrors();
        //    var chk = await permission.HasPermission(63, PermissionType.Edit);
        //    if (!chk)
        //    {
        //        return View("AccessDenied");
        //    }
        //    if (string.IsNullOrEmpty(encId))
        //    {
        //        TempData.AddErrorMessage($"NoIdInUpdate");
        //        return RedirectToAction(nameof(Index));
        //    }

        //    try
        //    {

        //        long mainId = EncryptionHelper.Decrypt<long>(encId);
        //        var getItem = await accServiceManager.SysVatGroupService.GetForUpdate<SysVatGroupEditDto>(mainId);
        //        if (getItem.Succeeded && getItem.Data != null)
        //        {
        //            var ddl = await GetDDlWithDefault(getItem.Data);
        //            return View(getItem.Data);
        //        }
        //        TempData.AddErrorMessage($"NoIdInUpdate");
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception exp)
        //    {
        //        TempData.AddErrorMessage($"{exp.Message}");
        //        return RedirectToAction(nameof(Index));
        //    }
        //}



        //[HttpPost]
        //public async Task<IActionResult> Edit(SysVatGroupEditDto obj)
        //{
        //    setErrors();

        //    if (!ModelState.IsValid)
        //    {
        //        var ddl = await GetDDlWithDefault(obj);
        //        return View(obj);
        //    }
        //    try
        //    {
        //        var addRes = await accServiceManager.SysVatGroupService.Update(obj);
        //        if (addRes.Succeeded)
        //        {
        //            TempData.AddSuccessMessage("success");
        //            return RedirectToAction(nameof(Index));
        //        }

        //        else
        //        {
        //            TempData.AddErrorMessage($"{addRes.Status.message}");
        //            var ddl = await GetDDlWithDefault(obj);
        //            return View(obj);
        //        }
        //    }

        //    catch (Exception ex)
        //    {
        //        TempData.AddErrorMessage($"{ex.Message}");

        //        var ddl = await GetDDlWithDefault(obj);
        //        return View(obj);
        //    }
        //}





        //#endregion "transactions"
        ////=============transactions_ٍDeleted========
        //#region "transactions_ٍDeleted"
        //public async Task<IActionResult> Delete(long Id)
        //{
        //    var chk = await permission.HasPermission(63, PermissionType.Delete);
        //    if (!chk)
        //    {
        //        return View("AccessDenied");
        //    }
        //    if (Id == 0)
        //    {
        //        TempData.AddErrorMessage("ChooseDelete");
        //        return RedirectToAction(nameof(Index));
        //    }

        //    try
        //    {
        //        var del = await accServiceManager.SysVatGroupService.Remove(Id);
        //        if (del.Succeeded)
        //        {

        //            TempData.AddSuccessMessage("DeletedSuccess");
        //            return RedirectToAction(nameof(Index));
        //        }
        //        TempData.AddErrorMessage($"{del.Status.message}");
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception exp)
        //    {
        //        TempData.AddErrorMessage($"{exp.Message}");
        //        return RedirectToAction(nameof(Index));
        //    }
        //}

        //#endregion "transactions"

        #endregion "transactions"


    }
}
