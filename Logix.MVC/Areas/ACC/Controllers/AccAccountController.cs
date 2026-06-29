using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.GB;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.Globalization;

namespace Logix.MVC.Areas.ACC.Controllers
{
    [Area("ACC")]
    public class AccAccountController : Controller
    {
        private readonly IAccServiceManager accServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper _session;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IExportService exportService;

        public AccAccountController(IAccServiceManager accServiceManager,
            IMainServiceManager mainServiceManager
            , IPermissionHelper permission
            ,ISessionHelper session
            , IDDListHelper listHelper
            ,ILocalizationService localization
            , ISysConfigurationHelper configurationHelper
            , IExportService exportService
            )
        {
            this.accServiceManager = accServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this._session = session;
            this.listHelper = listHelper;
            this.localization = localization;
            this.configurationHelper = configurationHelper;
            this.exportService = exportService;
        }
        //=================transactions_load================================

        #region "transactions_load"
        public async Task<decimal> GetAccountLevelValue(long? ID)
        {
            var data= await accServiceManager.AccAccountService.GetOne( s=> s.AccountLevel, x => x.AccAccountId == ID);
            var dataTemp = data.Data ?? 0;
            return (dataTemp+1);
        }
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }
        public async Task<DDLViewModel> GetDDl(string defaultText)
        {
            int lang = _session.Language;
            var ddlvm = new DDLViewModel();
           




            var allParent = await accServiceManager.AccAccountService.GetAll();
            var deParent = allParent.Data.Where(d => d.IsSub == true && d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccAccountName : s.AccAccountName2 ?? s.AccAccountName, Value = s.AccAccountId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            var allAccountClose = await accServiceManager.AccAccountsCloseTypeService.GetAll();
            var deAccountClose = allAccountClose.Data;
            var ddAccountCloseList = listHelper.GetFromList<long>(deAccountClose.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccountCloseTypeName : s.AccountCloseTypeName ?? s.AccountCloseTypeName, Value = s.AccountCloseTypeId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddAccountCloseList), ddAccountCloseList);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var ddCurrencysList = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCurrencysList), ddCurrencysList);

            var allGroup = await accServiceManager.AccGroupService.GetAll();
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);

            var allCostCenter = await accServiceManager.AccCostCenterService.GetAll();
            var deCostCenter = allCostCenter.Data.Where(d => d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddCostCenterList = listHelper.GetFromList<long>(deCostCenter.Select(s => new DDListItem<long> { Name = lang == 1 ? s.CostCenterName : s.CostCenterName2 ?? s.CostCenterName, Value = s.CcId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCostCenterList), ddCostCenterList);



            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(AccAccountDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();


            var items = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);

            var allParent = await accServiceManager.AccAccountService.GetAll();
            var deParent = allParent.Data.Where(d => d.IsSub == true && d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccAccountName : s.AccAccountName2 ?? s.AccAccountName, Value = s.AccAccountId }), selectedValue: (long)(model.AccAccountParentId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            var allAccountClose = await accServiceManager.AccAccountsCloseTypeService.GetAll();
            var deAccountClose = allAccountClose.Data;
            var ddAccountCloseList = listHelper.GetFromList<long>(deAccountClose.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccountCloseTypeName : s.AccountCloseTypeName ?? s.AccountCloseTypeName, Value = s.AccountCloseTypeId }), selectedValue: (long)(model.AccountCloseTypeId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddAccountCloseList), ddAccountCloseList);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var ddCurrencysList = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCurrencysList), ddCurrencysList);

            var allGroup = await accServiceManager.AccGroupService.GetAll();
            var deGroup = allGroup.Data.Where(d =>  d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), selectedValue: (long)(model.AccGroupId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
           
            var allCostCenter = await accServiceManager.AccCostCenterService.GetAll();
            var deCostCenter = allCostCenter.Data.Where(d => d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddCostCenterList = listHelper.GetFromList<long>(deCostCenter.Select(s => new DDListItem<long> { Name = lang == 1 ? s.CostCenterName : s.CostCenterName2 ?? s.CostCenterName, Value = s.CcId }), selectedValue: (long)(model.CcId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCostCenterList), ddCostCenterList);


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(AccAccountEditDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();

            


            var allParent = await accServiceManager.AccAccountService.GetAll();

            var deParent = allParent.Data.Where(d => d.IsSub == true && d.IsDeleted == false  && d.FacilityId == _session.FacilityId);
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccAccountName : s.AccAccountName2 ?? s.AccAccountName, Value = s.AccAccountId }), selectedValue: (long)(model.AccAccountParentId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            var allAccountClose = await accServiceManager.AccAccountsCloseTypeService.GetAll();
            var deAccountClose = allAccountClose.Data;
            var ddAccountCloseList = listHelper.GetFromList<long>(deAccountClose.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccountCloseTypeName : s.AccountCloseTypeName ?? s.AccountCloseTypeName, Value = s.AccountCloseTypeId }), selectedValue: (long)(model.AccountCloseTypeId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddAccountCloseList), ddAccountCloseList);

            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);
            var ddCurrencysList = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(model.CurrencyId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCurrencysList), ddCurrencysList);

            var allGroup = await accServiceManager.AccGroupService.GetAll();
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), selectedValue: (long)(model.AccGroupId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);

            var allCostCenter = await accServiceManager.AccCostCenterService.GetAll();
            var deCostCenter = allCostCenter.Data.Where(d => d.IsDeleted == false && d.FacilityId == _session.FacilityId);
            var ddCostCenterList = listHelper.GetFromList<long>(deCostCenter.Select(s => new DDListItem<long> { Name = lang == 1 ? s.CostCenterName : s.CostCenterName2 ?? s.CostCenterName, Value = s.CcId }), selectedValue: (long)(model.CcId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCostCenterList), ddCostCenterList);


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }


        #endregion "transactions_load"



        //=================transactions================================

        #region "transactions"

        //=================transactions_Search================================
        #region "transactions_Search"
        [HttpGet]
        public async Task<IActionResult> Index(AccAccountDto filter)
        {
            var chk = await permission.HasPermission(357, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<AccAccountDto, AccAccountsVw>(filter, new List<AccAccountsVw>());
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));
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


        [HttpPost]
        public async Task<IActionResult> IndexFilter(AccAccountDto filter)
        {
            var chk = await permission.HasPermission(357, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<AccAccountDto, AccAccountsVw>(filter, new List<AccAccountsVw>());
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));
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
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("Index", model);
            }
        }
        [NonAction]


        public async Task<IQueryable<AccAccountsVw>?> Filter(AccAccountDto filter)
        {
            try

            {
                var items = await accServiceManager.AccAccountService.GetAllVW(s => s.FlagDelete == false && s.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return res;
                    }


                    if (filter.Code != null)

                    {

                        res = res.Where(s => s.AccAccountCode != null && s.AccAccountCode.CompareTo(filter.Code) >= 0 && s.AccAccountCode != null && s.AccAccountCode.CompareTo(filter.Code2) <= 0);

                    }

                    if (!string.IsNullOrEmpty(filter.AccAccountCode))
                    {
                        res = res.Where(s => s.AccAccountCode != null && s.AccAccountCode.Equals(filter.AccAccountCode));
                    }

                    if (!string.IsNullOrEmpty(filter.AccAccountName))
                    {
                        res = res.Where(s => s.AccAccountName != null && s.AccAccountName.Contains(filter.AccAccountName));
                    }
                    //if (filter.IsActive != null)
                    //{
                    //    res = res.Where(s => s.IsActive == filter.IsActive);
                    //}
                    if (filter.AccAccountParentId != null && filter.AccAccountParentId > 0)
                    {
                        res = res.Where(s => s.AccAccountParentId.Equals(filter.AccAccountParentId));
                    }
                   
                   
                    //if (filter.IsActive != null)
                    //{
                    //    res = res.Where(s => s.IsActive == filter.IsActive);
                    //}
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


        //=================transactions_ADD================================
        #region "transactions_ADD"
        public async Task<ActionResult> Add()
        {
            setErrors();
            var chk = await permission.HasPermission(357, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(localization.GetResource1("Choose"));
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AccAccountDto obj)
        {
            setErrors();
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                return View(obj);

            }
            try
            {


                var items2 = await accServiceManager.AccAccountService.GetById(obj.AccAccountParentId ?? 0);
                var AccGroupId = await accServiceManager.AccAccountService.GetOne(s => s.AccGroupId, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                var AccountLevel = await accServiceManager.AccAccountService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);


                if (obj.Numbring == false && string.IsNullOrEmpty(obj.AccAccountCode))
                {

                    TempData.AddWarningMessage("Enteraccountnumberfirst");

                    var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                    return View(obj);
                }

                if (!string.IsNullOrEmpty(obj.AccAccountCode) && obj.Numbring == false)
                {
                    var AccAccountCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode == obj.AccAccountCode && s.FacilityId == _session.FacilityId);
                    if (AccAccountCode.Succeeded)
                    {
                        if (AccAccountCode.Data.Count() > 0)
                        {

                            TempData.AddWarningMessage("AccountNumberAlready");

                            var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                            return View(obj);
                        }

                    }

                }
                if (AccountLevel.Data != null)
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        TempData.AddWarningMessage("levelConfiguration");
                        var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {

                        TempData.AddWarningMessage("Accountlargerlevel");

                        var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {
                        TempData.AddWarningMessage("Accountlargerlevel");

                        var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }

                    if (obj.IsSub == false)
                    {
                        if (int.Parse(subAccountLevel) != AccountLevel.Data + 1)
                        {
                            TempData.AddWarningMessage("subAccountLevel");
                            var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                            return View(obj);
                        }
                    }


                }

                obj.CreatedBy = (int)_session.UserId;
                obj.FacilityId = _session.FacilityId;
                obj.CreatedOn = DateTime.UtcNow;
                obj.AccGroupId = AccGroupId.Data;
                obj.AccAccountType = 0;
                obj.DeptID =0;

                var AccAccount = await accServiceManager.AccAccountService.GetAll();

                long codeAut = 0;
                if (AccAccount.Succeeded)
                {
                    var filteredItems = AccAccount.Data.Where(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.AccAccountCode) ? Convert.ToInt64(t.AccAccountCode) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                obj.AccAccountCode = code;
                var addRes = await accServiceManager.AccAccountService.Add(obj);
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


        #endregion "transactions_Add"


        //=================transactions_Update================================
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {
            setErrors();
            var chk = await permission.HasPermission(357, PermissionType.Edit);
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
                var getItem = await accServiceManager.AccAccountService.GetForUpdate<AccAccountEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                   
                    var ddl = await GetDDlWithDefault(getItem.Data, localization.GetResource1("Choose"));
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
        public async Task<IActionResult> Edit(AccAccountEditDto obj)
        {
            setErrors();

            if (!ModelState.IsValid)
            {
                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return View(obj);
            }
            try
            {


                var AccGroupId = await accServiceManager.AccAccountService.GetOne(s => s.AccGroupId, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                var AccountLevel = await accServiceManager.AccAccountService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                string subAccountLevel = await configurationHelper.GetValue(99,_session.FacilityId);

                if (AccountLevel.Data != null)
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        TempData.AddWarningMessage("levelConfiguration");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {
                        TempData.AddWarningMessage("Accountlargerlevel");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }


                    if (obj.IsSub == false)
                    {
                        if (int.Parse(subAccountLevel) != AccountLevel.Data + 1)
                        {
                            TempData.AddWarningMessage("subAccountLevel");
                            var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                            return View(obj);
                        }
                    }


                }
                obj.AccGroupId = AccGroupId.Data;
               
                obj.FacilityId=_session.FacilityId;
                var addRes = await accServiceManager.AccAccountService.Update(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return View(obj);
            }
        }


        public async Task<IActionResult> EditPartial(string encId)
        {
            setErrors();

            var chk = await permission.HasPermission(357, PermissionType.Edit);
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
                var getItem = await accServiceManager.AccAccountService.GetForUpdate<AccAccountEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                  
                    var ddl = await GetDDlWithDefault(getItem.Data, localization.GetResource1("Choose"));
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
        public async Task<IActionResult> EditPartial(AccAccountEditDto obj)
        {
            setErrors();

            if (!ModelState.IsValid)
            {
                TempData.AddErrorMessage("Test error message in _accountsview");
                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return PartialView("_AccountView", obj);
            }
            try
            {

                var AccGroupId = await accServiceManager.AccAccountService.GetOne(s => s.AccGroupId, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                var AccountLevel = await accServiceManager.AccAccountService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);

                if (AccountLevel.Data != null)
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        TempData.AddWarningMessage("levelConfiguration");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return PartialView("_AccountView", obj);
                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {
                        TempData.AddWarningMessage("Accountlargerlevel");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return PartialView("_AccountView", obj);
                    }


                    if (obj.IsSub == false)
                    {
                        if (int.Parse(subAccountLevel) != AccountLevel.Data + 1)
                        {
                            TempData.AddWarningMessage("subAccountLevel");
                            var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                            return PartialView("_AccountView", obj);
                        }
                    }


                }
                obj.AccGroupId = AccGroupId.Data;
                obj.FacilityId = _session.FacilityId;
                var addRes = await accServiceManager.AccAccountService.Update(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));

                    return PartialView("_AccountView", obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                    return PartialView("_AccountView", obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return PartialView("_AccountView", obj);
            }
        }



        #endregion "transactions_Update"
        //=================transactions_Delete================================
        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(357, PermissionType.Delete);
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
                var del = await accServiceManager.AccAccountService.Remove(Id);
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

        //=================AccountsTree================================
        #region "AccountsTree"
        public async Task<IActionResult> AccountsTree()
        {
            int lang = _session.Language;
            var chk = await permission.HasPermission(61, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll(x => x.IsDeleted == false);
            accountVMs = accounts.Data.Select(a => new AccountVM { AccAccountId = a.AccAccountId, AccAccountName = lang == 1 ? a.AccAccountName : a.AccAccountName2 ?? a.AccAccountName, AccAccountParentId = a.AccAccountParentId }).ToList();

            List<AccountVM> mainAccounts = accountVMs
                .Where(a => a.AccAccountParentId == a.AccAccountId || a.AccAccountParentId == null)
                .ToList();

            List<AccountNode> accountsWithChildren = new List<AccountNode>();
            foreach (var mainAccount in mainAccounts)
            {
                var accountData = new AccountNode
                {
                    Id = mainAccount.AccAccountId,
                    Text = mainAccount.AccAccountName,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                accountData.Children = await GetAccountsWithChildren(mainAccount.AccAccountId);

                accountsWithChildren.Add(accountData);
            }

            // Pass the account data to the view
            return View( accountsWithChildren);
        }

        private async Task<List<AccountNode>> GetAccountsWithChildren(long accountId)
        {
            int lang = _session.Language;
            // List<Account> accounts = await _accountRepository.GetAll();
            List<AccountVM> accountVMs = new List<AccountVM>();
            var accounts = await accServiceManager.AccAccountService.GetAll(x => x.IsDeleted == false);
            accountVMs = accounts.Data.Select(a => new AccountVM { AccAccountId = a.AccAccountId, AccAccountName =  lang == 1 ? a.AccAccountName : a.AccAccountName2 ?? a.AccAccountName, AccAccountParentId = a.AccAccountParentId }).ToList();
            List<AccountVM> childAccounts = accountVMs
                .Where(a => a.AccAccountParentId == accountId && a.AccAccountParentId != a.AccAccountId)
                .ToList();

            List<AccountNode> accountNodes = new List<AccountNode>();
            foreach (var childAccount in childAccounts)
            {
                var accountNode = new AccountNode
                {
                    Id = childAccount.AccAccountId,
                    Text = childAccount.AccAccountName,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                accountNode.Children = await GetAccountsWithChildren(childAccount.AccAccountId);

                accountNodes.Add(accountNode);
            }

            return accountNodes;
        }
        [HttpGet]
        public async Task<IActionResult> GetById(long id)
        {
            setErrors();
            try
            {
                if (id == 0)
                {
                    return View("_Error", model: "Error, No id found");
                }

                var account = await accServiceManager.AccAccountService.GetForUpdate<AccAccountEditDto>(id);
                if (account.Succeeded)
                {
                    var ddl = await GetDDlWithDefault(account.Data, localization.GetResource1("Choose"));

                    return View("_AccountView", account.Data);
                }

                return View("_Error", model: $"Error, {account.Status.message}");
            }
            catch (Exception ex)
            {
                return View("_Error", model: $"EXP, {ex.Message}");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetByload()
        {
            try
            {
                setErrors();
                var dataTemp = await accServiceManager.AccAccountService.GetAll(x=>x.IsDeleted==false);
                var data = dataTemp.Data.OrderBy(S => S.AccAccountId).FirstOrDefault();
                var account = await accServiceManager.AccAccountService.GetForUpdate<AccAccountEditDto>(data.AccAccountId);
                if (account.Succeeded)
                {
                    var ddl = await GetDDlWithDefault(account.Data, localization.GetResource1("Choose"));

                    return View("_AccountView", account.Data);
                }

                return View("_Error", model: $"Error, {account.Status.message}");
            }
            catch (Exception ex)
            {
                return View("_Error", model: $"EXP, {ex.Message}");
            }
        }
        #endregion "AccountsTree"


        //=================transactions_Excel================================
        #region "transactions_Excel"
        public async Task<IActionResult> ExportExcel(AccAccountDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<AccAccountDto, AccAccountsVw>(filter, new List<AccAccountsVw>());
            try
            {
                var res = await Filter(filter);
                if (res != null && res.Count() > 0)
                {
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            return File(
                                await exportService.ExportToExcel<AccAccountsVw>(res.ToList()),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                $"AccAccount-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx");

                        case ExportFormat.Csv:
                            return File(await exportService.ExportToCsv<AccAccountsVw>(res.ToList()),
                            "application/csv",
                                "data.csv");

                        case ExportFormat.Html:
                            return File(await exportService.ExportToHtml<AccAccountsVw>(res.ToList()),
                            "application/csv",
                                "data.html");

                        case ExportFormat.Json:
                            return File(await exportService.ExportToJson<AccAccountsVw>(res.ToList()),
                            "application/json",
                                "data.json");

                        case ExportFormat.Xml:
                            return File(await exportService.ExportToXml<AccAccountsVw>(res.ToList()),
                            "application/xml",
                                "data.xml");

                        case ExportFormat.Yaml:
                            return File(await exportService.ExportToYaml<AccAccountsVw>(res.ToList()),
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
                TempData["error"] = $"EXP: {exp.Message}";
                return View("Index", model);
            }
        }

        public async Task<ActionResult> ImportExcel()
        {
            setErrors();
            var chk = await permission.HasPermission(357, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }


            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ShowData(IFormFile ccFile)
        {
            string MsgErrorCount = null;
            string MsgErrorAccountLevel = null;
            string MsgErrorsubAccountLevel = null;
            string MsgErrors = null;
            string MsgErrorsCurrency = null;
            string MsgErrorsubAccountLevellarger = null;
            string MsgErrorsCostCenter = null;

            try
            {
                List<AccAccountDto> items = new List<AccAccountDto>();

                using (var stream = new MemoryStream())
                {
                    ccFile.CopyTo(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        Dictionary<string, AccAccountDto> Subitems = new Dictionary<string, AccAccountDto>();

                        for (int row = 2; row <= rowCount; row++) // Assuming the first row contains headers
                        {
                            bool AddCount = true;
                            bool IsSub = false;
                            bool IsHelpAccount = false;
                            
                            var accAccountCode = worksheet.Cells[row, 1].Value?.ToString();
                            var Currencytemp = int.Parse(worksheet.Cells[row, 8].Value?.ToString());
                            var AccountLevel = int.Parse(worksheet.Cells[row, 7].Value?.ToString());
                            var IsSub2 = 1;// int.Parse(worksheet.Cells[row, 7].Value?.ToString());
                            var CostCenterCode = worksheet.Cells[row, 9].Value?.ToString();

                            var IsHelpAccount2 = 0;// int.Parse(worksheet.Cells[row, 10].Value?.ToString());
                       
                            if (IsSub2 == 1)
                            {
                                IsSub = true;
                            }
                            else
                            {
                                IsSub = false;
                            }

                            if (IsHelpAccount2 == 1)
                            {
                                IsHelpAccount = true;
                            }
                            else
                            {
                                IsHelpAccount = false;
                            }
                            //=========================================================
                            var CurrencyNameTemp = await mainServiceManager.SysCurrencyService.GetOne(s => s.Name, x => x.Id == Currencytemp && x.IsDeleted == false);
                            var CostCenterNameTemp = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CostCenterCode == CostCenterCode && x.IsDeleted == false);



                            if (Currencytemp != 0)
                            {
                                var CurrencyID = await mainServiceManager.SysCurrencyService.GetAll(s => s.Id == Currencytemp && s.IsDeleted == false);
                                
                                    if (CurrencyID.Data.Count() == 0|| CurrencyID == null)
                                    {
                                        MsgErrorsCurrency += accAccountCode + ",";
                                        AddCount = false;

                                    
                                }



                            }



                            if (!string.IsNullOrEmpty(accAccountCode))
                            {
                                var AccCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode == accAccountCode && s.IsDeleted == false && s.FacilityId == _session.FacilityId);
                               
                                    if (AccCode.Data.Count() > 0 || AccCode == null)
                                    {
                                        MsgErrorCount += accAccountCode + ",";
                                        AddCount = false;

                                    
                                }



                            }
                            string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);
                            if (AccountLevel != null)
                            {
                                if (string.IsNullOrEmpty(subAccountLevel))
                                {
                                    MsgErrorsubAccountLevel += accAccountCode + ",";
                                    AddCount = false;
                                }

                                if (AccountLevel >= int.Parse(subAccountLevel))
                                {
                                    MsgErrors += accAccountCode + ",";
                                    AddCount = false;


                                }
                                if (IsSub == false)
                                {
                                    if (int.Parse(subAccountLevel) != AccountLevel + 1)
                                    {
                                        MsgErrorsubAccountLevellarger += accAccountCode + ",";
                                        AddCount = false;
                                    }
                                }


                            }
                            if (CostCenterCode != null)
                            {
                                var CostCenterID = await accServiceManager.AccCostCenterService.GetAll(s => s.CostCenterCode == CostCenterCode && s.IsDeleted == false);

                                    if (CostCenterID.Data.Count() == 0 || CostCenterID == null)
                                    {
                                    MsgErrorsCostCenter += accAccountCode + ",";
                                        AddCount = false;

                                    
                                }



                            }
                            AccAccountDto item = new AccAccountDto
                            {
                                AccAccountCode = worksheet.Cells[row, 1].Value?.ToString(),
                                AccAccountName = worksheet.Cells[row, 2].Value?.ToString(),
                                AccAccountName2 = worksheet.Cells[row, 3].Value?.ToString(),
                                AccGroupId = int.Parse(worksheet.Cells[row, 4].Value?.ToString()),
                                AccAccountnameParent = worksheet.Cells[row, 5].Value?.ToString(),
                                AccAccountParentCode = worksheet.Cells[row, 6].Value?.ToString(),                                
                                AccountLevel = int.Parse(worksheet.Cells[row, 7].Value?.ToString()),
                                CurrencyId = int.Parse(worksheet.Cells[row, 8].Value?.ToString()),
                                IsSub = IsSub,
                                CostCenterCode = worksheet.Cells[row, 9].Value?.ToString(),
                                CostCenterName = CostCenterNameTemp.Data,
                                IsHelpAccount = IsHelpAccount,
                                CurrencyName = CurrencyNameTemp.Data
                            };

                            if (AddCount == true)
                            {
                                Subitems[accAccountCode] = item;
                            }
                        }

                        foreach (var subitem in Subitems.Values)
                        {
                            var accAccountParentCode = subitem.AccAccountParentCode;
                            if (accAccountParentCode != null && Subitems.ContainsKey(accAccountParentCode))
                            {
                                var parent = Subitems[accAccountParentCode];
                                if (subitem.AccountLevel < parent.AccountLevel)
                                {
                                    // التحقق من مستوى البند الابن والأب
                                    MsgErrorAccountLevel += subitem.AccAccountCode + ",";
                                    continue; // تخطي البند إذا كان مستوى الابن أصغر من مستوى الأب
                                }
                            }
                            items.Add(subitem);
                        }

                      
                        if (!string.IsNullOrEmpty(MsgErrorsCurrency))
                        {
                            MsgErrorsCurrency = MsgErrorsCurrency.Substring(0, MsgErrorsCurrency.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("DepartmentNumberIsNot") + "(" + MsgErrorsCurrency + ")";
                            return View("_ShowData", items);
                        }

                       
                        if (!string.IsNullOrEmpty(MsgErrorCount))
                        {
                            MsgErrorCount = MsgErrorCount.Substring(0, MsgErrorCount.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("AccountNumberAlready") + "(" + MsgErrorCount + ")";
                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevel))
                        {
                            MsgErrorsubAccountLevel = MsgErrorsubAccountLevel.Substring(0, MsgErrorsubAccountLevel.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("levelConfiguration") + "(" + MsgErrorsubAccountLevel + ")";

                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorAccountLevel))
                        {
                            MsgErrorAccountLevel = MsgErrorAccountLevel.Substring(0, MsgErrorAccountLevel.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Accountlargerlevel") + "(" + MsgErrorAccountLevel + ")";

                            return View("_ShowData", items);
                        }


                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevellarger))
                        {
                            MsgErrorsubAccountLevellarger = MsgErrorsubAccountLevellarger.Substring(0, MsgErrorsubAccountLevellarger.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("subAccountLevel") + "(" + MsgErrorsubAccountLevellarger + ")";

                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorsCostCenter))
                        {
                            MsgErrorsCostCenter = MsgErrorsCostCenter.Substring(0, MsgErrorsCostCenter.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("CostCenterNumberIsNot") + "(" + MsgErrorsCostCenter + ")";

                            return View("_ShowData", items);
                        }
                        
                        if (!string.IsNullOrEmpty(MsgErrors))
                        {
                            MsgErrors = MsgErrors.Substring(0, MsgErrors.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Accountlargerlevel") + "(" + MsgErrors + ")";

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
        public async Task<IActionResult> ImportExcel(IFormFile ccFile)
        {
            bool Additems = true;
            bool AddCount = true;
            bool IsSub = false;
            string MsgErrorCount = null;
            string MsgErrorAccountLevel = null;
            string MsgErrorsubAccountLevel = null;
            string MsgErrors = null;
            string MsgErrorsCurrency = null;
            string MsgErrorsubAccountLevellarger = null;
            string MsgErrorsCostCenter = null;
            bool IsHelpAccount = false;
            try
            {
                List<AccAccountDto> items = new List<AccAccountDto>();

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

                            var accAccountCode = worksheet.Cells[row, 1].Value?.ToString();
                            var Currencytemp = int.Parse(worksheet.Cells[row, 9].Value?.ToString());
                            var AccountLevel = int.Parse(worksheet.Cells[row, 8].Value?.ToString());
                            var IsSub2 = int.Parse(worksheet.Cells[row, 7].Value?.ToString());
                            var CostCenterCode = worksheet.Cells[row, 11].Value?.ToString();

                            var IsHelpAccount2 = int.Parse(worksheet.Cells[row, 10].Value?.ToString());

                            if (IsSub2 == 1)
                            {
                                IsSub = true;
                            }
                            else
                            {
                                IsSub = false;
                            }
                            if (IsHelpAccount2 == 1)
                            {
                                IsHelpAccount = true;
                            }
                            else
                            {
                                IsHelpAccount = false;
                            }
                            //=========================================================
                            var CurrencyNameTemp = await mainServiceManager.SysCurrencyService.GetOne(s => s.Name, x => x.Id == Currencytemp && x.IsDeleted == false);
                            var CostCenterNameTemp = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CostCenterCode == CostCenterCode && x.IsDeleted == false);

                            if (Currencytemp != 0)
                            {
                                var CurrencyID = await mainServiceManager.SysCurrencyService.GetAll(s => s.Id == Currencytemp && s.IsDeleted == false);
                                if (CurrencyID == null)
                                {
                                    if (CurrencyID.Data.Count() == 0)
                                    {
                                        MsgErrorsCurrency += accAccountCode + ",";
                                        AddCount = false;

                                    }
                                }



                            }



                            if (!string.IsNullOrEmpty(accAccountCode))
                            {
                                var AccCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode == accAccountCode && s.IsDeleted == false && s.FacilityId == _session.FacilityId);
                                if (AccCode == null)
                                {
                                    if (AccCode.Data.Count() > 0)
                                    {
                                        MsgErrorCount += accAccountCode + ",";
                                        AddCount = false;

                                    }
                                }



                            }
                            string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);
                            if (AccountLevel != null)
                            {
                                if (string.IsNullOrEmpty(subAccountLevel))
                                {
                                    MsgErrorsubAccountLevel += accAccountCode + ",";
                                    AddCount = false;
                                }

                                if (AccountLevel >= int.Parse(subAccountLevel))
                                {
                                    MsgErrors += accAccountCode + ",";
                                    AddCount = false;


                                }
                                if (IsSub == false)
                                {
                                    if (int.Parse(subAccountLevel) != AccountLevel + 1)
                                    {
                                        MsgErrorsubAccountLevellarger += accAccountCode + ",";
                                        AddCount = false;
                                    }
                                }


                            }

                            //=========================================================
                            if (Currencytemp != 0)
                            {
                                var CurrencyID = await mainServiceManager.SysCurrencyService.GetAll(s => s.Id == Currencytemp && s.IsDeleted == false);
                               
                                    if (CurrencyID.Data.Count() == 0|| CurrencyID == null)
                                    {
                                        MsgErrorsCurrency += accAccountCode + ",";
                                        Additems = false;

                                    }

                               

                            }






                            if (!string.IsNullOrEmpty(accAccountCode))
                            {
                                var AccCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode == accAccountCode && s.IsDeleted == false && s.FacilityId == _session.FacilityId);
                                if (AccCode == null)
                                {
                                    if (AccCode.Data.Count() > 0)
                                    {
                                        MsgErrorCount += accAccountCode + ",";
                                        Additems = false;

                                    }

                                }

                            }
                            if (AccountLevel != null)
                            {
                                if (string.IsNullOrEmpty(subAccountLevel))
                                {
                                    MsgErrorsubAccountLevel += accAccountCode + ",";
                                    Additems = false;
                                }

                                if (AccountLevel >= int.Parse(subAccountLevel))
                                {
                                    MsgErrors += accAccountCode + ",";
                                    Additems = false;


                                }

                                if (IsSub == false)
                                {
                                    if (int.Parse(subAccountLevel) != AccountLevel + 1)
                                    {
                                        MsgErrorsubAccountLevellarger += accAccountCode + ",";
                                        Additems = false;
                                    }
                                }


                            }
                            if (CostCenterCode != null)
                            {
                                var CostCenterID = await accServiceManager.AccCostCenterService.GetAll(s => s.CostCenterCode == CostCenterCode && s.IsDeleted == false);

                                if (CostCenterID.Data.Count() == 0 || CostCenterID == null)
                                {
                                    MsgErrorsCostCenter += accAccountCode + ",";
                                    Additems = false;


                                }



                            }

                            AccAccountDto item = new AccAccountDto
                            {
                                AccAccountCode = worksheet.Cells[row, 1].Value?.ToString(),
                                AccAccountName = worksheet.Cells[row, 2].Value?.ToString(),
                                AccAccountName2 = worksheet.Cells[row, 3].Value?.ToString(),
                                AccGroupId = int.Parse(worksheet.Cells[row, 4].Value?.ToString()),
                                AccAccountParentCode = worksheet.Cells[row, 5].Value?.ToString(),
                                AccAccountnameParent = worksheet.Cells[row, 6].Value?.ToString(),
                                AccountLevel = int.Parse(worksheet.Cells[row, 8].Value?.ToString()),
                                CurrencyId = int.Parse(worksheet.Cells[row, 9].Value?.ToString()),
                                IsSub = IsSub,
                                CostCenterCode = worksheet.Cells[row, 9].Value?.ToString(),
                                IsHelpAccount = IsHelpAccount
                            };


                            if (Additems == true)
                            {
                                items.Add(item);
                            }
                        }

                        foreach (var item in items)
                        {
                            AddCount = true;

                            if (item.AccAccountCode == item.AccAccountParentCode)
                            {
                                continue; // تجاهل إضافة العنصر الأصلي
                            }

                            var parent = items.FirstOrDefault(x => x.AccAccountCode == item.AccAccountParentCode);

                            if (parent != null)
                            {
                                if (item.AccountLevel < parent.AccountLevel)
                                {
                                    // التحقق من مستوى المركز التكلفة الابن والأب
                                    MsgErrorAccountLevel += item.AccAccountCode + ",";
                                    AddCount = false;
                                }

                                parent.Children ??= new List<AccAccountDto>();
                                parent.Children.Add(item);
                            }
                        }

                        if (AddCount == true && Additems == true)
                        {


                            foreach (var item in items)
                            {
                                if (!string.IsNullOrEmpty(item.AccAccountParentCode) && !HashItems.Contains(item.AccAccountCode))
                                {
                                    await SaveItem(item, items, HashItems);
                                }
                            }


                            TempData.AddSuccessMessage("success");
                            return RedirectToAction(nameof(Index));

                        }

                        if (!string.IsNullOrEmpty(MsgErrorsCurrency))
                        {
                            MsgErrorsCurrency = MsgErrorsCurrency.Substring(0, MsgErrorsCurrency.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("CurrencyNumberIsNot") + "(" + MsgErrorsCurrency + ")";
                            return RedirectToAction(nameof(Index));
                        }

                       
                        if (!string.IsNullOrEmpty(MsgErrorCount))
                        {
                            MsgErrorCount = MsgErrorCount.Substring(0, MsgErrorCount.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("AccountNumberAlready") + "(" + MsgErrorCount + ")";
                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevel))
                        {
                            MsgErrorsubAccountLevel = MsgErrorsubAccountLevel.Substring(0, MsgErrorsubAccountLevel.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("levelConfiguration") + "(" + MsgErrorsubAccountLevel + ")";

                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrorAccountLevel))
                        {
                            MsgErrorAccountLevel = MsgErrorAccountLevel.Substring(0, MsgErrorAccountLevel.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Accountlargerlevel") + "(" + MsgErrorAccountLevel + ")";

                            return RedirectToAction(nameof(Index));
                        }

                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevellarger))
                        {
                            MsgErrorsubAccountLevellarger = MsgErrorsubAccountLevellarger.Substring(0, MsgErrorsubAccountLevellarger.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("subAccountLevel") + "(" + MsgErrorsubAccountLevellarger + ")";

                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrors))
                        {
                            MsgErrors = MsgErrors.Substring(0, MsgErrors.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Accountlargerlevel") + "(" + MsgErrors + ")";

                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrorsCostCenter))
                        {
                            MsgErrorsCostCenter = MsgErrorsCostCenter.Substring(0, MsgErrorsCostCenter.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("CostCenterNumberIsNot") + "(" + MsgErrorsCostCenter + ")";

                            return RedirectToAction(nameof(Index));

                        }
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction(nameof(Index));

            }
        }
        private async Task SaveItem(AccAccountDto item, List<AccAccountDto> items, HashSet<string> HashItems)
        {
            item.CreatedBy = (int)_session.UserId;
            item.FacilityId = _session.FacilityId;
            item.CreatedOn = DateTime.UtcNow;

            var addRes = await accServiceManager.AccAccountService.Add(item);
            if (addRes.Succeeded)
            {
                if (item.AccAccountCode == item.AccAccountParentCode)
                {
                    var del = await accServiceManager.AccAccountService.UpdateParentId(addRes.Data.AccAccountId);
                }


                var addedItem = addRes.Data;
                item.Children ??= new List<AccAccountDto>();
                item.Children.ForEach(childItem => childItem.AccAccountParentId = addedItem.AccAccountId); // تعيين رقم الأب لكل ابن

                HashItems.Add(item.AccAccountCode);

                if (item.Children != null)
                {
                    foreach (var childItem in item.Children)
                    {
                        if (!HashItems.Contains(childItem.AccAccountCode))
                        {
                            var child = items.FirstOrDefault(x => x.AccAccountCode == childItem.AccAccountCode);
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
                TempData.AddErrorMessage($"{addRes.Status.message}");
            }
        }



        #endregion "transactions_Excel"
   
    }
}
