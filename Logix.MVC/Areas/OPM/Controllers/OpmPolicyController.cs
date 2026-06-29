using Logix.Application.Common;
using Logix.Application.DTOs.OPM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.OPM;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class OpmPolicyController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IOPMServiceManager opmServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;

        public OpmPolicyController(IMainServiceManager mainServiceManager,
            IOPMServiceManager opmServiceManager,
            IPermissionHelper permission,
            ISessionHelper session,
            IDDListHelper listHelper,
            ILocalizationService localization
            )
        {
            this.mainServiceManager = mainServiceManager;
            this.opmServiceManager = opmServiceManager;
            this.permission = permission;
            this.session = session;
            this.listHelper = listHelper;
            this.localization = localization;
        }

        public async Task<ActionResult> Index(OpmPolicyDto filter)
        {
            var chk = await permission.HasPermission(1957, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            var model = new SearchVM<OpmPolicyDto, OpmPolicyDto>(filter, new List<OpmPolicyDto>());

            try
            {
                var items = await opmServiceManager.OpmPolicyService.GetAll();
                if (items.Succeeded)
                {
                    var res = items.Data.Where(p => p.IsDeleted == false && p.FacilityId == session.FacilityId).OrderBy(s => s.Id).AsQueryable();

                    if (filter.TypeId != null && filter.TypeId > 0)
                        res = res.Where(r => r.TypeId.Equals(filter.TypeId));

                    if (!string.IsNullOrEmpty(filter.Name))
                        res = res.Where(r => (r.Name != null && r.Name.Contains(filter.Name) || (r.Name2 != null && r.Name2.ToLower().Contains(filter.Name.ToLower()))));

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

        public async Task<ActionResult> Add()
        {
            var chk = await permission.HasPermission(1957, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            SetErrors();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Add(OpmPolicyDto obj)
        {
            SetErrors();
            if (!ModelState.IsValid)
                return View(obj);
            try
            {
                var add = await opmServiceManager.OpmPolicyService.Add(obj);
                if (add.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction("Add");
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

        public async Task<ActionResult> Edit(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1957, PermissionType.Edit);
                if (!chk)
                {
                    return View("AccessDenied");
                }

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInUpdate")}");
                    return RedirectToAction(nameof(Index));
                }

                int Id = EncryptionHelper.Decrypt<int>(encId);
                //SetErrors();
                var obj = new OpmPolicyEditDto();

                var getPolicy = await opmServiceManager.OpmPolicyService.GetForUpdate<OpmPolicyEditDto>(Id);
                if (getPolicy.Succeeded)
                {
                    obj = getPolicy.Data;
                    return View(obj);
                }
                TempData.AddErrorMessage($"{getPolicy.Status.message}");
                return View(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(OpmPolicyEditDto obj)
        {
            //SetErrors();
            if (!ModelState.IsValid)
                return View(obj);
            try
            {
                var update=await opmServiceManager.OpmPolicyService.Update(obj);
                if (update.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData.AddErrorMessage($"{update.Status.message}");
                    return View(obj);
                }
            }
            catch(Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View(obj);
            }
        }

        public async Task<IActionResult> Delete(int Id = 0)
        {
            try
            {
                var chk = await permission.HasPermission(1957, PermissionType.Delete);
                if (!chk)
                    return View("AccessDenied");

                if (Id == 0)
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                    return RedirectToAction(nameof(Index));
                }

                var delete = await opmServiceManager.OpmPolicyService.Remove(Id);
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
        private void SetErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }

    }
}
