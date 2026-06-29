using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Logix.Application.Services;
using Microsoft.AspNetCore.Http;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Extensions;
using Logix.MVC.DataTableModel;
using Logix.MVC.Extentions;
using Logix.MVC.ViewModels;
using Logix.Application.Common;


namespace Logix.MVC.Areas.ACC.Controllers
{
    [Area("ACC")]
    public class ACCPeriodsController : Controller
    {
        private readonly IAccServiceManager accServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper _session;
        private readonly ILocalizationService localization;
        public ACCPeriodsController(
            IAccServiceManager accServiceManager,
            IHrServiceManager hrServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
              ISessionHelper session,

             ILocalizationService localization
            )
        {
            this.accServiceManager = accServiceManager;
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
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDl()
        {
            var ddlvm = new DDLViewModel();

            var FinYear = await accServiceManager.AccFinancialYearService.GetAll();
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), hasDefault: false);
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(AccPeriodsEditDto model)
        {

            if (model == null)
            {
                return await GetDDl();
            }

            var ddlvm = new DDLViewModel();

            var FinYear = await accServiceManager.AccFinancialYearService.GetAll();
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), selectedValue: (long)(model.FinYear ?? 0));
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        #endregion "transactions_load"
        #region "transactions"
        public async Task<ActionResult> Index()
        {
            var chk = await permission.HasPermission(64, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            try
            {
                var Acc = await accServiceManager.AccPeriodsService.GetAll();
                if (Acc.Succeeded)
                {
                    return View(Acc.Data.Where(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId).ToList());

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
            setErrors();
            var chk = await permission.HasPermission(64, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            await GetDDl();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Add(AccPeriodsDto obj)
        {
            setErrors();
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl();
                return View(obj);

            }
            try
            {

               

                obj.CreatedBy = _session.UserId;
                obj.FacilityId = _session.FacilityId;
                obj.CreatedOn = DateTime.UtcNow;

                var addRes = await accServiceManager.AccPeriodsService.Add(obj);
                if (addRes.Succeeded)
                {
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
        #endregion "transactions_Add"
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {
            setErrors();
            var chk = await permission.HasPermission(64, PermissionType.Edit);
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
                var getItem = await accServiceManager.AccPeriodsService.GetForUpdate<AccPeriodsEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var ddl = await GetDDlWithDefault(getItem.Data);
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
        public async Task<IActionResult> Edit(AccPeriodsEditDto obj)
        {
            setErrors();

            if (!ModelState.IsValid)
            {
                var ddl = await GetDDlWithDefault(obj);
                return View(obj);
            }
            try
            {


                var addRes = await accServiceManager.AccPeriodsService.Update(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj);
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDlWithDefault(obj);
                return View(obj);
            }
        }

        #endregion "transactions_Update"
        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(64, PermissionType.Delete);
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
                var del = await accServiceManager.AccPeriodsService.Remove(Id);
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
