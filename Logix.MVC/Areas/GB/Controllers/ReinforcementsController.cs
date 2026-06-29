using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.GB;
using Logix.Domain.Main;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Globalization;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class ReinforcementsController : Controller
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


        public ReinforcementsController(IMainServiceManager mainServiceManager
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
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(BudgTransactionDto model, string defaultText)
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
            var chk = await permission.HasPermission(1933, PermissionType.Show);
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


        [HttpPost]
        public async Task<IActionResult> IndexFilter(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1933, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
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
                TempData.AddErrorMessage($"EXP: {exp.Message}");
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
                                   a.DocTypeId == 3 &&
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
        #endregion "transactions_Search"

        //=================transactions_ADD================================
        #region "transactions_ADD"
        public async Task<ActionResult> Add()
        {
           
            var chk = await permission.HasPermission(1933, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(localization.GetResource1("Choose"));
            session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
            var detailes = new List<BudgTransactionDetaileDto>();
            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd, detailes);

            return View(new BudgTransactionDto());
        }

        [HttpPost]
        public async Task<IActionResult> Add(BudgTransactionDto obj, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);

            }
            await GetDDl(localization.GetResource1("Choose"));
            try
            {
                var Detailes2 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd);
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
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x=>x.IsDeleted==false&&x.FacilityId==_session.FacilityId);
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
                var items = await gbServiceManager.BudgTransactionsService.GetAll(x=>x.IsDeleted==false &&x.FacilityId==_session.FacilityId);
                long codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data.Where(x => x.FinYear == _session.FinYear && x.DocTypeId == 3 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionDto.DateGregorian.Substring(0, 4));
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.Code) ? Convert.ToInt64(t.Code) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                vm.Children.AddRange(_session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd));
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
                vm.BudgTransactionDto.DocTypeId = 3;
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
                    _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd, detailes);

                    var addFile = await filesHelper.SaveFiles(addRes.Data.Id, 125);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }

                    TempData.AddSuccessMessage("success");
                    //return RedirectToAction(nameof(Index));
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
            await GetDDl(localization.GetResource1("Choose"));
            var chk = await permission.HasPermission(1933, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");
            }
            session.AddData<List<SysFileDto>>(SessionKeys.EditTempFiles, new List<SysFileDto>());
            if (string.IsNullOrEmpty(encId))
            {
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var detailes = new List<BudgTransactionDetaileDto>();
                _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit, detailes);

                long mainId = EncryptionHelper.Decrypt<long>(encId);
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
        public async Task<IActionResult> Edit(BudgTransactionEditDto obj)
        {

            if (!ModelState.IsValid)
            {

                return View(obj);
            }
            await GetDDl(localization.GetResource1("Choose"));
            try
            {


                var Detailes2 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit);


                if (Detailes2.Count == 0)
                {

                    TempData.AddWarningMessage("Addrecordsfirst");
                    return View(obj);
                }

                var vm = new BudgTransactionEditVM { BudgTransactionEditDto = obj };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x=>x.IsDeleted==false&&x.FacilityId==_session.FacilityId);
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
                vm.Children.AddRange(_session.GetData<List<BudgTransactionDetaileEditDto>>(SessionKeys.ReinforcementsEdit));
                vm.BudgTransactionEditDto.DocTypeId = 3;
                vm.BudgTransactionEditDto.StatusId = 2;
                vm.BudgTransactionEditDto.IsDeleted = false;
                vm.BudgTransactionEditDto.FinYear = _session.FinYear;
                var addRes = await gbServiceManager.BudgTransactionsService.UpdateDel(vm);
                if (addRes.Succeeded)
                {
                    await filesHelper.UpdateFiles(addRes.Data.Id, 125);
                    TempData.AddSuccessMessage("success");
                    //return RedirectToAction(nameof(Index));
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

        #endregion "transactions_Update"
        //=================transactions_Delete================================

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            await GetDDl(localization.GetResource1("Choose"));
            var chk = await permission.HasPermission(1933, PermissionType.Delete);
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
             var ddl= await GetDDl(localization.GetResource1("Choose"));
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

                        return PartialView("_AddDetaileReinforcements", obj);
                    }
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd);
                    if (Detailes == null)
                    {
                        Detailes = new List<BudgTransactionDetaileDto>();
                    }

                    var AcountData= await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountCode == obj.AccAccountCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                    if (obj.CostCenterCode != null)
                    {
                        var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == obj.CostCenterCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                        if (CostCenterId.Data == 0)
                        {

                            obj.CcId = 0;
                        }

                        else
                        {
                            obj.CcId = CostCenterId.Data;
                        }


                      
                    }
                    if (AcountData.Data != null)
                    {
                        if (AcountData.Data.AccAccountId == 0)
                        {
                            TempData["testError"] = localization.GetMessagesResource("AccAccountNotfind");
                            return PartialView("_AddDetaileReinforcements", obj);
                        }
                        else
                        {
                            var AcountIdCount = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == AcountData.Data.AccAccountId && x.Finyear == _session.FinYear && x.IsDeleted == false && x.DocTypeId == 3 && x.FacilityId == _session.FacilityId);
                            if (AcountIdCount.Data.Count() > 0)
                            {

                                TempData["testError"] = localization.GetMessagesResource("ItemscurrentlyExists");
                                return PartialView("_AddDetaileReinforcements", obj);
                            }

                        }
                    }
                       

                    obj.ReferenceTypeId = 1;
                    obj.IncreasId = Detailes.Count + 1;
                    obj.AccAccountId = AcountData.Data.AccAccountId;
                    obj.IsDeleted = false;
                    obj.AccGroupId= AcountData.Data.AccGroupId;
                    obj.TypeID = 1;
                    var temp = Detailes.Where(x => x.AccAccountId == obj.AccAccountId).ToList();
                    if (temp.Count == 0 || temp == null)
                    {
                        Detailes.Add(obj);
                        _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd, Detailes);
                        var Detailes4 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd);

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
                return PartialView("_AddDetaileReinforcements", obj);
            }

            return PartialView("_AddDetaileReinforcements");
        }


        public async Task<IActionResult> DetaileDelete(int Id)
        {
          var ddl=  await GetDDl(localization.GetResource1("Choose"));
            try
            {
                if (Id != 0)
                {
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd);
                    if (Detailes != null)
                    {
                        var itemToRemove = Detailes.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            Detailes.Remove(itemToRemove);
                            UpdateIncreasId(Detailes);
                            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsAdd, Detailes);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return PartialView($"<div class='text-danger'>Error: {ex.Message} </div>");
            }
            return PartialView("_AddDetaileReinforcements");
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
                var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit);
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
                            var Acountdata = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);
                            obj.AccAccountName = Acountdata.Data.AccAccountName;
                            obj.AccGroupId = Acountdata.Data.AccGroupId;
                            obj.CostCenterName = CostCenterName.Data;
                        }
                        else if (lang == 2)
                        {
                            var Acountdata = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                            var CostCenterName = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterName2, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);
                            obj.AccAccountName = Acountdata.Data.AccAccountName2;
                            obj.CostCenterName = CostCenterName.Data;
                            obj.AccGroupId = Acountdata.Data.AccGroupId;
                        }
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

                        var AcountCode = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountCode, x => x.AccAccountId == obj.AccAccountId && x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                        var CostCenterCode = await accServiceManager.AccCostCenterService.GetOne(s => s.CostCenterCode, x => x.CcId == obj.CcId && x.FacilityId == _session.FacilityId);

                        obj.IncreasId = Detailes.Count + 1;
                        obj.AccAccountCode = AcountCode.Data;

                        obj.CostCenterCode = CostCenterCode.Data;

                        var temp = Detailes.ToList();
                        if (temp != null)
                        {
                            Detailes.Add(obj);
                            No += No;
                        }
                    }
                    _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit, Detailes);

                }
                else
                {
                }



            }
        }
        public async Task<IActionResult> DetaileDeleteInEdit(int Id)
        {
            await GetDDl(localization.GetResource1("Choose"));
            try
            {
                if (Id != 0)
                {
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit);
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

                            _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit, Detailes);

                        }
                    }
                }
                else
                {
                    TempData["testErrorEdit"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_EditDetaileReinforcements");
            }
            catch (Exception ex)
            {
                TempData["testErrorEdit"] = $"Exp: {ex.Message}";
                return PartialView("_EditDetaileReinforcements");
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


                        return PartialView("_EditDetaileReinforcements", obj);
                    }
                    var Detailes = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit);
                    if (Detailes == null)
                    {
                        Detailes = new List<BudgTransactionDetaileDto>();
                    }

                    var Acountdata = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountCode == obj.AccAccountCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                    if (obj.CostCenterCode != null)
                    {
                        var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == obj.CostCenterCode && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                        if (CostCenterId.Data == 0)
                        {
                            obj.CcId = 0;
                        }
                        else
                        {
                            obj.CcId = CostCenterId.Data;
                        }
                    }
                    if (Acountdata.Data != null)
                    {
                        if (Acountdata.Data.AccAccountId == 0)
                        {
                            TempData["testErrorEdit"] = localization.GetMessagesResource("AccAccountNotfind");
                            return PartialView("_EditDetaileReinforcements", obj);
                        }
                        else
                        {
                            var AcountIdCount = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == Acountdata.Data.AccAccountId && x.Finyear == _session.FinYear && x.IsDeleted == false && x.DocTypeId == 3 && x.FacilityId == _session.FacilityId);
                            if (AcountIdCount.Data.Count() > 0)
                            {

                                TempData["testErrorEdit"] = localization.GetMessagesResource("ItemscurrentlyExists");
                                return PartialView("_EditDetaileReinforcements", obj);
                            }

                        }
                    }
                       


                   
                    obj.ReferenceTypeId = 1;
                    obj.IncreasId = Detailes.Count + 1;
                    obj.AccAccountId = Acountdata.Data.AccAccountId;
                    obj.AccGroupId = Acountdata.Data.AccGroupId;
                    obj.IsDeleted = false;
                    obj.TypeID = 1;
                    var temp = Detailes.Where(x => x.AccAccountId == obj.AccAccountId).ToList();
                    if (temp.Count == 0 || temp == null)
                    {
                        Detailes.Add(obj);
                        _session.AddData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit, Detailes);
                        var Detailes4 = _session.GetData<List<BudgTransactionDetaileDto>>(SessionKeys.ReinforcementsEdit);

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
                return PartialView("_EditDetaileReinforcements", obj);
            }

            return PartialView("_EditDetaileReinforcements");

        }


        #endregion "transactions_Detailes_Edit"

        //=================transactions_Excel================================



        #region "transactions_Excel"
        public async Task<IActionResult> PrintIndex(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1933, PermissionType.Print);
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
                    await GetDDl(localization.GetResource1("All"));

                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Index", model);

                }

                return View("PrintIndex", model);
            }
            catch (Exception exp)
            {
                await GetDDl(localization.GetResource1("All"));

                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }


        [HttpPost]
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

                                int row = 1; // الصف الأول للبيانات

                                // إضافة العنوان إلى الملف
                                string title = localization.GetAccResource("Reinforcements");
                                worksheet.Cells[row, 1].Value = title;
                                worksheet.Cells[row, 1, row, 4].Merge = true; // نفترض أن هناك 3 أعمدة في المجموع
                                worksheet.Cells[row, 1].Style.Font.Bold = true;
                                worksheet.Cells[row, 1].Style.Font.Size = 14;
                                worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                // إضافة إطار ملون للخلية
                                var cell = worksheet.Cells[row, 1, row, 4];
                                cell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                                cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                                cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                cell.Style.Border.Top.Color.SetColor(System.Drawing.Color.Blue);
                                cell.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Blue);
                                cell.Style.Border.Left.Color.SetColor(System.Drawing.Color.Blue);
                                cell.Style.Border.Right.Color.SetColor(System.Drawing.Color.Blue);
                                cell.Style.Font.Bold = true;
                                cell.Style.Font.Size = 14;
                                row++;
                                var headers = new List<string>
                    {
                         localization.GetCoreResource("ReinforcementNO"),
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
                                var fileName = $"Reinforcements-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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




        #endregion "transactions_Excel"
        #region==========Print==

        public async Task<ActionResult> PrintAdd(string encId)
        {
            try
            {
                var lang = session.Language;
                var chk = await permission.HasPermission(1933, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة التعزيز أولا";
                    return RedirectToAction("Add");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة التعزيز للبنود أولا";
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

            TempData["ErrorMessage"] = "يرجى اضافة التعزيز أولا";
            return RedirectToAction("Add");
        }


        public async Task<ActionResult> PrintEdit(string encId)
        {
            try
            {
                var lang = session.Language;
                var chk = await permission.HasPermission(1933, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة التعزيز أولا";
                    return RedirectToAction("Index");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة التعزيز للبنود أولا";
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
                        foreach(var item in Detailsdata.Data)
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

            TempData["ErrorMessage"] = "يرجى اضافة التعزيز أولا";
            return RedirectToAction("Edit", new { encId = encId });
        }

        #endregion
        //=================transactions_Report================================
        #region "transactions_ Screen_Report"
        #region "transactions_Search"
        //[HttpGet]
        public async Task<IActionResult> Reportitems(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1950, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetaileDto>(filter, new List<BudgTransactionDetaileDto>());
            await GetDDlWithDefaultAddR(filter, localization.GetResource1("All"));

            try
            {
                var res = await ReportFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("Reportitems", model);
                }
                TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                return View("Reportitems", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Reportitems", model);
            }
        }


        [HttpPost]
        public async Task<IActionResult> ReportitemsFilter(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1940, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetaileDto>(filter, new List<BudgTransactionDetaileDto>());
            try
            {
                var res = await ReportFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("Reportitems", model);
                }
                TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                return View("Reportitems", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("Reportitems", model);
            }
        }
        [NonAction]
        public async Task<IQueryable<BudgTransactionDetaileDto>?> ReportFilter(BudgTransactionDetaileDto filter)
        {
            try
            {
                var items = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a =>
                    a.IsDeleted==false &&
                    a.DocTypeId == 3 &&
                    a.Finyear == session.FinYear &&
                    a.FacilityId == _session.FacilityId &&
                    (filter.Code == null || (a.Code != null && a.MCode.CompareTo(filter.Code) >= 0 && a.MCode.CompareTo(filter.Code2) <= 0)) &&
                    (filter.AccAccountCodeS == null || (a.AccAccountCode != null && a.AccAccountCode.Contains(filter.AccAccountCodeS))) &&
                    (filter.AccAccountNameS == null || (a.AccAccountName != null && a.AccAccountName.Contains(filter.AccAccountNameS))) &&
                    (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                );

                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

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

                    var details = new List<BudgTransactionDetaileDto>();

                    foreach (var item in res)
                    {
                        decimal value = 0;
                        var natureAccount = await accServiceManager.AccGroupService.GetOne(x => x.NatureAccount, s => s.AccGroupId == item.AccGroupId);

                        if (natureAccount != null && natureAccount.Data == 1)
                        {
                            value = item.Credit;
                        }
                        else if (natureAccount != null && natureAccount.Data == -1)
                        {
                            value = item.Debit;
                        }

                        var obj2 = new BudgTransactionDetaileDto
                        {
                            Value = value,
                            MCode = item.MCode,
                            AccAccountCode = item.AccAccountCode,
                            AccAccountName = item.AccAccountName,
                            AccAccountName2 = item.AccAccountName2,
                            DateGregorian = item.DateGregorian,
                            Description = item.Description
                        };

                        details.Add(obj2);
                    }

                    return details.AsQueryable();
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



        #region "transactions_Report_Excel"

        public async Task<IActionResult> PrintReportIndex(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1950, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetaileDto>(filter, new List<BudgTransactionDetaileDto>());
            await GetDDlWithDefaultAddR(filter, localization.GetResource1("All"));

            try
            {
                //get facility data
            
                    var res = await ReportFilter(filter);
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
                        return View("PrintReportIndex", model);
                    }
                }
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Reportitems", model);

                }

                return View("PrintReportIndex", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Reportitems", model);
            }
        }

        [HttpPost]

        public async Task<IActionResult> ReportExportExcel(BudgTransactionDetaileDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetailesVw>(filter, new List<BudgTransactionDetailesVw>());
            await GetDDlWithDefaultAddR(filter, localization.GetResource1("All"));

            try
            {
                var res = await ReportFilter(filter);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // الصف الأول للبيانات

                            // إضافة العنوان إلى الملف
                            string title = localization.GetCoreResource("ReportReinforcement");
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 6].Merge = true; // نفترض أن هناك 3 أعمدة في المجموع
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            // إضافة إطار ملون للخلية
                            var cell = worksheet.Cells[row, 1, row, 6];
                            cell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            cell.Style.Border.Top.Color.SetColor(System.Drawing.Color.Blue);
                            cell.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.Blue);
                            cell.Style.Border.Left.Color.SetColor(System.Drawing.Color.Blue);
                            cell.Style.Border.Right.Color.SetColor(System.Drawing.Color.Blue);
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.Size = 14;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                         localization.GetCoreResource("ReinforcementNO"),
                        localization.GetAccResource("items_No"),
                        localization.GetAccResource("itemsNameAr"),
                        localization.GetAccResource("DocDate"),
                        localization.GetAccResource("Amount"),
                        localization.GetAccResource("Description")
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
                                worksheet.Cells[row, 1].Value = item.MCode;
                                worksheet.Cells[row, 2].Value = item.AccAccountCode;
                                worksheet.Cells[row, 3].Value = item.AccAccountName;
                                worksheet.Cells[row, 4].Value = item.DateGregorian;
                                worksheet.Cells[row, 5].Value = string.Format("{0:N2}", item.Value);
                                worksheet.Cells[row, 6].Value = item.Description;
                                row++;
                            }

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;
                            var fileName = $"ReportReinforcements-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);
                        }


                }

                return View("Reportitems", model);
            }
            catch (Exception exp)
            {
                TempData["error"] = $"EXP: {exp.Message}";
                return View("Reportitems", model);
            }
        }

        public async Task<DDLViewModel> GetDDlWithDefaultAddR(BudgTransactionDetaileDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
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
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }


        #endregion "transactions_Report_Excel"




        #endregion "transactions_ Screen_Report"
    }
}

