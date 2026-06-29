using Logix.Application.DTOs.GB;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.Main;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Logix.Application.Extensions;

using Logix.Application.Common;
using System.Globalization;
using System.Security.Principal;
using OfficeOpenXml;
using Logix.Domain.GB;
using Microsoft.Extensions.Options;
using AutoMapper;
using System.Linq;
using Logix.Application.DTOs.Main;
using Microsoft.EntityFrameworkCore;
using Logix.Application.Services.GB;
using Polly;
using Microsoft.CodeAnalysis.Differencing;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappBusiness.CloudApi.Webhook;
using NuGet.Protocol;
using Logix.Infrastructure.Resources;
using System.Diagnostics;
using OfficeOpenXml.Style;
using System.Drawing;
using Logix.Application.DTOs.OPM;
using Logix.Domain.ACC;
using YamlDotNet.Core.Tokens;
using NuGet.Packaging;
using Logix.Infrastructure.Repositories;
using Castle.MicroKernel.Registration;
using Logix.Application.Interfaces.IRepositories;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Security.Policy;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class InitialCreditsController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IGbServiceManager gbServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IPMServiceManager pMServiceManager;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IFilesHelper filesHelper;
        private readonly IExportService exportService;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly IMapper mapper;
        private readonly ISessionHelper _session;


        public InitialCreditsController(IMainServiceManager mainServiceManager
            , IAccServiceManager accServiceManager, IGbServiceManager gbServiceManager, IPermissionHelper permission, ISessionHelper session
            , IPMServiceManager pMServiceManager
            , ISysConfigurationHelper configurationHelper,
            IFilesHelper filesHelper,
             IExportService exportService
            , IDDListHelper listHelper,
             ILocalizationService localization,
            IMapper mapper)
        {
            this.mainServiceManager = mainServiceManager;
            this.accServiceManager = accServiceManager;
            this.gbServiceManager = gbServiceManager;
            this.permission = permission;
            this.session = session;
            this.pMServiceManager = pMServiceManager;
            this.configurationHelper = configurationHelper;
            this.filesHelper = filesHelper;
            this.exportService = exportService;
            this.listHelper = listHelper;
            this.localization = localization;
            this.mapper = mapper;
            _session = session;
        }
        //=================transactions================================
       
        
        #region "transactions_load"
     

     
        public async Task<DDLViewModel> GetDDl(String defaultText)
        {
            var ddlvm = new DDLViewModel();

            int lang = session.Language;

            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = null;
            if (itemsExpenses.Succeeded)
            {
                GetGroupId += itemsExpenses.Data + ",";

            }
            if (itemsIncome.Succeeded)
            {
                GetGroupId += itemsIncome.Data + ",";
            }
            var AccGroupId = GetGroupId.Split(',');
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }),hasDefault:false, defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
            var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deParent = allParent.Data;
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd2(BudgTransactionDto model, string defaultText)
        {

            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            ViewData["DDL"] = ddlvm;



            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(BudgTransactionEditDto model)
        {

            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();
            int lang = session.Language;




            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
   
        #endregion "transactions_load"




        #region "transactions"

        //=================transactions_Search================================
        #region "transactions_Search"

        public async Task<IActionResult> Index(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1930, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(localization.GetResource1("All"));

            var model = new SearchVM<BudgTransactionDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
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


        [NonAction]
        public async Task<IQueryable<BudgTransactionVw>?> Filter(BudgTransactionDto filter)
        {
            try
            {
                var items = await gbServiceManager.BudgTransactionsService.GetAllVW(a =>
                                   a.FlagDelete == false &&
                                   a.DocTypeId == 1 &&
                                   a.FinYear == session.FinYear &&
                                   a.FacilityId == _session.FacilityId &&
                                   (filter.Code == null || (a.Code != null && a.Code.CompareTo(filter.Code) >= 0 && a.Code != null && a.Code.CompareTo(filter.Code2) <= 0)) &&
                                   (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                               ); if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return res;
                    }

                    if (!string.IsNullOrEmpty(filter.AccAccountCode) || !string.IsNullOrEmpty(filter.AccAccountName))
                    {
                        var details = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);

                        if (filter.AccAccountCode != null)
                        {
                            //===============
                            /*  var ids = details.Data.Where(d => d.AccAccountCode == filter.AccAccountCode).Select(c => c.TId).ToList();
                              var allIds = res.Select(d=>d.Id).ToList();
                              res = res.Where(s => ids.Contains(s.Id) );*/
                            res = res.Where(s => details.Data.Any(d => d.TId == s.Id && d.AccAccountCode == filter.AccAccountCode));
                        }
                        if (filter.AccAccountName != null)
                        {

                            res = res.Where(s => details.Data.Any(d => d.TId == s.Id && d.AccAccountName != null && d.AccAccountName.Contains(filter.AccAccountName)));
                        }
                    }

                  


                    if (filter.StartDate != null)
                    {
                        DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                    }

                    if (filter.EndDate != null)
                    {
                        DateTime endDate = DateTime.ParseExact(filter.EndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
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

 //       public async Task<IQueryable<BudgTransactionVw>?> Filter(BudgTransactionDto filter)
 //       {
 //           try
 //           {
 //               var items = await gbServiceManager.BudgTransactionsService.GetAllVW(a =>
 //                   a.FlagDelete == false &&
 //                   a.DocTypeId == 1 &&
 //                   a.FinYear == session.FinYear &&
 //                   a.FacilityId == _session.FacilityId &&
 //                   (filter.Code == null || (a.Code != null && a.Code.CompareTo(filter.Code) >= 0 && a.Code != null && a.Code.CompareTo(filter.Code2) <= 0)) &&
 //                   (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
 //               );

 ////               if (!string.IsNullOrEmpty(filter.AccAccountCode) || !string.IsNullOrEmpty(filter.AccAccountName))
 ////               {
 ////                   var detailsTask = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
 ////                   var details = detailsTask.Data;
 ////                   items = items.Data.Where(a =>
 ////    (filter.AccAccountCode == null || details.Any(d => d.TId == a.Id && d.AccAccountCode == filter.AccAccountCode)) &&
 ////    (filter.AccAccountName == null || details.Any(d => d.TId == a.Id && d.AccAccountName != null && d.AccAccountName.Contains(filter.AccAccountName)))
 ////).AsQueryable();
 ////               }

 //               var itemsList = items.Data.ToList();

 //               if (itemsList.Count > 0)
 //               {
 //                   return itemsList.AsQueryable();
 //               }

 //               TempData.AddErrorMessage("No items found.");
 //               return null;
 //           }
 //           catch (Exception ex)
 //           {
 //               TempData.AddErrorMessage($"{ex.Message}");
 //               return null;
 //           }
 //       }        //{
     

        #endregion "transactions_Search"

        //=================transactions_ADD================================
        #region "transactions_ADD"
        public async Task<ActionResult> Add()
        {
            
            var chk = await permission.HasPermission(1930, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(localization.GetResource1("Choose"));
            session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
            var detailes = new List<BudgTransactionDetaileDto>();
            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd, detailes);

            return View(new BudgTransactionDto());
        }

        [HttpPost]
        public async Task<IActionResult> Add(BudgTransactionDto obj, IFormFile? file)
        {
            await GetDDl(localization.GetResource1("Choose"));

            if (!ModelState.IsValid)
            {
                return View(obj);

            }
            try
            {
                var Detailes2 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd);
                if (Detailes2.Count == 0)
                {

                    TempData.AddWarningMessage("Addrecordsfirst");
                    return View(obj);
                }


                if (file != null && file.Length > 0)
                {
                    var addFile = await filesHelper.SaveFile(file, "AllFiles");
                    if (!string.IsNullOrEmpty(addFile))
                    {
                        obj.AttachFile = addFile;
                    }
                }
                var vm = new BudgTransactionVM { BudgTransactionDto = obj };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false  && x.FacilityId == _session.FacilityId);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                var items = await gbServiceManager.BudgTransactionsService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                long codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data.Where(x =>x.FinYear==_session.FinYear && x.DocTypeId == 1 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionDto.DateGregorian.Substring(0, 4));
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.Code) ? Convert.ToInt64(t.Code) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                vm.Children.AddRange(_session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd));
                string CurrencyId ;
                 CurrencyId = await configurationHelper.GetValue(277, _session.FacilityId);
               if (string.IsNullOrEmpty(CurrencyId))
                {
                    CurrencyId = "1";
                }
                var dataTemp = await mainServiceManager.SysExchangeRateService.GetAll(x => x.CurrencyFromID == int.Parse(CurrencyId));
                  var Exchange = dataTemp.Data.OrderBy(S => S.ExchangeDate).FirstOrDefault();
                vm.BudgTransactionDto.PeriodId = _session.PeriodId;
                vm.BudgTransactionDto.CurrencyId = int.Parse(CurrencyId);
                vm.BudgTransactionDto.ExchangeRate = Exchange.ExchangeRate;
                vm.BudgTransactionDto.FacilityId = _session.FacilityId;
                vm.BudgTransactionDto.FinYear = _session.FinYear;
                vm.BudgTransactionDto.DocTypeId = 1;
                vm.BudgTransactionDto.StatusId = 2;
                vm.BudgTransactionDto.IsDeleted = false;
                vm.BudgTransactionDto.CreatedOn = DateTime.UtcNow;
                vm.BudgTransactionDto.Code = code;
                vm.BudgTransactionDto.CreatedBy = (int)_session.UserId;
                var addRes = await gbServiceManager.BudgTransactionsService.AddDel(vm);
                if (addRes.Succeeded)
                { 
                    ViewData["Code"] = addRes.Data.Code;
                    var detailes = new List<BudgTransactionDetaileDto>();
                    _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd, detailes);

                    var addFile = await filesHelper.SaveFiles(addRes.Data.Id, 125);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }

                    TempData.AddSuccessMessage("success");
                    obj = new BudgTransactionDto();
                    obj.Id = addRes.Data.Id;
                    return View(obj);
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
        //=================transactions_Update================================
        #region "transactions_Update"

        public async Task<IActionResult> Edit(string encId)
        {
          
            var chk = await permission.HasPermission(1930, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(localization.GetResource1("Choose"));
            session.AddData<List<SysFileDto>>(SessionKeys.EditTempFiles, new List<SysFileDto>());
            if (string.IsNullOrEmpty(encId))
            {
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var detailes = new List<BudgTransactionDetaileDto>();
                _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit, detailes);

                long mainId = EncryptionHelper.Decrypt<long>(encId);
                ViewData["Edit"] = mainId;
                var getItem = await gbServiceManager.BudgTransactionsService.GetForUpdate<BudgTransactionEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    await HandleDetaileEdit(getItem.Data.Id);
                    await filesHelper.HandleFilesEdit(mainId, 125);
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
        public async Task<IActionResult> Edit(BudgTransactionEditDto obj, IFormFile? file)
        {

            if (!ModelState.IsValid)
            {
               
                return View(obj);
            }
            await GetDDl(localization.GetResource1("Choose"));

            try
            {

              
                var Detailes2 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit);


                if (Detailes2.Count == 0)
                {

                    TempData.AddWarningMessage("Addrecordsfirst");
                    return View(obj);
                }

                var vm = new BudgTransactionEditVM { BudgTransactionEditDto = obj };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false && x.FacilityId==_session.FacilityId);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    ViewData["Edit"] = obj.Id;
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                vm.Children.AddRange(_session.GetData<List<BudgTransactionDetaileEditDto>>(SessionKeys.InitialCreditsEdit));
                vm.BudgTransactionEditDto.DocTypeId = 1;
                vm.BudgTransactionEditDto.StatusId = 2;
                vm.BudgTransactionEditDto.IsDeleted = false;
                vm.BudgTransactionEditDto.FinYear = _session.FinYear;
                var addRes = await gbServiceManager.BudgTransactionsService.UpdateDel(vm);
                if (addRes.Succeeded)
                {
                    await filesHelper.UpdateFiles(addRes.Data.Id, 125);
                    TempData.AddSuccessMessage("success");
                    ViewData["Edit"] = addRes.Data.Id;
                    return View(obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    ViewData["Edit"] = addRes.Data.Id;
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
        //=================transactions_Delete================================

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1930, PermissionType.Delete);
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
                var del = await gbServiceManager.BudgTransactionsService.Remove(Id);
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
      





   

        //==============transactions_Detailes_Add=======

        #region "transactions_Detailes_Add"
        public async Task<IActionResult> DetaileAdd()
        {
            var ddl = await GetDDl(localization.GetResource1("Choose"));

            return PartialView();

        }

        [HttpPost]
        public async Task<IActionResult> DetaileAdd(BudgTransactionDetaileDto obj)
        {
            await GetDDl(localization.GetResource1("Choose"));

            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {

                        return PartialView("_AddDetaileCredits", obj);
                    }
                    var Detailes = session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd);

                    if (Detailes == null)
                    {
                        Detailes = new List<BudgTransactionDetaileDto>();
                    }

                    var AcountData = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountCode == obj.AccAccountCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                    if (obj.CostCenterCode != null)
                    {
                        var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == obj.CostCenterCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);

                        if (CostCenterId.Data > 0)
                        {
                            obj.CcId = CostCenterId.Data;
                        }
                        else
                        {
                            obj.CcId = 0;
                        }
                            
                        }
                    if (AcountData.Data!= null)
                    {
                        if (AcountData.Data.AccAccountId == 0)
                        {
                            TempData["testError"] = localization.GetMessagesResource("AccAccountNotfind");
                            return PartialView("_AddDetaileCredits", obj);
                        }
                        else
                        {
                            var AcountIdCount = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == AcountData.Data.AccAccountId && x.Finyear == _session.FinYear && x.IsDeleted == false && x.DocTypeId == 1);
                            if (AcountIdCount.Data.Count() > 0)
                            {

                                TempData["testError"] = localization.GetMessagesResource("ItemscurrentlyExists");
                                return PartialView("_AddDetaileCredits", obj);
                            }

                        }

                    }


                    obj.ReferenceTypeId = 1;
                    obj.IncreasId = Detailes.Count + 1;
                    obj.AccAccountId = AcountData.Data.AccAccountId;
                    obj.AccGroupId = AcountData.Data.AccGroupId;
                    obj.TypeID = 1;

                    obj.IsDeleted = false;
                    var temp = Detailes.Where(x => x.AccAccountId == obj.AccAccountId).ToList();
                    if (temp.Count == 0 || temp == null)
                    {
                        Detailes.Add(obj);
                      
                        _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd ,Detailes);
                        var Detailes4 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd);
                        obj = new BudgTransactionDetaileDto();
                        return PartialView("_AddDetaileCredits",obj);
                    }
                    else
                    {
                        
                        TempData["testError"] = localization.GetMessagesResource("AccountcurrentlyExists");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["testError"] = $"Exp: {ex.Message}";
                return PartialView("_AddDetaileCredits", obj);
            }

            return PartialView("_AddDetaileCredits");
        }

    
        public IActionResult DetaileDelete(int Id)
        {
            try
            {
                if (Id != 0)
                {
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd);
                    if (Detailes != null)
                    {
                        var itemToRemove = Detailes.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            Detailes.Remove(itemToRemove);
                            UpdateIncreasId(Detailes);
                            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsAdd, Detailes);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return PartialView($"<div class='text-danger'>Error: {ex.Message} </div>");
            }
            return PartialView("_AddDetaileCredits");
        }


        public void UpdateIncreasId(List<BudgTransactionDetaileDto> Detailes)
        {
            if (Detailes != null)
            {
                int No = 1;
                foreach (var detaile in Detailes)
                {
                    detaile.IncreasId = No;
                    No += No;
                }
            }
        }




        #endregion "transactions_Detailes_Add"




        //=========transactions_Detailes_Edit===============

        #region "transactions_Detailes_Edit"



        

        private async Task HandleDetaileEdit(long Id)
        {
            int lang = session.Language;
            if (Id != 0)
            {
                var model = await gbServiceManager.BudgTransactionDetaileService.GetAll(x => x.TId == Id && x.IsDeleted == false);
                var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit);
                if (Detailes == null)
                {
                    Detailes = new List<BudgTransactionDetaileDto>();
                }
                var No = 1;
                if (model != null)
                {
                    foreach (var obj in model.Data)
                    {
                        obj.IncreasId++;    
                            if (lang == 1)
                        {
                            var AcountData = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);
                            obj.AccAccountName = AcountData.Data.AccAccountName;
                            obj.CostCenterName = CostCenterName.Data;
                            obj.AccGroupId = AcountData.Data.AccGroupId;
                        }
                            else if (lang == 2)
                        {
                            var AcountData = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName2, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);
                            obj.AccAccountName = AcountData.Data.AccAccountName2;
                            obj.AccGroupId = AcountData.Data.AccGroupId;
                            obj.CostCenterName = CostCenterName.Data;
                        }
                        var AcountCode = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountCode, x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                        var CostCenterCode = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterCode, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);

                        obj.IncreasId = Detailes.Count + 1;
                        obj.AccAccountCode = AcountCode.Data;
                        obj.CostCenterCode = CostCenterCode.Data;

                        var NatureAccount = await accServiceManager.AccGroupService.GetOne(x => x.NatureAccount, s => s.AccGroupId == obj.AccGroupId && s.FacilityId == _session.FacilityId);
                        if (NatureAccount != null)
                        {
                            if (NatureAccount.Data == 1)
                            {
                                obj.Value = obj.Credit;
                              

                            }
                            else if (NatureAccount.Data == -1)

                            {
                                obj.Value = obj.Debit;

                            }
                        }
                        
                        var temp = Detailes.ToList();
                        if (temp != null)
                        {
                            Detailes.Add(obj);
                            No += No;
                        }
                    }
                    _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit, Detailes);

                }
                else
                {
                }



            }
        }
        public IActionResult DetaileDeleteInEdit(int Id)
        {
            try
            {
                if (Id != 0)
                {
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit);
                    if (Detailes != null)
                    {
                        var itemToRemove = Detailes.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            if (itemToRemove.IncreasId == 0)
                            {
                                Detailes.Remove(itemToRemove);
                                UpdateIncreasId(Detailes);
                            }
                            else
                            {
                                foreach (var item in Detailes)
                                {
                                    if (item.IncreasId == Id)
                                    {
                                        item.IsDeleted = true;
                                        item.ModifiedBy = (int)session.UserId;
                                        item.ModifiedOn = DateTime.Now;
                                    }
                                }
                            }

                            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit, Detailes);

                        }
                    }
                }
                else
                {
                    TempData["testErrorEdit"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_EditDetaileCredits");
            }
            catch (Exception ex)
            {
                TempData["testErrorEdit"] = $"Exp: {ex.Message}";
                return PartialView("_EditDetaileCredits");
            }

        }

        [HttpPost]
        public async Task<IActionResult> DetaileAddInEdit(BudgTransactionDetaileDto obj)
        {

          await GetDDl(localization.GetResource1("Choose"));

            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {


                        return PartialView("_EditDetaileCredits", obj);
                    }
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit);
                    if (Detailes == null)
                    {
                        Detailes = new List<BudgTransactionDetaileDto>();
                    }

                    var AcountData = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountCode == obj.AccAccountCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                    if (obj.CostCenterCode != null)
                    {
                        var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == obj.CostCenterCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                        if(CostCenterId.Data>0)
                        {
                            obj.CcId = CostCenterId.Data;
                        }
                        else
                        {
                            obj.CcId = 0;
                        }


                    



                    }

                    if (AcountData.Data != null)
                    {
                        if (AcountData.Data.AccAccountId == 0)
                        {
                            TempData["testErrorEdit"] = localization.GetMessagesResource("AccAccountNotfind");
                            return PartialView("_EditDetaileCredits", obj);
                        }
                        else
                        {
                            var AcountIdCount = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == AcountData.Data.AccAccountId && x.Finyear == _session.FinYear && x.IsDeleted == false && x.DocTypeId == 1 && x.FacilityId == _session.FacilityId);
                            if (AcountIdCount.Data.Count() > 0)
                            {

                                TempData["testErrorEdit"] = localization.GetMessagesResource("ItemscurrentlyExists");
                                return PartialView("_EditDetaileCredits", obj);
                            }

                        }

                    }




                    obj.ReferenceTypeId = 1;
                    obj.IncreasId = Detailes.Count + 1;
                    obj.AccAccountId = AcountData.Data.AccAccountId;
                    obj.AccGroupId= AcountData.Data.AccGroupId;
                    obj.TypeID = 1;
                    
                    obj.IsDeleted = false;
                    var temp = Detailes.Where(x => x.AccAccountId == obj.AccAccountId).ToList();
                    if (temp.Count == 0 || temp == null)
                    {
                        Detailes.Add(obj);
                        _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit, Detailes);
                        var Detailes4 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsEdit);
                        obj = new BudgTransactionDetaileDto();
                        return PartialView("_EditDetaileCredits", obj);
                    }
                    else
                    {
                        TempData["testErrorEdit"] = localization.GetMessagesResource("AccountcurrentlyExists");

                    }
                }

            }
            catch (Exception ex)
            {
                TempData["testErrorEdit"] = $"Exp: {ex.Message}";
                return PartialView("_EditDetaileCredits", obj);
            }
            obj = new BudgTransactionDetaileDto();
            return PartialView("_EditDetaileCredits", obj);

        }


        #endregion "transactions_Detailes_Edit"

        //=================transactions_Excel================================
        #region "transactions_Repetition"
        public async Task<IActionResult> Edit2(string encId)
        {
            var chk = await permission.HasPermission(1930, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(localization.GetResource1("Choose"));
            session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
            if (string.IsNullOrEmpty(encId))
            {
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var detailes = new List<BudgTransactionDetaileDto>();
                _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont, detailes);

                long mainId = EncryptionHelper.Decrypt<long>(encId);
                var getItem = await gbServiceManager.BudgTransactionsService.GetForUpdate<BudgTransactionEditDto>(mainId);
             
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var obj = mapper.Map<BudgTransactionDto>(getItem.Data);
                    obj.Id = 0;
                    await HandleDetaileEdit2(getItem.Data.Id);
                    await filesHelper.HandleFilesAdd(mainId, 125);
                    return View(obj);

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
        public async Task<IActionResult> Edit2(BudgTransactionDto obj, IFormFile? file)
        {

            await GetDDl(localization.GetResource1("Choose"));
            if (!ModelState.IsValid)
            {
                return View(obj);

            }
            try
            {
                var Detailes2 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont);
                if (Detailes2.Count == 0)
                {

                    TempData.AddWarningMessage("Addrecordsfirst");
                    return View(obj);
                }


                if (file != null && file.Length > 0)
                {
                    var addFile = await filesHelper.SaveFile(file, "AllFiles");
                    if (!string.IsNullOrEmpty(addFile))
                    {
                        obj.AttachFile = addFile;
                    }
                }
                var vm = new BudgTransactionVM { BudgTransactionDto = obj };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                var items = await gbServiceManager.BudgTransactionsService.GetAll(x=> x.FacilityId == _session.FacilityId);
                long codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data.Where(x => x.FinYear == _session.FinYear && x.DocTypeId == 1 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionDto.DateGregorian.Substring(0, 4));
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.Code) ? Convert.ToInt64(t.Code) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                vm.Children.AddRange(_session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont));
                string CurrencyId;
                CurrencyId = await configurationHelper.GetValue(277, _session.FacilityId);
                if (string.IsNullOrEmpty(CurrencyId))
                {
                    CurrencyId = "1";
                }
                var dataTemp = await mainServiceManager.SysExchangeRateService.GetAll(x => x.CurrencyFromID == int.Parse(CurrencyId));
                var Exchange = dataTemp.Data.OrderBy(S => S.ExchangeDate).FirstOrDefault();
                vm.BudgTransactionDto.PeriodId = _session.PeriodId;
                vm.BudgTransactionDto.CurrencyId = int.Parse(CurrencyId);
                vm.BudgTransactionDto.ExchangeRate = Exchange.ExchangeRate;
                vm.BudgTransactionDto.FacilityId = _session.FacilityId;
                vm.BudgTransactionDto.FinYear = _session.FinYear;
                vm.BudgTransactionDto.DocTypeId = 1;
                vm.BudgTransactionDto.StatusId = 2;
                vm.BudgTransactionDto.IsDeleted = false;
                vm.BudgTransactionDto.CreatedOn = DateTime.UtcNow;
                vm.BudgTransactionDto.Code = code;
                vm.BudgTransactionDto.CreatedBy = (int)_session.UserId;
                var addRes = await gbServiceManager.BudgTransactionsService.AddDel(vm);
                if (addRes.Succeeded)
                {
                    ViewData["Code"] = addRes.Data.Code;
                    var detailes = new List<BudgTransactionDetaileDto>();
                    _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont, detailes);

                    var addFile = await filesHelper.SaveFiles(addRes.Data.Id, 125);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }
                    obj.Id = addRes.Data.Id;
                    TempData.AddSuccessMessage("success");
                    return View(obj);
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

        #endregion "transactions_Repetition"
        #region "transactions Repetition_Detailes_Edit"

        private async Task HandleDetaileEdit2(long Id)
        {
            int lang = session.Language;
            if (Id != 0)
            {
                var model = await gbServiceManager.BudgTransactionDetaileService.GetAll(x => x.TId == Id && x.IsDeleted == false);
                var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont);
                if (Detailes == null)
                {
                    Detailes = new List<BudgTransactionDetaileDto>();
                }
                var No = 1;
                if (model != null)
                {
                    foreach (var obj in model.Data)
                    {
                        obj.Id =0;    
                        obj.IncreasId++;
                        if (lang == 1)
                        {
                            var AcountData = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);
                            obj.AccAccountName = AcountData.Data.AccAccountName;
                            obj.CostCenterName = CostCenterName.Data;
                            obj.AccGroupId = AcountData.Data.AccGroupId;
                        }
                        else if (lang == 2)
                        {
                            var AcountData = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName2, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);
                            obj.AccAccountName = AcountData.Data.AccAccountName2;
                            obj.CostCenterName = CostCenterName.Data;
                            obj.AccGroupId = AcountData.Data.AccGroupId;
                        }
                        var AcountCode = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountCode, x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                        var CostCenterCode = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterCode, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);

                        obj.IncreasId = Detailes.Count + 1;
                        obj.AccAccountCode = AcountCode.Data;

                        obj.CostCenterCode = CostCenterCode.Data;
                        var NatureAccount = await accServiceManager.AccGroupService.GetOne(x => x.NatureAccount, s => s.AccGroupId == obj.AccGroupId);
                        if (NatureAccount != null)
                        {
                            if (NatureAccount.Data == 1)
                            {
                                obj.Value = obj.Credit;


                            }
                            else if (NatureAccount.Data == -1)

                            {
                                obj.Value = obj.Debit;

                            }
                        }
                        var temp = Detailes.ToList();
                        if (temp != null)
                        {
                            Detailes.Add(obj);
                            No += No;
                        }
                    }
                    _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont, Detailes);

                }
                else
                {
                }



            }
        }




        public async Task<IActionResult> DetaileDeleteInEdit2(int Id)
        {
            await GetDDl(localization.GetResource1("Choose"));
            try
            {
                if (Id != 0)
                {
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont);
                    if (Detailes != null)
                    {
                        var itemToRemove = Detailes.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            if (itemToRemove.IncreasId == 0)
                            {
                                Detailes.Remove(itemToRemove);
                                UpdateIncreasId(Detailes);
                            }
                            else
                            {
                                foreach (var item in Detailes)
                                {
                                    if (item.IncreasId == Id)
                                    {
                                        item.IsDeleted = true;
                                        item.ModifiedBy = (int)session.UserId;
                                        item.ModifiedOn = DateTime.Now;
                                    }
                                }
                            }

                            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont, Detailes);

                        }
                    }
                }
                else
                {
                    TempData["testErrorEdit"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_EditDetaileCredits2");
            }
            catch (Exception ex)
            {
                TempData["testErrorEdit"] = $"Exp: {ex.Message}";
                return PartialView("_EditDetaileCredits2");
            }

        }

        [HttpPost]
        public async Task<IActionResult> DetaileAddInEdit2(BudgTransactionDetaileDto obj)
        {

            await GetDDl(localization.GetResource1("Choose"));
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {


                        return PartialView("_EditDetaileCredits2", obj);
                    }
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont);
                    if (Detailes == null)
                    {
                        Detailes = new List<BudgTransactionDetaileDto>();
                    }

                    var AcountData = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountCode == obj.AccAccountCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                    if (obj.CostCenterCode != null)
                    {
                        var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == obj.CostCenterCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);

                        if (CostCenterId.Data > 0)
                        {
                            obj.CcId = CostCenterId.Data;
                        }
                        else
                        {
                            obj.CcId = 0;
                        }
                           

                    }

                    if (AcountData.Data.AccAccountId == 0)
                    {
                        TempData["testErrorEdit"] = localization.GetMessagesResource("AccAccountNotfind");
                        return PartialView("_EditDetaileCredits2", obj);
                    }
                    else
                    {
                        var AcountIdCount = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == AcountData.Data.AccAccountId && x.Finyear == _session.FinYear && x.IsDeleted == false && x.DocTypeId == 1);
                        if (AcountIdCount.Data.Count() > 0)
                        {

                            TempData["testErrorEdit"] = localization.GetMessagesResource("ItemscurrentlyExists");
                            return PartialView("_EditDetaileCredits2", obj);
                        }

                    }


                 
                    obj.ReferenceTypeId = 1;
                    obj.IncreasId = Detailes.Count + 1;
                    obj.AccAccountId = AcountData.Data.AccAccountId;
                    obj.TypeID =1;
                    obj.AccGroupId = AcountData.Data.AccGroupId;
                    obj.IsDeleted = false;
                    var temp = Detailes.Where(x => x.AccAccountId == obj.AccAccountId).ToList();
                    if (temp.Count == 0 || temp == null)
                    {
                        Detailes.Add(obj);
                        _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont, Detailes);
                        var Detailes4 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont);

                    }
                    else
                    {
                        TempData["testErrorEdit"] = localization.GetMessagesResource("AccountcurrentlyExists");

                    }
                }

            }
            catch (Exception ex)
            {
                TempData["testErrorEdit"] = $"Exp: {ex.Message}";
                return PartialView("_EditDetaileCredits2", obj);
            }

            return PartialView("_EditDetaileCredits2");

        }

        public async Task<IActionResult> DetaileCreditInEdit( int Id,decimal credit)
        {
            await GetDDl(localization.GetResource1("Choose"));
            try
            {
                if (Id != 0)
                {
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont);
                    if (Detailes != null)
                    {
                        var itemToRemove = Detailes.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            if (itemToRemove.IncreasId == 0)
                            {
                                Detailes.Remove(itemToRemove);
                                UpdateIncreasId(Detailes);
                            }
                            else
                            {
                                foreach (var item in Detailes)
                                {
                                    if (item.IncreasId == Id)
                                    {
                                        item.Value = credit;
                                     
                                    }
                                }
                            }

                            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.InitialCreditsRepetitiont, Detailes);

                        }
                    }
                }
                else
                {
                    TempData["testErrorEdit"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_EditDetaileCredits2");
            }
            catch (Exception ex)
            {
                TempData["testErrorEdit"] = $"Exp: {ex.Message}";
                return PartialView("_EditDetaileCredits2");
            }

        }

        #endregion "transactions_Detailes_Edit"

        //===========================================================

        #region "transactions_Excel"
        public async Task<IActionResult> PrintIndex(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1930, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));
            try
            {
                //get facility data
               
                    var res = await Filter(filter);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                    string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);

                    var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facility.Succeeded && facility.Data != null)
                    {

                        var facilityData = facility.Data;


                        model.FacilityName = facilityData.FacilityName ?? "";
                        model.FacilityName2 = facilityData.FacilityName2 ?? "";
                        string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
                        model.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
                        model.FacilityMobile = facilityData.FacilityMobile ?? "";
                        model.FacilityLogoPrint = Facilityurl + "/images/" + facilityData.LogoPrint;
                        model.FacilityFooterPrint = Facilityurl + "/images/" + facilityData.ImgFooter;

                        model.UserName = session.GetData<SysUser>("user").UserFullname ?? "";
                        return View("PrintIndex", model);
                    }
                }
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                }

                return View("PrintIndex", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }

        public async Task<IActionResult> ExportExcel(BudgTransactionDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
            try
            {
                int lang = session.Language;
                var res = await Filter(filter);
                if (res != null && res.Count() > 0)
                {
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            using (var package = new ExcelPackage())
                            {
                                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                                // Add title to the worksheet
                                worksheet.Cells["A1"].Value = localization.GetAccResource("InitialCredits");
                                worksheet.Cells["A1:I1"].Merge = true; // Merge cells for the title
                                worksheet.Cells["A1:I1"].Style.Font.Size = 16;
                                worksheet.Cells["A1:I1"].Style.Font.Bold = true;
                                worksheet.Cells["A1:I1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                int row = 2; // Starting row for data

                                // Insert table headers
                                var headers = new List<string>
                    {
                         
                         localization.GetSALResource("MovementNo"),
                        localization.GetAccResource("DocDate"),
                        localization.GetAccResource("TransactionType"),
                        localization.GetAccResource("Description"),

                    };

                                for (int i = 0; i < headers.Count; i++)
                                {
                                    worksheet.Cells[row, i + 1].Value = headers[i];
                                }

                                // Format table headers
                                var headerRange = worksheet.Cells[row, 1, row, headers.Count];
                                headerRange.Style.Font.Bold = true;
                                headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                headerRange.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);

                                row++;

                                // Insert data
                                foreach (var item in res)
                                {
                                    worksheet.Cells[row, 1].Value = item.Code;
                                    worksheet.Cells[row, 2].Value = item.DateGregorian;
                                    if (lang == 1)
                                    {
                                        worksheet.Cells[row, 3].Value = item.DocTypeName;
                                    }
                                    else
                                    {
                                        worksheet.Cells[row, 3].Value = item.DocTypeName2;
                                    }

                                    worksheet.Cells[row, 4].Value = item.Description;

                                    row++;
                                }

                                // Auto-fit column widths
                                worksheet.Cells.AutoFitColumns();

                                // Save the file
                                var stream = new MemoryStream(package.GetAsByteArray());
                                stream.Position = 0;
                                var fileName = $"InitialCredits-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                return File(stream, contentType, fileName);
                            }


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
            var chk = await permission.HasPermission(1930, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            //return view with dto to take the default value of DateGregorian->(dateTime.Now)

            return View("ImportExcel",new BudgTransactionDto());
        }

        


        [HttpPost]
        public async Task<IActionResult> ShowData(IFormFile ccFile)
        {
           
            string MsgErrorAccAccountID = null;
            string MsgErrorAccAccountFinYear = null;
            string MsgErrors = null;

            try
            {
                List<BudgTransactionDetaileDto> items = new List<BudgTransactionDetaileDto>();


                using (var stream = new MemoryStream())
                {
                    ccFile.CopyTo(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++) // Assuming the first row contains headers
                        {
                            bool AddCount = true;
                            var AccAccountCode = worksheet.Cells[row, 1].Value?.ToString();
                            var AccAccountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountCode == AccAccountCode && x.IsDeleted == false);
                            string AccAccountName = null;
                            long AccGroupId;
                            long? CCId=0;
                            if (session.Language == 1)
                            {
                                AccAccountName = AccAccountdata.Data.AccAccountName;
                            } else
                            {
                                AccAccountName = AccAccountdata.Data.AccAccountName2;
                            }
                            AccGroupId = AccAccountdata.Data.AccGroupId ?? 0;

                            var CostCenterCode = worksheet.Cells[row, 2].Value?.ToString();
                            var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CostCenterCode == CostCenterCode && x.IsDeleted == false);
                            if (CostCenterCode == null)
                            {
                                var CostCenterID = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == CostCenterCode && x.IsDeleted == false);
                                if(CostCenterID == null)
                                {
                                    CCId = 0;
                                }
                                else
                                {
                                    CCId = CostCenterID.Data;
                                }
                            }
                 

                            if (AccAccountdata.Data.AccAccountId == 0)
                            {
                                MsgErrorAccAccountID += AccAccountCode + ",";
                                AddCount = false;
                              
                            }
                            else
                            {
                                var AcountIdCount = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == AccAccountdata.Data.AccAccountId && x.Finyear == _session.FinYear && x.IsDeleted == false);
                                if (AcountIdCount.Data.Count() > 0)
                                {
                                    MsgErrorAccAccountFinYear += AccAccountCode + ",";
                                    AddCount = false;
                                }

                            }


                            BudgTransactionDetaileDto item = new BudgTransactionDetaileDto
                            {
                                AccAccountCode = worksheet.Cells[row, 1].Value?.ToString(),
                                CostCenterCode = worksheet.Cells[row, 2].Value?.ToString(),
                                AccAccountName = AccAccountName,
                                AccGroupId= AccGroupId,
                                TypeID = 0,
                                CcId = CCId ,
                                CostCenterName = CostCenterName.Data,
                                Value = int.Parse(worksheet.Cells[row, 3].Value?.ToString())

                            };
                            if(AddCount == true)
                            {
                                items.Add(item);

                            }

                        }

                        if (!string.IsNullOrEmpty(MsgErrorAccAccountID))
                        {
                            MsgErrorAccAccountID = MsgErrorAccAccountID.Substring(0, MsgErrorAccAccountID.Length - 1);
                            TempData["attention"] = localization.GetMessagesResource("AccAccountNotfind") + "(" + MsgErrorAccAccountID + ")";
                            return View("_ShowData1", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorAccAccountFinYear))
                        {
                            MsgErrorAccAccountFinYear = MsgErrorAccAccountFinYear.Substring(0, MsgErrorAccAccountFinYear.Length - 1);
                            TempData["attention"] = localization.GetMessagesResource("ItemscurrentlyExists") + "(" + MsgErrorAccAccountFinYear + ")";
                            return View("_ShowData", items);
                        }

                  

                    }
                }

                return PartialView("_ShowData", items);
            }
            catch (Exception ex)
            {
                return PartialView("_Error", model: $"EXP: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ImportExcel(BudgTransactionDto obj, IFormFile ccFile)
        {
            bool AddCount = true;
            bool  Saveitems = true;
            string MsgErrorAccAccountID = null;
            string MsgErrorAccAccountFinYear = null;
            string MsgErrors = null;

            try
            {
                List<BudgTransactionDetaileDto> items = new List<BudgTransactionDetaileDto>();

                using (var stream = new MemoryStream())
                {
                    ccFile.CopyTo(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++) // Assuming the first row contains headers
                        {
                            AddCount = true;
                            var AccAccountCode = worksheet.Cells[row, 1].Value?.ToString();
                            var AccAccountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountCode == AccAccountCode && x.IsDeleted == false);

                            var CostCenterCode = worksheet.Cells[row, 2].Value?.ToString();
                            var CostCenterName= await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CostCenterCode == CostCenterCode && x.IsDeleted == false);
                            string AccAccountName = null;
                            long AccGroupId;
                            long? CCId = 0;
                            if (session.Language == 1)
                            {
                                AccAccountName = AccAccountdata.Data.AccAccountName;
                            }
                            else
                            {
                                AccAccountName = AccAccountdata.Data.AccAccountName2;
                            }
                            AccGroupId = AccAccountdata.Data.AccGroupId ?? 0;
                             if (CostCenterCode == null)
                            {
                                var CostCenterID = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == CostCenterCode && x.IsDeleted == false);
                                if(CostCenterID == null)
                                {
                                    CCId = 0;
                                }
                                else
                                {
                                    CCId = CostCenterID.Data;
                                }
                            }
                            if (AccAccountdata.Data.AccAccountId == 0)
                            {
                                MsgErrorAccAccountID += AccAccountCode + ",";
                                AddCount = false;

                            }
                            else
                            {
                                var AcountIdCount = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == AccAccountdata.Data.AccAccountId && x.Finyear == _session.FinYear && x.IsDeleted == false);
                                if (AcountIdCount.Data.Count() > 0)
                                {
                                    MsgErrorAccAccountFinYear += AccAccountCode + ",";
                                    AddCount = false;
                                }

                            }


                            BudgTransactionDetaileDto item = new BudgTransactionDetaileDto
                            {
                                AccAccountId= AccAccountdata.Data.AccAccountId,
                                CcId = CCId,
                                AccAccountCode = worksheet.Cells[row, 1].Value?.ToString(),
                                CostCenterCode = worksheet.Cells[row, 2].Value?.ToString(),
                                AccAccountName = AccAccountName,
                                TypeID=1,
                                CostCenterName = CostCenterName.Data,
                                Value = int.Parse(worksheet.Cells[row, 3].Value?.ToString())

                            };
                            if (AddCount == true)
                            {
                                items.Add(item);
                                _session.AddData<List<BudgTransactionDetaileDto>>("DetailesImportExcel", items);

                            }
                            else
                            {
                                Saveitems = false;
                            }

                        }
                        if (Saveitems == true)
                        {
                            var Detailes2 = _session.GetData<List<BudgTransactionDetaileDto>>("DetailesImportExcel");
                            if (Detailes2.Count == 0)
                            {

                                TempData.AddWarningMessage("Addrecordsfirst");
                                return View(obj);
                            }
                            var vm = new BudgTransactionVM { BudgTransactionDto = obj };
                            var dateFormat = "yyyy/MM/dd";
                            var PeriodData = await accServiceManager.AccPeriodsService.GetAll();
                            var PeriodData2 = PeriodData.Data
                                .Where(p => p.FinYear == _session.FinYear &&
                                            DateTime.TryParseExact(obj.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                            parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                            parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                                .Count();
                            if (PeriodData2 == 0)
                            {
                                TempData.AddWarningMessage("DateOutOfPERIOD");
                                return RedirectToAction(nameof(Index));
                            }
                            var items2 = await gbServiceManager.BudgTransactionsService.GetAll();
                            long codeAut = 0;
                            if (items2.Succeeded)
                            {
                                var filteredItems = items2.Data.Where(x => x.FinYear == _session.FinYear && x.DocTypeId == 1 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionDto.DateGregorian.Substring(0, 4));
                                codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.Code) ? Convert.ToInt64(t.Code) : 0).DefaultIfEmpty().Max() + 1;
                            }
                            string code = codeAut.ToString().PadLeft(5, '0');
                            vm.Children.AddRange(_session.GetData<List<BudgTransactionDetaileDto>>("DetailesImportExcel"));
                            string CurrencyId;
                            CurrencyId = await configurationHelper.GetValue(277, _session.FacilityId);
                            if (string.IsNullOrEmpty(CurrencyId))
                            {
                                CurrencyId = "1";
                            }
                            var dataTemp = await mainServiceManager.SysExchangeRateService.GetAll(x => x.CurrencyFromID == int.Parse(CurrencyId));
                            var Exchange = dataTemp.Data.OrderBy(S => S.ExchangeDate).FirstOrDefault();
                            vm.BudgTransactionDto.PeriodId = _session.PeriodId;
                            vm.BudgTransactionDto.CurrencyId = int.Parse(CurrencyId);
                            vm.BudgTransactionDto.ExchangeRate = Exchange.ExchangeRate;
                            vm.BudgTransactionDto.FacilityId = _session.FacilityId;
                            vm.BudgTransactionDto.FinYear = _session.FinYear;
                            vm.BudgTransactionDto.DocTypeId = 1;
                            vm.BudgTransactionDto.StatusId = 2;
                            vm.BudgTransactionDto.IsDeleted = false;
                            vm.BudgTransactionDto.CreatedOn = DateTime.UtcNow;
                            vm.BudgTransactionDto.Code = code;
                            vm.BudgTransactionDto.CreatedBy = (int)_session.UserId;
                            var addRes = await gbServiceManager.BudgTransactionsService.AddDel(vm);
                            if (addRes.Succeeded)
                            {
                                ViewData["Code"] = addRes.Data.Code;
                                var detailes = new List<BudgTransactionDetaileDto>();
                                _session.AddData<List<BudgTransactionDetaileDto>>("DetailesImportExcel", detailes);

                                var addFile = await filesHelper.SaveFiles(addRes.Data.Id, 125);
                                if (addFile == true)
                                {
                                    TempData.AddSuccessMessage("success");
                                }

                                TempData.AddSuccessMessage("success");
                                return RedirectToAction(nameof(Index));
                            }

                            else
                            {
                                TempData.AddErrorMessage($"{addRes.Status.message}");


                                return View(obj);
                            }


                        }




                        if (!string.IsNullOrEmpty(MsgErrorAccAccountID))
                        {
                            MsgErrorAccAccountID = MsgErrorAccAccountID.Substring(0, MsgErrorAccAccountID.Length - 1);
                            TempData["attention"] = localization.GetMessagesResource("AccAccountNotfind") + "(" + MsgErrorAccAccountID + ")";
                            return PartialView("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorAccAccountFinYear))
                        {
                            MsgErrorAccAccountFinYear = MsgErrorAccAccountFinYear.Substring(0, MsgErrorAccAccountFinYear.Length - 1);
                            TempData["attention"] = localization.GetMessagesResource("ItemscurrentlyExists") + "(" + MsgErrorAccAccountFinYear + ")";
                            return PartialView("_ShowData", items);
                        }



                    }
                }

                return PartialView("_ShowData", items);
            }
            catch (Exception ex)
            {
                return PartialView("_Error", model: $"EXP: {ex.Message}");
            }
        }

        #endregion "transactions_Excel"
      

        #region==========Print==

        public async Task<ActionResult> PrintAdd(string encId)
        {
            try
            {
                var lang = session.Language;
                var chk = await permission.HasPermission(1930, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى الاعتمادات للبنود أولا";
                    return RedirectToAction("Add");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
                    return RedirectToAction("Add");
                }

                var Budg = await gbServiceManager.BudgTransactionsService.GetOneVW(i => i.Id == Id && i.FlagDelete == false);
                if (Budg.Succeeded && Budg.Data != null)
                {
                    var DeptName = await mainServiceManager.SysDepartmentService.GetOne(S => S.Name, x => x.Id == Budg.Data.DeptID);
                    var AccAccountName = await mainServiceManager.SysCustomerService.GetOne(S => S.Name, x => x.Id == Budg.Data.CustomerId);
                    string EmpCode = "";
                    var Detailsdata = await gbServiceManager.BudgTransactionDetaileService.GetAll(c => c.TId == Budg.Data.Id);
                    string ItemsName = "";
                    string ItemsNo = "";
                    decimal Amount = 0;
                    var Detailes = new List<BudgTransactionDetaileDto>();

                    if (Detailsdata.Succeeded)
                    {
                        foreach (var item in Detailsdata.Data)
                        {
                            item.IncreasId++;
                            if (lang == 1)
                            {
                                var Acountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                                var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);
                                item.AccAccountName = Acountdata.Data.AccAccountName;
                                item.AccGroupId = Acountdata.Data.AccGroupId;
                                item.CostCenterName = CostCenterName.Data;
                            }
                            else if (lang == 2)
                            {
                                var Acountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                                var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName2, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);
                                item.AccAccountName = Acountdata.Data.AccAccountName2;
                                item.CostCenterName = CostCenterName.Data;
                                item.AccGroupId = Acountdata.Data.AccGroupId;
                            }

                            var NatureAccount = await accServiceManager.AccGroupService.GetOne(x => x.NatureAccount, s => s.AccGroupId == item.AccGroupId);
                            if (NatureAccount != null)
                            {
                                if (NatureAccount.Data == 1)
                                {
                                    item.Value = item.Credit;


                                }
                                else if (NatureAccount.Data == -1)

                                {
                                    item.Value = item.Debit;

                                }
                            }

                            var AcountCode = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountCode, x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterCode = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterCode, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);

                            item.IncreasId = Detailes.Count + 1;
                            item.AccAccountCode = AcountCode.Data;

                            item.CostCenterCode = CostCenterCode.Data;
                            Detailes.Add(item);

                        }

                        var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                        if (facilityt.Succeeded && facilityt.Data != null)
                        {
                            string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);
                            string secondAddress = facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName;

                            PrintBudgTransactionVM obj = new PrintBudgTransactionVM
                            {
                                FacilityName = facilityt.Data.FacilityName ?? "",
                                FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                                FacilityAddress = facilityt.Data.FacilityAddress ?? secondAddress,
                                FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                                FacilityLogoPrint = Facilityurl + "/images/" + facilityt.Data.LogoPrint,
                                FacilityLogoFooter = Facilityurl + "/images/" + facilityt.Data.ImgFooter,
                                UserName = session.GetData<SysUser>("user").UserFullname ?? "",
                                ProjectName = Budg.Data.ProjectNameLink,
                                DateGregorian = Budg.Data.DateGregorian,
                                DeptName = DeptName.Data,
                                AccAccountName = AccAccountName.Data,
                                ItemsName = ItemsName,
                                ItemsNo = ItemsNo,
                                Amount = Amount,
                                Code = Budg.Data.Code,
                                BudgeDetails = Detailes.ToList(),
                            };

                            return View(obj);
                        }
                    }
                }

                TempData["ErrorMessage"] = $"{Budg.Status.message}";
                return RedirectToAction("Add");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
                return RedirectToAction("Add");
            }

            TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
            return RedirectToAction("Add");
        }


        public async Task<ActionResult> PrintEdit(string encId)
        {
            try
            {
                var lang = session.Language;
                var chk = await permission.HasPermission(1930, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
                    return RedirectToAction("Index");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
                    return RedirectToAction("Index");
                }

                var Budg = await gbServiceManager.BudgTransactionsService.GetOneVW(i => i.Id == Id && i.FlagDelete == false);
                if (Budg.Succeeded && Budg.Data != null)
                {
                    var DeptName = await mainServiceManager.SysDepartmentService.GetOne(S => S.Name, x => x.Id == Budg.Data.DeptID);
                    var AccAccountName = await mainServiceManager.SysCustomerService.GetOne(S => S.Name, x => x.Id == Budg.Data.CustomerId);
                    string EmpCode = "";
                    var Detailsdata = await gbServiceManager.BudgTransactionDetaileService.GetAll(c => c.TId == Budg.Data.Id);
                    string ItemsName = "";
                    string ItemsNo = "";
                    decimal Amount = 0;
                    var Detailes = new List<BudgTransactionDetaileDto>();

                    if (Detailsdata.Succeeded)
                    {
                        foreach (var item in Detailsdata.Data)
                        {
                            item.IncreasId++;
                            if (lang == 1)
                            {
                                var Acountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                                var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);
                                item.AccAccountName = Acountdata.Data.AccAccountName;
                                item.AccGroupId = Acountdata.Data.AccGroupId;
                                item.CostCenterName = CostCenterName.Data;
                            }
                            else if (lang == 2)
                            {
                                var Acountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                                var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName2, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);
                                item.AccAccountName = Acountdata.Data.AccAccountName2;
                                item.CostCenterName = CostCenterName.Data;
                                item.AccGroupId = Acountdata.Data.AccGroupId;
                            }

                            var NatureAccount = await accServiceManager.AccGroupService.GetOne(x => x.NatureAccount, s => s.AccGroupId == item.AccGroupId);
                            if (NatureAccount != null)
                            {
                                if (NatureAccount.Data == 1)
                                {
                                    item.Value = item.Credit;


                                }
                                else if (NatureAccount.Data == -1)

                                {
                                    item.Value = item.Debit;

                                }
                            }

                            var AcountCode = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountCode, x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterCode = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterCode, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);

                            item.IncreasId = Detailes.Count + 1;
                            item.AccAccountCode = AcountCode.Data;

                            item.CostCenterCode = CostCenterCode.Data;
                            Detailes.Add(item);

                        }

                        var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                        if (facilityt.Succeeded && facilityt.Data != null)
                        {
                            string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);
                            string secondAddress = facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName;

                            PrintBudgTransactionVM obj = new PrintBudgTransactionVM
                            {
                                FacilityName = facilityt.Data.FacilityName ?? "",
                                FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                                FacilityAddress = facilityt.Data.FacilityAddress ?? secondAddress,
                                FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                                FacilityLogoPrint = Facilityurl + "/images/" + facilityt.Data.LogoPrint,
                                FacilityLogoFooter = Facilityurl + "/images/" + facilityt.Data.ImgFooter,
                                UserName = session.GetData<SysUser>("user").UserFullname ?? "",
                                ProjectName = Budg.Data.ProjectNameLink,
                                DateGregorian = Budg.Data.DateGregorian,
                                DeptName = DeptName.Data,
                                AccAccountName = AccAccountName.Data,
                                ItemsName = ItemsName,
                                ItemsNo = ItemsNo,
                                Amount = Amount,
                                Code = Budg.Data.Code,
                                BudgeDetails = Detailes.ToList(),
                            };

                            return View(obj);
                        }
                    }
                }

                TempData["ErrorMessage"] = $"{Budg.Status.message}";
                return RedirectToAction("Edit", new { encId = encId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
                return RedirectToAction("Edit", new { encId = encId });
            }

            TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
            return RedirectToAction("Edit", new { encId = encId });
        }
        public async Task<ActionResult> PrintEdit2(string encId)
        {
            try
            {
                var lang = session.Language;
                var chk = await permission.HasPermission(1930, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
                    return RedirectToAction("Index");

                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
                    return RedirectToAction("Index");

                }

                var Budg = await gbServiceManager.BudgTransactionsService.GetOneVW(i => i.Id == Id && i.FlagDelete == false);
                if (Budg.Succeeded && Budg.Data != null)
                {
                    var DeptName = await mainServiceManager.SysDepartmentService.GetOne(S => S.Name, x => x.Id == Budg.Data.DeptID);
                    var AccAccountName = await mainServiceManager.SysCustomerService.GetOne(S => S.Name, x => x.Id == Budg.Data.CustomerId);
                    string EmpCode = "";
                    var Detailsdata = await gbServiceManager.BudgTransactionDetaileService.GetAll(c => c.TId == Budg.Data.Id);
                    string ItemsName = "";
                    string ItemsNo = "";
                    decimal Amount = 0;
                    var Detailes = new List<BudgTransactionDetaileDto>();

                    if (Detailsdata.Succeeded)
                    {
                        foreach (var item in Detailsdata.Data)
                        {
                            item.IncreasId++;
                            if (lang == 1)
                            {
                                var Acountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                                var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);
                                item.AccAccountName = Acountdata.Data.AccAccountName;
                                item.AccGroupId = Acountdata.Data.AccGroupId;
                                item.CostCenterName = CostCenterName.Data;
                            }
                            else if (lang == 2)
                            {
                                var Acountdata = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                                var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName2, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);
                                item.AccAccountName = Acountdata.Data.AccAccountName2;
                                item.CostCenterName = CostCenterName.Data;
                                item.AccGroupId = Acountdata.Data.AccGroupId;
                            }

                            var NatureAccount = await accServiceManager.AccGroupService.GetOne(x => x.NatureAccount, s => s.AccGroupId == item.AccGroupId);
                            if (NatureAccount != null)
                            {
                                if (NatureAccount.Data == 1)
                                {
                                    item.Value = item.Credit;


                                }
                                else if (NatureAccount.Data == -1)

                                {
                                    item.Value = item.Debit;

                                }
                            }

                            var AcountCode = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountCode, x => x.AccAccountId == item.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterCode = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterCode, x => x.CcId == item.CcId && x.FacilityId == _session.FacilityId);

                            item.IncreasId = Detailes.Count + 1;
                            item.AccAccountCode = AcountCode.Data;

                            item.CostCenterCode = CostCenterCode.Data;
                            Detailes.Add(item);

                        }

                        var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                        if (facilityt.Succeeded && facilityt.Data != null)
                        {
                            string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);
                            string secondAddress = facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName;

                            PrintBudgTransactionVM obj = new PrintBudgTransactionVM
                            {
                                FacilityName = facilityt.Data.FacilityName ?? "",
                                FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                                FacilityAddress = facilityt.Data.FacilityAddress ?? secondAddress,
                                FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                                FacilityLogoPrint = Facilityurl + "/images/" + facilityt.Data.LogoPrint,
                                FacilityLogoFooter = Facilityurl + "/images/" + facilityt.Data.ImgFooter,
                                UserName = session.GetData<SysUser>("user").UserFullname ?? "",
                                ProjectName = Budg.Data.ProjectNameLink,
                                DateGregorian = Budg.Data.DateGregorian,
                                DeptName = DeptName.Data,
                                AccAccountName = AccAccountName.Data,
                                ItemsName = ItemsName,
                                ItemsNo = ItemsNo,
                                Amount = Amount,
                                Code = Budg.Data.Code,
                                BudgeDetails = Detailes.ToList(),
                            };

                            return View(obj);
                        }
                    }
                }

                TempData["ErrorMessage"] = $"{Budg.Status.message}";
                return RedirectToAction("Edit2", new { encId = encId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
                return RedirectToAction("Edit2", new { encId = encId });
            }

            TempData["ErrorMessage"] = "يرجى اضافة الاعتمادات للبنود أولا";
            return RedirectToAction("Edit2", new { encId = encId });
        }
        #endregion

        //=======================
        #region "transactions_AddYear"
        public async Task<DDLViewModel> GetDDlYear(String defaultText)
        {
            var ddlvm = new DDLViewModel();

            int lang = session.Language;

            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = null;
            if (itemsExpenses.Succeeded)
            {
                GetGroupId += itemsExpenses.Data + ",";

            }
            if (itemsIncome.Succeeded)
            {
                GetGroupId += itemsIncome.Data + ",";
            }
            var AccGroupId = GetGroupId.Split(',');
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), hasDefault: true, defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
            var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deParent = allParent.Data;
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [HttpGet]
        public async Task<IActionResult> GetGroupParentDdl(long AccGroupId)
        {
            int lang = _session.Language;
            if (AccGroupId == 0)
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
                    GetGroupId += itemsIncome.Data + ",";
                }
                var AccGroupId2 = GetGroupId.Split(',');


                var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && AccGroupId2 != null && AccGroupId2.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);

                var Parents = listHelper.GetFromList<long>(allParent.Data.OrderBy(d => d.AccAccountName).Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), hasDefault: true, defaultText: localization.GetResource1("All"));

                return Json(new { Parents });
            }
            else
            {

                var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && d.AccGroupId == AccGroupId && d.FacilityId == _session.FacilityId);

                var Parents = listHelper.GetFromList<long>(allParent.Data.OrderBy(d => d.AccAccountName).Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), hasDefault: true, defaultText: localization.GetResource1("All"));

                return Json(new { Parents });
            }
        }
        public async Task<ActionResult> AddYear()
        {

            await GetDDlYear(localization.GetResource1("All"));
            var chk = await permission.HasPermission(2084, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
            var detailes = new List<BudgTransactionDetaileYearDto>();
            
            _session.AddData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto, detailes);
            //return view with dto to take the default value of DateGregorian->(dateTime.Now)

            return View(new BudgTransactionDto());
        }
      

        [HttpPost]
        public async Task<IActionResult> AddYear(BudgTransactionDto obj, IFormFile? file)
        {

            await GetDDlYear(localization.GetResource1("All"));

            if (!ModelState.IsValid)
            {
                return View(obj);

            }
            try
            {
                var Detailes2 = session.GetData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto);
                if (Detailes2.Count == 0)
                {

                    TempData.AddWarningMessage("Addrecordsfirst");
                    return View(obj);
                }

               
                if (file != null && file.Length > 0)
                {
                    var addFile = await filesHelper.SaveFile(file, "AllFiles");
                    if (!string.IsNullOrEmpty(addFile))
                    {
                        obj.AttachFile = addFile;
                    }
                }
                var vm = new BudgTransactionVM { BudgTransactionDto = obj };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                var items = await gbServiceManager.BudgTransactionsService.GetAll(x=> x.FacilityId == _session.FacilityId);
                long codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data.Where(x => x.FinYear == _session.FinYear && x.DocTypeId == 1 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionDto.DateGregorian.Substring(0, 4));
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.Code) ? Convert.ToInt64(t.Code) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
               
                 vm.Childrenyear.AddRange(session.GetData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto));

                string CurrencyId;
                CurrencyId = await configurationHelper.GetValue(277, _session.FacilityId);
                if (string.IsNullOrEmpty(CurrencyId))
                {
                    CurrencyId = "1";
                }
                var dataTemp = await mainServiceManager.SysExchangeRateService.GetAll(x => x.CurrencyFromID == int.Parse(CurrencyId));
                var Exchange = dataTemp.Data.OrderBy(S => S.ExchangeDate).FirstOrDefault();
                vm.BudgTransactionDto.PeriodId = _session.PeriodId;
                vm.BudgTransactionDto.CurrencyId = int.Parse(CurrencyId);
                vm.BudgTransactionDto.ExchangeRate = Exchange.ExchangeRate;
                vm.BudgTransactionDto.FacilityId = _session.FacilityId;
                vm.BudgTransactionDto.FinYear = _session.FinYear;
                vm.BudgTransactionDto.DocTypeId = 1;
                vm.BudgTransactionDto.StatusId = 2;
                vm.BudgTransactionDto.IsDeleted = false;
                vm.BudgTransactionDto.CreatedOn = DateTime.UtcNow;
                vm.BudgTransactionDto.Code = code;
                vm.BudgTransactionDto.CreatedBy = (int)_session.UserId;
                var addRes = await gbServiceManager.BudgTransactionsService.AddDetaileYear(vm);
                if ( addRes.Succeeded)
                {
                    ViewData["Code"] = addRes.Data.Code;
                    var detailes = new List<BudgTransactionDetaileYearDto>();
               
                    _session.AddData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto, detailes);
                    var addFile = await filesHelper.SaveFiles(addRes.Data.Id, 125);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }

                    TempData.AddSuccessMessage("success");
                    return View(obj);
                }


                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");


                    return View(obj);
                }
                TempData.AddSuccessMessage("success");
                return View(obj);
                //return RedirectToAction(nameof(Index));
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                return View(obj);
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetSubitem(BudgTransactionDto filter)
        {
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));

            if (!ModelState.IsValid)
            {
              
                
                return PartialView("_AddYearDetails", filter);

            }

            var Subitems = new List<BudgTransactionDetaileYearDto>();
            session.AddData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto, Subitems);
         
              var  results = new List<BudgTransactionDetaileYearDto>();
            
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
                    GetGroupId += itemsIncome.Data + ",";
                }
                var AccGroupId = GetGroupId.Split(',');

                var items = await accServiceManager.AccAccountsSubHelpeVwService.GetAllVW(s =>
                    s.FlagDelete == false &&
                    (filter.AccAccountParentId > 0 ? s.AccAccountParentID == filter.AccAccountParentId : true)

                    &&

                    (filter.AccGroupId > 0 ? s.AccGroupId == filter.AccGroupId : AccGroupId.Contains(s.AccGroupId.ToString())) 
                    
                    &&
                    s.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return PartialView("_AddYearDetails", filter);
                    }
                    int IncreasId = 1;
                    //if(filter.AccAccountParentId != null && filter.AccAccountParentId != 0)
                    //{
                    //    res= res.Where(x=>x.AccAccountParentID == filter.AccAccountParentId);   
                    //}
                    if(res!=null && res.Count()>0)
                    {
                        foreach (var item in res)
                        {
                            decimal CostsValue = 0;
                            decimal MoneyValue = 0;
                            var NatureAccount = await accServiceManager.AccGroupService.GetOne(s => s.AccGroupId == item.AccGroupId);
                            var AccAccountParent = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId == item.AccAccountParentID);
                            var BudgDetaile = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.IsDeleted == false && x.AccAccountId == item.AccAccountId && x.Finyear == session.FinYear);
                            if (BudgDetaile.Succeeded)
                            {
                                if (NatureAccount.Data != null)
                                {
                                    if (NatureAccount.Data.NatureAccount == 1)
                                    {
                                        CostsValue = BudgDetaile.Data.Where(x => x.IsDeleted == false && x.TypeID == 2).Sum(s => s.Credit);
                                        MoneyValue = BudgDetaile.Data.Where(x => x.IsDeleted == false && x.TypeID == 1).Sum(s => s.Credit);
                                    }
                                    else if (NatureAccount.Data.NatureAccount == -1)
                                    {
                                        CostsValue = BudgDetaile.Data.Where(x => x.IsDeleted == false && x.TypeID == 2).Sum(s => s.Debit);
                                        MoneyValue = BudgDetaile.Data.Where(x => x.IsDeleted == false && x.TypeID == 1).Sum(s => s.Debit);
                                    }
                                }

                            }
                            var BudgTransactionDetaileYearDto = new BudgTransactionDetaileYearDto
                            {
                                IncreasId = IncreasId,
                                AccAccountId = item.AccAccountId,
                                AccAccountCode = item.AccAccountCode,
                                AccAccountName = item.AccAccountName,
                                AccAccountName2 = item.AccAccountName2,
                                FinYearCu = _session.FinYear,
                                FinYear = item.FinYear,
                                AccAccountParentId = item.AccAccountParentID,
                                AccAccountParentCode = AccAccountParent.Data.AccAccountCode,
                                AccAccountnameParent = AccAccountParent.Data.AccAccountName,
                                AccAccountnameParent2 = AccAccountParent.Data.AccAccountName2,
                                AccGroupId = item.AccGroupId,
                                AccGroupName = NatureAccount.Data.AccGroupName,
                                AccGroupName2 = NatureAccount.Data.AccGroupName2,
                                MoneyValue = MoneyValue,
                                CostsValue = CostsValue,


                            };
                            results.Add(BudgTransactionDetaileYearDto);
                            IncreasId += 1;
                        }
                    }
                    else
                    {
                        TempData["yearMs"] =localization.GetResource1("NosearchResult");

                        return PartialView("_AddYearDetails", filter);
                    }
                  
                  

                    session.AddData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto, results);
                    return PartialView("_AddYearDetails", filter);
                }


                TempData.AddErrorMessage($"{items.Status.message}");
                return PartialView("_AddYearDetails", filter);
            }
            catch (Exception exp)
            {
                await GetDDlWithDefaultAdd(filter, localization.GetResource1("Choose"));
                TempData.AddErrorMessage($"{exp.Message}");
                return PartialView("_AddYearDetails", filter);
            }
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(BudgTransactionDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("All"));
            }

            var ddlvm = new DDLViewModel();


            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = null;
            if (itemsExpenses.Succeeded)
            {
                GetGroupId += itemsExpenses.Data + ",";

            }
            if (itemsIncome.Succeeded)
            {
                GetGroupId += itemsIncome.Data + ",";
            }
            var AccGroupId = GetGroupId.Split(',');
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }),selectedValue:model.AccGroupId ?? 0 , defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
            var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deParent = allParent.Data;
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }



        public IActionResult DetaileCostsValue(int Id, decimal costsValue)
        {
          
            try
            {
                if (Id != 0)
                {
                 
                    var Detailes = _session.GetData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto);
                    if (Detailes != null)
                    {
                        var itemTo = Detailes.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemTo != null)
                        {
                            foreach (var item in Detailes)
                            {
                                if (item.IncreasId == Id)
                                {
                                    item.CostsValue = costsValue;

                                }
                            }

                            _session.AddData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto, Detailes);
                            return PartialView("_AddYearDetails");
                        }
                    }
                }
                else
                {
                    TempData.AddErrorMessage("NoItemFoundToDelete}");
                    return PartialView("_AddYearDetails");
                }

                return PartialView("_AddYearDetails");
            }
            catch (Exception ex)
            {
              
                TempData.AddErrorMessage($"Exp: {ex.Message}"); 
                return PartialView("_AddYearDetails");
            }

        }
        public IActionResult DetaileMoneyValue(int Id, decimal MoneyValue)
        {
            
            try
            {
                if (Id != 0)
                {

                    var Detailes = _session.GetData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto);
                    if (Detailes != null)
                    {
                        var itemTo = Detailes.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemTo != null)
                        {
                            foreach (var item in Detailes)
                            {
                                if (item.IncreasId == Id)
                                {
                                    item.MoneyValue = MoneyValue;

                                }
                            }

                            _session.AddData<List<BudgTransactionDetaileYearDto>>(SessionKeys.SubitemsDto, Detailes);
                            return PartialView("_AddYearDetails");
                        }
                    }
                }
                else
                {
                    TempData.AddErrorMessage("NoItemFoundToDelete}");
                    return PartialView("_AddYearDetails");
                }

                return PartialView("_AddYearDetails");
            }
            catch (Exception ex)
            {

                TempData.AddErrorMessage($"Exp: {ex.Message}");
                return PartialView("_AddYearDetails");
            }

        }

        #endregion "transactions_Add"
    }
}
