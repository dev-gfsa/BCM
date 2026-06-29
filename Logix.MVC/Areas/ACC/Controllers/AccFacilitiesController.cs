using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.ACC.Controllers
{
    [Area("Acc")]
    public class AccFacilitiesController : Controller
    {
        private readonly IAccServiceManager accServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IFilesHelper filesHelper;
        private readonly ILocalizationService localization;

        public AccFacilitiesController(IAccServiceManager accServiceManager,
            IPermissionHelper permission, IFilesHelper filesHelper,
            ISessionHelper session,
            ILocalizationService localization)
        {
            this.accServiceManager = accServiceManager;
            this.permission = permission;
            this.filesHelper = filesHelper;
            this.session = session;
            this.localization = localization;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }
        public async Task<IActionResult> Index(AccFacilityDto filter)
        {
            var model = new SearchVM<AccFacilityDto, AccFacilitiesVw>(filter, new List<AccFacilitiesVw>());
            try
            {
                var chk = await permission.HasPermission(496, PermissionType.Show);
                if (!chk)
                    return View("AccessDenied");

                var items = await accServiceManager.AccFacilityService.GetAllVW();
                if (items.Succeeded)
                {
                    var res = items.Data.Where(f => f.FlagDelete == false).OrderBy(f => f.FacilityId).AsQueryable();
                    if (filter == null)
                    {
                        model.ListModel = res.ToList();
                        return View("Index", model);
                    }

                    if (filter.FacilityName != null)
                        res = res.Where(r => r.FacilityName.Contains(filter.FacilityName));

                    if (filter.IdNumber != null)
                        res = res.Where(r => r.IdNumber.Equals(filter.IdNumber));

                    if (filter.NoLabourOfficeFile != null)
                        res = res.Where(r => r.NoLabourOfficeFile.Equals(filter.NoLabourOfficeFile));

                    if (filter.FacilityPhone != null)
                        res = res.Where(r => r.FacilityPhone.Equals(filter.FacilityPhone));

                    if (filter.FacilityEmail != null)
                        res = res.Where(r => r.FacilityEmail.Contains(filter.FacilityEmail));

                    if (filter.CommissionerName != null)
                        res = res.Where(r => r.CommissionerName.Contains(filter.CommissionerName));

                    if (filter.FacilityAddress != null)
                        res = res.Where(r => r.FacilityAddress.Contains(filter.FacilityAddress));

                    model.ListModel = res.ToList();
                    if (!model.ListModel.Any())
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Index", model);
                }
                else
                {
                    TempData.AddErrorMessage($"{items.Status.message}");
                    return View("Index", model);
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View("Index", model);
            }
        }
         
        [HttpGet]
        public async Task<IActionResult> Edit(string encId)
        {
            var chk = await permission.HasPermission(496, PermissionType.Edit);
            if (!chk)
                return View("AccessDenied");

            setErrors();

            if (string.IsNullOrEmpty(encId))
            {
                TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInUpdate")}");
                return RedirectToAction("Index");
            }
            long id = EncryptionHelper.Decrypt<long>(encId);

            var getItem = await accServiceManager.AccFacilityService.GetForUpdate<AccFacilityEditDto>(id);

            if (getItem.Succeeded)
            {
                var obj = new AccFacilityEditDto();
                obj = getItem.Data;
                return View(obj);
            }
            else
            {
                TempData.AddErrorMessage($"{getItem.Status.message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AccFacilityEditDto entity, string submitBtn)
        {
            var encId = EncryptionHelper.Encrypt(entity.FacilityId);
            setErrors();
            if (submitBtn == "1")
            {//update without uploading file
                try
                {
                    if (!ModelState.IsValid)
                        return View(entity);
                    var update = await accServiceManager.AccFacilityService.Update(entity);

                    if (update.Succeeded)
                    {
                        TempData.AddSuccessMessage("success");
                        return RedirectToAction("Edit", routeValues: new { encId });
                    }
                    else
                    {
                        TempData.AddErrorMessage($"{update.Status.message}");
                        return RedirectToAction("Edit", routeValues: new { encId });
                    }
                }
                catch (Exception ex)
                {
                    TempData.AddErrorMessage($"{ex.Message}");
                    return RedirectToAction("Edit", routeValues: new { encId });
                }
            }
            //if (submitBtn == "2")
            //{
            //    //chk file
            //    if (entity.FileUploaded == null)
            //        return RedirectToAction("Edit", routeValues: new { encId });

            //    //Save file
            //    var addFile = await filesHelper.SaveFile(entity.FileUploaded, "AllFiles");
            //    if (!string.IsNullOrEmpty(addFile))
            //    {
            //        var getFacility = await accServiceManager.AccFacilityService.GetForUpdate<AccFacilityEditDto>(entity.FacilityId);
            //        if (getFacility.Succeeded)
            //        {
            //            var facility = getFacility.Data;
            //            facility.Stamp = addFile;

            //            var updatefacilityStamp = await accServiceManager.AccFacilityService.Update(facility);
            //            if (updatefacilityStamp.Succeeded)
            //            {
            //                TempData.AddSuccessMessage("success");
            //                return RedirectToAction("Edit", routeValues: new { encId });
            //            }
            //            else
            //            {
            //                TempData.AddErrorMessage($"{updatefacilityStamp.Status.message}");
            //                return RedirectToAction("Edit", routeValues: new { encId });
            //            }
            //        }
            //        else
            //        {
            //            TempData.AddErrorMessage($"{getFacility.Status.message}");
            //            return RedirectToAction("Edit", routeValues: new { encId });
            //        }
            //    }
            //    else
            //    {
            //        TempData.AddErrorMessage($"{localization.GetResource1("AddError")}");
            //        return RedirectToAction("Edit", routeValues: new { encId });
            //    }
            //}
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            setErrors();
            var chk = await permission.HasPermission(1049, PermissionType.Show);
            if (!chk)
                return View("AccessDenied");
            try
            {
                var id = session.FacilityId;
                var getItem = await accServiceManager.AccFacilityService.GetForUpdateProfile((long)id);

                if (getItem.Succeeded)
                {
                    var obj = new AccFacilityEditProfileDto();
                    obj = getItem.Data;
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
        public async Task<IActionResult> Profile(AccFacilityEditProfileDto obj)
        {
            setErrors();
            if (!ModelState.IsValid)
                return View(obj);

            try
            {
                
                //if (obj.FacilityLogoUploaded != null)
                //{
                //    if (!ChkExtension(obj.FacilityLogoUploaded))
                //        return View(obj);

                //    var saveFacilityLogo = await filesHelper.SaveFile(obj.FacilityLogoUploaded, "AllFiles");
                //    obj.FacilityLogo = saveFacilityLogo;
                //}
                
                //if (obj.LogoPrintUploaded != null)
                //{
                //    if (!ChkExtension(obj.LogoPrintUploaded))
                //        return View(obj);
                //    obj.LogoPrint = await filesHelper.SaveFile(obj.LogoPrintUploaded, "AllFiles");
                //}  
                
                //if (obj.ImgFooterUploaded != null)
                //{
                //    if (!ChkExtension(obj.ImgFooterUploaded))
                //        return View(obj);
                //    obj.ImgFooter = await filesHelper.SaveFile(obj.ImgFooterUploaded, "AllFiles");
                //}
                    
                //if (obj.StampUploaded != null)
                //{
                //    if (!ChkExtension(obj.StampUploaded))
                //        return View(obj);
                //    obj.Stamp = await filesHelper.SaveFile(obj.StampUploaded, "AllFiles");
                //}
                    
                var update = await accServiceManager.AccFacilityService.UpdateProfile(obj);
                if (update.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction("Profile");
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

        private bool ChkExtension(IFormFile file)
        {
            string[] acceptedExtension = { ".gif", ".png", ".jepg", ".jpg" };
            string extension = "." + file.FileName.Split('.').Last().ToLower();
            
            if (acceptedExtension.Contains(extension))
            {
                return true;
            }
            else
            {
                TempData.AddErrorMessage($"{$"{localization.GetResource1("ImageFormat")}"}");
                return false;
            }
        }
    }
}
