using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;
using Logix.Application.Common;
using Logix.Application.Extensions;
using Logix.Domain.ACC;
using System.Globalization;
using Logix.Application.DTOs.Main;
using OfficeOpenXml;
using Logix.Application.DTOs.GB;
using Logix.Domain.GB;
using Logix.Application.Services;
using System;
using System.Security.Cryptography.Pkcs;

using Logix.MVC.Areas.ACC.ViewModels;

using Microsoft.AspNetCore.Http;

namespace Logix.MVC.Areas.ACC.Controllers
{
    [Area("ACC")]
  
    public class ACCCostCenterController : Controller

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

        public ACCCostCenterController(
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
        [NonAction]
        public async Task<DDLViewModel> GetDDl(string defaultText)
        {
            var ddlvm = new DDLViewModel();
            int lang = _session.Language;
            var CcParentId = await accServiceManager.AccCostCenterService.GetAll();
            var DrpCcParentId = listHelper.GetFromList<long>(CcParentId.Data.Select(s => new DDListItem<long> { Name = lang == 1 ? s.CostCenterName : s.CostCenterName2 ?? s.CostCenterName, Value = s.CcId }), hasDefault: false,defaultText:defaultText);
            ddlvm.AddList(nameof(DrpCcParentId), DrpCcParentId);


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(AccCostCenterEditDto model)
        {

            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();

            int lang = _session.Language;


            var CcParentId = await accServiceManager.AccCostCenterService.GetAllVW();
            var DrpCcParentId = listHelper.GetFromList<long>(CcParentId.Data.Select(s => new DDListItem<long> { Name = lang == 1 ? s.CostCenterName : s.CostCenterName2 ?? s.CostCenterName, Value = s.CcId }), selectedValue: (long)(model.CcParentId ?? 0), hasDefault: false, defaultText: localization.GetResource1("Choose"));
            ddlvm.AddList(nameof(DrpCcParentId), DrpCcParentId);

            var FacilitieId = await mainServiceManager.SysSystemService.GetFacilities();
            var DrpFacilityId = listHelper.GetFromList<long>(FacilitieId.Data.Select(s => new DDListItem<long> { Name = lang == 1 ? s.FacilityName : s.FacilityName2 ??  s.FacilityName, Value = s.FacilityId }), selectedValue: (long)(model.FacilityId ?? 0), defaultText: localization.GetResource1("Choose"));
            ddlvm.AddList(nameof(DrpFacilityId), DrpFacilityId);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }
        #endregion "transactions_load"
        #region "transactions"
        //=============transactions_ٍ========

        #region "transactions_Search"
        public async Task<IActionResult> Index(AccCostCenterDto filter)
        {
            ViewData["SysId"] = 2;
            var chk = await permission.HasPermission(658, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<AccCostCenterDto, AccCostCenterVws>(filter, new List<AccCostCenterVws>());
            await GetDDl(localization.GetResource1("All"));
            try
            {
                var res = await Filter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("Index", model);
                }
                TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                return View("Index", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }

        public async Task<IActionResult> IndexFilter(AccCostCenterDto filter)
        {
            var chk = await permission.HasPermission(658, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<AccCostCenterDto, AccCostCenterVws>(filter, new List<AccCostCenterVws>());
            await GetDDl(localization.GetResource1("All"));
            try
            {
                var res = await Filter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("Index", model);
                }
                return View("Index", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }
        public async Task<IQueryable<AccCostCenterVws>?> Filter(AccCostCenterDto filter)
        {
            try
            {
                var items = await accServiceManager.AccCostCenterService.GetAllVW(a => a.FlagDelete == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter.Code != null)

                    {
                        int Code = int.Parse(filter.Code);
                        int Code2 = int.Parse(filter.Code2);
                        res = res.Where(s => s.CostCenterCode != null && s.CostCenterCode.CompareTo(filter.Code) >= 0 && s.CostCenterCode != null && s.CostCenterCode.CompareTo(filter.Code2) <= 0);

                    }

                    if (!string.IsNullOrEmpty(filter.CostCenterCode))
                    {
                        res = res.Where(s => s.CostCenterCode != null && s.CostCenterCode.Equals(filter.CostCenterCode));
                    }

                    if (!string.IsNullOrEmpty(filter.CostCenterName))
                    {
                        res = res.Where(s => s.CostCenterName != null && s.CostCenterName.Contains(filter.CostCenterName)|| s.CostCenterName2 != null && s.CostCenterName2.Contains(filter.CostCenterName));
                    }
                    if (!string.IsNullOrEmpty(filter.CostCenterCodeParent))
                    {
                        res = res.Where(s => s.CostCenterCodeParent != null && s.CostCenterCodeParent.Equals(filter.CostCenterCodeParent));
                    }
                    if (!string.IsNullOrEmpty(filter.CostCenterNameParent))
                    {
                        res = res.Where(s => s.CostCenterNameParent != null && s.CostCenterNameParent.Contains(filter.CostCenterNameParent) || s.CostCenterNameParent2 != null && s.CostCenterNameParent2.Contains(filter.CostCenterNameParent));
                    }

                    return res;
                }

                
                TempData.AddErrorMessage($"{items.Status.message}");

                return null;
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return null;
            }
        }


        #endregion "transactions_Search"
        //=============transactions_ٍADD========
        #region "transactions_ٍADD"
        public async Task<ActionResult> Add()
        {
            setErrors();
            var chk = await permission.HasPermission(658, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            await GetDDl(localization.GetResource1("Choose"));
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AccCostCenterDto obj)
        {
            setErrors();
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                return View(obj);

            }
            try
            {

              
                if (!string.IsNullOrEmpty(obj.CostCenterCode))
                {
                    var CostCenterCode = await accServiceManager.AccCostCenterService.GetAll(s => s.CostCenterCode == obj.CostCenterCode && s.FacilityId == _session.FacilityId);
                    if (CostCenterCode.Succeeded)
                    {
                        if (CostCenterCode.Data.Count() > 0)
                        {

                            TempData.AddWarningMessage("AccountNumberAlready");

                            var ddl = await GetDDl(localization.GetResource1("Choose"));
                            return View(obj);
                        }

                    }

                }

                obj.CreatedBy =(int) _session.UserId;
                obj.FacilityId = _session.FacilityId;
                obj.CreatedOn = DateTime.UtcNow;
                obj.FinYear = _session.FinYear;
                var AccCostCenteritems = await accServiceManager.AccCostCenterService.GetAll();

                long codeAut = 0;
                if (AccCostCenteritems.Succeeded)
                {
                    var filteredItems = AccCostCenteritems.Data.Where(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                    codeAut = filteredItems.Select(t =>
                    {
                        if (!string.IsNullOrEmpty(t.CostCenterCode) && long.TryParse(t.CostCenterCode, out long code))
                        {
                            return code;
                        }
                        else
                        {
                            return 0;
                        }
                    }).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                obj.CostCenterCode = code;

                var addRes = await accServiceManager.AccCostCenterService.Add(obj);
                if (addRes.Succeeded)
                {

                    TempData.AddSuccessMessage("success");


                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");

                    var ddl = await GetDDl(localization.GetResource1("Choose"));
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                var ddl = await GetDDl(localization.GetResource1("Choose"));

                return View(obj);
            }
        }
        #endregion "transactions"
        //=============transactions_ٍEdit========
        #region "transactions_ٍEdit"
        public async Task<IActionResult> Edit(string encId)
        {
            setErrors();
            var chk = await permission.HasPermission(658, PermissionType.Edit);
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
                var getItem = await accServiceManager.AccCostCenterService.GetForUpdate<AccCostCenterEditDto>(mainId);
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
        public async Task<IActionResult> Edit(AccCostCenterEditDto obj)
        {
            setErrors();

            if (!ModelState.IsValid)
            {
                var ddl = await GetDDlWithDefault(obj);
                return View(obj);
            }
            try
            {

               

                obj.FinYear = _session.FinYear;
                var addRes = await accServiceManager.AccCostCenterService.Update(obj);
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



        public async Task<IActionResult> EditPartial(string encId)
        {
            setErrors();

            var chk = await permission.HasPermission(658, PermissionType.Edit);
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
                var getItem = await accServiceManager.AccCostCenterService.GetForUpdate<AccCostCenterEditDto>(mainId);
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
        public async Task<IActionResult> EditPartial(AccCostCenterEditDto obj)
        {
            setErrors();

            if (!ModelState.IsValid)
            {
                TempData.AddErrorMessage("Test error message in _CostCenterView");
                var ddl = await GetDDlWithDefault(obj);
                return PartialView("_CostCenterView", obj);
            }
            try
            {

                obj.FinYear = _session.FinYear;
                var addRes = await accServiceManager.AccCostCenterService.Update(obj);
               
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    var ddl = await GetDDlWithDefault(obj);

                    return PartialView("_CostCenterView", obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj);
                    return PartialView("_CostCenterView", obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDlWithDefault(obj);
                return PartialView("_CostCenterView", obj);
            }
        }


        #endregion "transactions"
        //=============transactions_ٍDeleted========
        #region "transactions_ٍDeleted"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(658, PermissionType.Delete);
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
                var del = await accServiceManager.AccCostCenterService.Remove(Id);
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

        #endregion "transactions"

        #endregion "transactions"

        //=================CostCentertTree================================
        //#region "ACCCostCenterTree"
        //public async Task<IActionResult> CostCentertTree()
        //{
        //    int lang = _session.Language;
        //    var chk = await permission.HasPermission(658, PermissionType.Show);
        //    if (!chk)
        //    {
        //        return View("AccessDenied");
        //    }

        //    List<ACCCostCentertVM> ACCCostCentertVMs = new List<ACCCostCentertVM>();
        //    var ACCCostCenterts = await accServiceManager.AccCostCenterService.GetAll(x => x.IsDeleted == false);
        //    ACCCostCentertVMs = ACCCostCenterts.Data.Select(a => new ACCCostCentertVM { CcId = a.CcId, CostCenterName = lang == 1 ? a.CostCenterName : a.CostCenterName2 ?? a.CostCenterName, CcParentId = a.CcParentId }).ToList();

        //    List<ACCCostCentertVM> mainCostCenterts = ACCCostCentertVMs
        //        .Where(a => a.CcParentId == a.CcId || a.CcParentId == null)
        //        .ToList();

        //    List<ACCCostCenterNode> CostCenterWithChildren = new List<ACCCostCenterNode>();
        //    foreach (var mainCostCenter in mainCostCenterts)
        //    {
        //        var CostCenterData = new ACCCostCenterNode
        //        {
        //            Id = mainCostCenter.CcId,
        //            Text = mainCostCenter.CostCenterName,
        //            Icon = "jstree-folder" // Replace with the CSS class for the desired icon
        //        };

        //        CostCenterData.Children = await GetCostCenterWithChildren(mainCostCenter.CcId);

        //        CostCenterWithChildren.Add(CostCenterData);
        //    }

        //    return View(CostCenterWithChildren);
        //}

        //private async Task<List<ACCCostCenterNode>> GetCostCenterWithChildren(long CcId)
        //{
        //    int lang = _session.Language;
        //    List<ACCCostCentertVM> CostCenterVMs = new List<ACCCostCentertVM>();
        //    var CostCenters = await accServiceManager.AccCostCenterService.GetAll(x => x.IsDeleted == false);
        //    CostCenterVMs = CostCenters.Data.Select(a => new ACCCostCentertVM { CcId = a.CcId, CostCenterName = lang == 1 ? a.CostCenterName : a.CostCenterName2 ?? a.CostCenterName, CcParentId = a.CcParentId }).ToList();
        //    List<ACCCostCentertVM> childCostCenter = CostCenterVMs
        //        .Where(a => a.CcParentId == CcId && a.CcParentId != a.CcId)
        //        .ToList();

        //    List<ACCCostCenterNode> CostCenterNodes = new List<ACCCostCenterNode>();
        //    foreach (var childCostCenters in childCostCenter)
        //    {
        //        var CostCenterNode = new ACCCostCenterNode
        //        {
        //            Id = childCostCenters.CcId,
        //            Text = childCostCenters.CostCenterName,
        //            Icon = "jstree-folder" // Replace with the CSS class for the desired icon
        //        };

        //        CostCenterNode.Children = await GetCostCenterWithChildren(childCostCenters.CcId);

        //        CostCenterNodes.Add(CostCenterNode);
        //    }

        //    return CostCenterNodes;
        //}
        //[HttpGet]
        //public async Task<IActionResult> GetById(long id)
        //{
        //    setErrors();
        //    try
        //    {
        //        if (id == 0)
        //        {
        //            return View("_Error", model: "Error, No id found");
        //        }

        //        var CostCenter = await accServiceManager.AccCostCenterService.GetForUpdate<AccCostCenterEditDto>(id);
        //        if (CostCenter.Succeeded)
        //        {
        //            var ddl = await GetDDlWithDefault(CostCenter.Data);

        //            return View("_CostCenterView", CostCenter.Data);
        //        }

        //        return View("_Error", model: $"Error, {CostCenter.Status.message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        return View("_Error", model: $"EXP, {ex.Message}");
        //    }
        //}
        //[HttpGet]
        //public async Task<IActionResult> GetByload()
        //{
        //    try
        //    {
        //        setErrors();
        //        var dataTemp = await accServiceManager.AccCostCenterService.GetAll(x => x.IsDeleted == false);
        //        var data = dataTemp.Data.OrderBy(S => S.CcId).FirstOrDefault();
        //        var CostCenter = await accServiceManager.AccCostCenterService.GetForUpdate<AccCostCenterEditDto>(data.CcId);
        //        if (CostCenter.Succeeded)
        //        {
        //            var ddl = await GetDDlWithDefault(CostCenter.Data);

        //            return View("_CostCenterView", CostCenter.Data);
        //        }

        //        return View("_Error", model: $"Error, {CostCenter.Status.message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        return View("_Error", model: $"EXP, {ex.Message}");
        //    }
        //}
        //#endregion "CostCenterTree"



        #region "transactions_Excel"
        public async Task<ActionResult> ImportExcel()
        {
            setErrors();
            var chk = await permission.HasPermission(658, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

         
            return View();
        }
       

        [HttpPost]
       
        public async Task<IActionResult> ShowData(IFormFile ccFile)
        {
            string MsgErrorAnalysisCenters = null;
            string MsgErrorCostCenterCodeParent = null;
            string MsgErrorCostCenterLevel = null;
            string MsgErrorCostCenterCode = null;
            
            try
            {
                List<AccCostCenterDto> items = new List<AccCostCenterDto>();

                using (var stream = new MemoryStream())
                {
                    ccFile.CopyTo(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        Dictionary<string, AccCostCenterDto> costCenters = new Dictionary<string, AccCostCenterDto>();

                        for (int row = 2; row <= rowCount; row++) // Assuming the first row contains headers
                        {
                            bool AddCount = true;
                            var costCenterCode = worksheet.Cells[row, 1].Value?.ToString();
                            var costCenterName = worksheet.Cells[row, 2].Value?.ToString();
                            var costCenterNameParent = worksheet.Cells[row, 3].Value?.ToString();
                            var costCenterCodeParent = worksheet.Cells[row, 4].Value?.ToString();
                            var isParent = (bool)worksheet.Cells[row, 5].Value;
                            if (!string.IsNullOrEmpty(costCenterCode))
                            {
                                var CostCenterCode = await accServiceManager.AccCostCenterService.GetAll(s => s.CostCenterCode == costCenterCode && s.FacilityId == _session.FacilityId);
                                if (CostCenterCode.Succeeded)
                                {
                                    if (CostCenterCode.Data.Count() > 0)
                                    {
                                        MsgErrorCostCenterCode += costCenterCode + ",";
                                        AddCount = false;
                                       

                                    }

                                }

                            }


                            var costCenterLevel = int.Parse(worksheet.Cells[row, 6].Value?.ToString());
                            if (isParent == true)
                            {
                                if (costCenterCode != costCenterCodeParent)
                                {
                                    MsgErrorAnalysisCenters += costCenterCode + ",";
                                    AddCount = false;
                                }
                            }

                            if (costCenterCode == null)
                            {
                                MsgErrorCostCenterCodeParent += costCenterCode + ",";
                                AddCount = false;
                            }

                            AccCostCenterDto item = new AccCostCenterDto
                            {
                                CostCenterCode = costCenterCode,
                                CostCenterName = costCenterName,
                                CostCenterNameParent = costCenterNameParent,
                                CostCenterCodeParent = costCenterCodeParent,
                                IsParent = isParent,
                                CostCenterLevel = costCenterLevel
                            };

                            if (AddCount == true)
                            {
                                costCenters[costCenterCode] = item;
                            }
                        }

                        foreach (var costCenter in costCenters.Values)
                        {
                            var costCenterCodeParent = costCenter.CostCenterCodeParent;
                            if (costCenterCodeParent != null && costCenters.ContainsKey(costCenterCodeParent))
                            {
                                var parent = costCenters[costCenterCodeParent];
                                if (costCenter.CostCenterLevel < parent.CostCenterLevel)
                                {
                                    // التحقق من مستوى المركز التكلفة الابن والأب
                                    MsgErrorCostCenterLevel += costCenter.CostCenterCode + ",";
                                    continue; // تخطي المركز التكلفة إذا كان مستوى الابن أصغر من مستوى الأب
                                }
                            }
                            items.Add(costCenter);
                        }

                        if (!string.IsNullOrEmpty(MsgErrorAnalysisCenters))
                        {
                            MsgErrorAnalysisCenters = MsgErrorAnalysisCenters.Substring(0, MsgErrorAnalysisCenters.Length - 1);
                            TempData["attention"] = "لا يمكن أن يكون مركز تكلفة فرعي ولديه حسابات تحليلية" + "<br>(" + MsgErrorAnalysisCenters + ")";
                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorCostCenterCodeParent))
                        {
                            MsgErrorCostCenterCodeParent = MsgErrorCostCenterCodeParent.Substring(0, MsgErrorCostCenterCodeParent.Length - 1);
                            TempData["attention"] = "مراكز التكلفة ليس لديها حساب رئيسي" + "<br>(" + MsgErrorCostCenterCodeParent + ")";
                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorCostCenterLevel))
                        {
                            MsgErrorCostCenterLevel = MsgErrorCostCenterLevel.Substring(0, MsgErrorCostCenterLevel.Length - 1);
                            TempData["attention"] = "مراكز التكلفة يجب أن تكون لها مستوى أقل من المراكز الفرعية" + "<br>(" + MsgErrorCostCenterLevel + ")";
                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorCostCenterCode))
                        {
                            MsgErrorCostCenterCode = MsgErrorCostCenterCode.Substring(0, MsgErrorCostCenterCode.Length - 1);
                            TempData["attention"] = localization.GetMessagesResource("AccountNumberAlready") + "<br>(" + MsgErrorCostCenterCode + ")";
                            return View("_ShowData", items);
                        }
                        
                                     
                    }
                }

                return View("_ShowData", items);
            }
            catch (Exception ex)
            {
                return View("_Error", model: $"EXP: {ex.Message}");
            }
        }
        [HttpPost]

        public async Task<IActionResult> ExportExcel(AccCostCenterDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<AccCostCenterDto, AccCostCenterVws>(filter, new List<AccCostCenterVws>());
            try
            {
                var res = await Filter(filter);
                if (res != null && res.Count() > 0)
                {
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            return File(
                                await _exportService.ExportToExcel<AccCostCenterVws>(res.ToList()),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "AccCostCenter.xlsx");

                        case ExportFormat.Csv:
                            return File(await _exportService.ExportToCsv<AccCostCenterVws>(res.ToList()),
                                "application/csv",
                                "data.csv");

                        case ExportFormat.Html:
                            return File(await _exportService.ExportToHtml<AccCostCenterVws>(res.ToList()),
                                "application/csv",
                                "data.html");

                        case ExportFormat.Json:
                            return File(await _exportService.ExportToJson<AccCostCenterVws>(res.ToList()),
                                "application/json",
                                "data.json");

                        case ExportFormat.Xml:
                            return File(await _exportService.ExportToXml<AccCostCenterVws>(res.ToList()),
                                "application/xml",
                                "data.xml");

                        case ExportFormat.Yaml:
                            return File(await _exportService.ExportToYaml<AccCostCenterVws>(res.ToList()),
                                "application/yaml",
                                "data.yaml");
                    }

                    model.ListModel = res.ToList();
                    return View("Index", model);
                }

                return View("Index", model);
            }
            catch (Exception exp)
            {

                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }
        [HttpPost]

        
        public async Task<IActionResult> ImportExcel(IFormFile ccFile)
        {
            bool Additems = true;
            bool AddCount = true;
            string MsgErrorAnalysisCenters = null;
            string MsgErrorCostCenterCodeParent = null;
            string MsgErrorCostCenterLevel = null;
            string MsgErrorCostCenterCode = null;

            try
            {
                List<AccCostCenterDto> items = new List<AccCostCenterDto>();

                using (var stream = new MemoryStream())
                {
                    ccFile.CopyTo(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                        int rowCount = worksheet.Dimension.Rows;

                        var HashItems = new HashSet<string>(); // مجموعة لتتبع العناصر التي تمت معالجتها

                        for (int row = 2; row <= rowCount; row++) // يفترض أن الصف الأول يحتوي على العناوين
                        {
                            
                            var costCenterCode = worksheet.Cells[row, 1].Value?.ToString();
                            var costCenterName = worksheet.Cells[row, 2].Value?.ToString();
                            var costCenterNameParent = worksheet.Cells[row, 3].Value?.ToString();
                            var costCenterCodeParent = worksheet.Cells[row, 4].Value?.ToString();
                            var isParent = (bool)worksheet.Cells[row, 5].Value;

                            if (!string.IsNullOrEmpty(costCenterCode))
                            {
                                var CostCenterCode = await accServiceManager.AccCostCenterService.GetAll(s => s.CostCenterCode == costCenterCode && s.FacilityId == _session.FacilityId);

                                if (CostCenterCode.Succeeded && CostCenterCode.Data.Count() > 0)
                                {
                                    MsgErrorCostCenterCode += costCenterCode + ",";
                                    Additems = false;
                                }
                            }

                            var costCenterLevel = int.Parse(worksheet.Cells[row, 6].Value?.ToString());

                            if (isParent == true && costCenterCode != costCenterCodeParent)
                            {
                                MsgErrorAnalysisCenters += costCenterCode + ",";
                                Additems = false;
                            }

                            if (costCenterCodeParent == null)
                            {
                                MsgErrorCostCenterCodeParent += costCenterCode + ",";
                                Additems = false;
                            }

                            var item = new AccCostCenterDto
                            {
                                CostCenterCode = costCenterCode,
                                CostCenterName = costCenterName,
                                CostCenterNameParent = costCenterNameParent,
                                CostCenterCodeParent = costCenterCodeParent,
                                IsParent = isParent,
                                CostCenterLevel = costCenterLevel
                            };

                            if (Additems == true)
                            {
                                items.Add(item);
                            }
                        }

                        foreach (var item in items)
                        {
                            AddCount = true;

                            if (item.CostCenterCode == item.CostCenterCodeParent)
                            {
                                continue; // تجاهل إضافة العنصر الأصلي
                            }

                            var parent = items.FirstOrDefault(x => x.CostCenterCode == item.CostCenterCodeParent);

                            if (parent != null)
                            {
                                if (item.CostCenterLevel < parent.CostCenterLevel)
                                {
                                    // التحقق من مستوى المركز التكلفة الابن والأب
                                    MsgErrorCostCenterLevel += item.CostCenterCode + ",";
                                    AddCount = false;
                                }

                                parent.Children ??= new List<AccCostCenterDto>();
                                parent.Children.Add(item);
                            }
                        }

                        if (AddCount == true && Additems == true)
                        {


                            foreach (var item in items)
                            {
                                if (!string.IsNullOrEmpty(item.CostCenterCodeParent) && !HashItems.Contains(item.CostCenterCode))
                                {
                                    await SaveItem(item, items, HashItems);
                                }
                            }


                            TempData.AddSuccessMessage("success");
                            return RedirectToAction(nameof(Index));

                        }
                        if (!string.IsNullOrEmpty(MsgErrorCostCenterLevel))
                        {
                            MsgErrorCostCenterLevel = MsgErrorCostCenterLevel.Substring(0, MsgErrorCostCenterLevel.Length - 1);
                            TempData.AddWarningMessage("مراكز التكلفة يجب أن تكون لها مستوى أقل من المراكز الفرعية" + "<br>(" + MsgErrorCostCenterLevel + ")");
                            return RedirectToAction(nameof(Index));
                        }

                        if (!string.IsNullOrEmpty(MsgErrorAnalysisCenters))
                        {
                            MsgErrorAnalysisCenters = MsgErrorAnalysisCenters.Substring(0, MsgErrorAnalysisCenters.Length - 1);

                            TempData.AddWarningMessage("لا يمكن أن يكون مركز تكلفة فرعي ولديه حسابات تحليلية" + "<br>(" + MsgErrorAnalysisCenters + ")");
                            return RedirectToAction(nameof(Index));

                        }
                        if (!string.IsNullOrEmpty(MsgErrorCostCenterCodeParent))
                        {
                            TempData.AddWarningMessage("مراكز التكلفة ليس لديها حساب رئيسي" + "<br>(" + MsgErrorCostCenterCodeParent + ")");
                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrorCostCenterCode))
                        {
                            TempData.AddWarningMessage(localization.GetMessagesResource("AccountNumberAlready") + "<br>(" + MsgErrorCostCenterCode + ")");
                            return RedirectToAction(nameof(Index));

                        }
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }
        private async Task SaveItem(AccCostCenterDto item, List<AccCostCenterDto> items, HashSet<string> HashItems)
        {
             item.CreatedBy = (int)_session.UserId;
            item.FacilityId = _session.FacilityId;
            item.CreatedOn = DateTime.UtcNow;
            item.FinYear = _session.FinYear;

            var addRes = await accServiceManager.AccCostCenterService.Add(item);
            if (addRes.Succeeded)
            {
                if (item.CostCenterCode == item.CostCenterCodeParent)
                {
                    var del = await accServiceManager.AccCostCenterService.UpdateParentId(addRes.Data.CcId);
                }


                var addedItem = addRes.Data;
                item.Children ??= new List<AccCostCenterDto>();
                item.Children.ForEach(childItem => childItem.CcParentId = addedItem.CcId); // تعيين رقم الأب لكل ابن

                HashItems.Add(item.CostCenterCode);

                if (item.Children != null)
                {
                    foreach (var childItem in item.Children)
                    {
                        if (!HashItems.Contains(childItem.CostCenterCode))
                        {
                            var child = items.FirstOrDefault(x => x.CostCenterCode == childItem.CostCenterCode);
                            if (child != null)
                            {
                                await SaveItem(child, items, HashItems);
                            }
                        }
                    }
                }
            }
            else
            {
                TempData["ErrorMessage"] = addRes.Status.message;
            }
        }



        #endregion "transactions_Excel"
    }
}
