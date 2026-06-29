using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.GB;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Globalization;
using System.Drawing;
using Logix.Application.DTOs.OPM;
using Logix.Domain.Main;
using Logix.Domain.OPM;
using Logix.Application.DTOs.SAL;
using Logix.Application.Services;
using Logix.Infrastructure.Resources;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class LinksInitialController : Controller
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


        public LinksInitialController(IMainServiceManager mainServiceManager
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






            var allCustomerType = await mainServiceManager.SysCustomerTypeService.GetAll();
            var deCustomerType = allCustomerType.Data.ToList();
            var ddCustomerTypesList = listHelper.GetFromList<long>(deCustomerType.Select(s => new DDListItem<long> { Name = s.CusTypeName, Value = s.TypeId }), selectedValue: 1, defaultText: defaultText);
            ddlvm.AddList(nameof(ddCustomerTypesList), ddCustomerTypesList);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && d.FacilityId == _session.FacilityId);
            var depts = allDepts.Data;
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            var ddDeptsListS = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsListS), ddDeptsListS);

            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            //var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = "";
            if (itemsExpenses.Succeeded)
            {
                GetGroupId += itemsExpenses.Data + ",";

            }
            //if (itemsIncome.Succeeded)
            //{
            //    GetGroupId += itemsIncome.Data + ",";
            //}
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
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }
            var ddlvm = new DDLViewModel();
            var allCustomerType = await mainServiceManager.SysCustomerTypeService.GetAll();
            var deCustomerType = allCustomerType.Data.ToList();
            var ddCustomerTypesList = listHelper.GetFromList<long>(deCustomerType.Select(s => new DDListItem<long> { Name = s.CusTypeName, Value = s.TypeId }), selectedValue: (long)(model.AccAccountType), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCustomerTypesList), ddCustomerTypesList);



            var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && d.FacilityId == _session.FacilityId);
            var depts = allDepts.Data;
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: model.DeptID ?? 0, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);
            var ddDeptsListS = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: model.DeptIDS ?? 0, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsListS), ddDeptsListS);

            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            //var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = "";
            if (itemsExpenses.Succeeded)
            {
                GetGroupId += itemsExpenses.Data + ",";

            }
            //if (itemsIncome.Succeeded)
            //{
            //    GetGroupId += itemsIncome.Data + ",";
            //}
            var AccGroupId = GetGroupId.Split(',');
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
            ViewData["DDL"] = ddlvm;



            return ddlvm;
        }
        [NonAction]

        public async Task<DDLViewModel> GetDDlWithDefault(BudgTransactionEditDto model, String defaultText)
        {

            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();
            var allCustomerType = await mainServiceManager.SysCustomerTypeService.GetAll();
            var deCustomerType = allCustomerType.Data.ToList();
            var ddCustomerTypesList = listHelper.GetFromList<long>(deCustomerType.Select(s => new DDListItem<long> { Name = s.CusTypeName, Value = s.TypeId }), selectedValue: (long)(model.AccAccountType), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCustomerTypesList), ddCustomerTypesList);
            int lang = session.Language;



            var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && d.FacilityId == _session.FacilityId);
            var depts = allDepts.Data;
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: model.DeptID ?? 0, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            //var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = "";
            if (itemsExpenses.Succeeded)
            {
                GetGroupId += itemsExpenses.Data + ",";

            }
            //if (itemsIncome.Succeeded)
            //{
            //    GetGroupId += itemsIncome.Data + ",";
            //}
            var AccGroupId = GetGroupId.Split(',');
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultREp(BudgTransactionDetaileDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }
            var ddlvm = new DDLViewModel();
            var allCustomerType = await mainServiceManager.SysCustomerTypeService.GetAll();
            var deCustomerType = allCustomerType.Data.ToList();
            var ddCustomerTypesList = listHelper.GetFromList<long>(deCustomerType.Select(s => new DDListItem<long> { Name = s.CusTypeName, Value = s.TypeId }), selectedValue: (long)(model.AccAccountType), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCustomerTypesList), ddCustomerTypesList);




            ViewData["DDL"] = ddlvm;



            return ddlvm;
        }
        #endregion "transactions_load"

        #region "transactions_Search"

        public async Task<IActionResult> Index(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(2085, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));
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
            var chk = await permission.HasPermission(2085, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));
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
                               a.DocTypeId == 8 &&
                               a.FinYear == session.FinYear &&
                               a.FacilityId == _session.FacilityId &&
                               (filter.Code == null || (a.Code != null && a.Code.CompareTo(filter.Code) >= 0 && a.Code != null && a.Code.CompareTo(filter.Code2) <= 0)) &&
                               (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                               && (filter.DeptIDS > 0 ? a.DeptID == filter.DeptIDS : true)

                            

                               );

                if (items.Succeeded)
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
        #region "transactions_ADD"
        public async Task<ActionResult> Add()
        {

            var chk = await permission.HasPermission(2085, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
            await GetDDl(localization.GetResource1("Choose"));
            //return view with dto to take the default value of DateGregorian->(dateTime.Now)

            return View(new BudgTransactionVM());
        }

        [HttpPost]
        public async Task<IActionResult> Add(BudgTransactionVM obj, IFormFile? file)
        {
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                return View(obj);

            }

            try
            {


                var AccAccountIdFrom = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileDto.AccAccountCode && x.IsDeleted == false);

                obj.BudgTransactionDetaileDto.AccAccountId = AccAccountIdFrom.Data;
                if (file != null && file.Length > 0)
                {
                    var addFile = await filesHelper.SaveFile(file, "AllFiles");
                    if (!string.IsNullOrEmpty(addFile))
                    {
                        obj.BudgTransactionDto.AttachFile = addFile;
                    }
                }
                var vm = new BudgTransactionVM { BudgTransactionDto = obj.BudgTransactionDto };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.BudgTransactionDto.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    var ddl = await GetDDl(localization.GetResource1("Choose"));
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                var items = await gbServiceManager.BudgTransactionsService.GetAll();
                long codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data.Where(x => x.FinYear == _session.FinYear && x.DocTypeId == 8 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionDto.DateGregorian.Substring(0, 4));
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.Code) ? Convert.ToInt64(t.Code) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                obj.BudgTransactionDetaileDto.CostCenterCode = null;
                obj.BudgTransactionDetaileDto.CostCenterName2 = null;
                obj.BudgTransactionDetaileDto.TypeID = 1;
                obj.BudgTransactionDetaileDto.CcId = 0;
                vm.Children.Add(obj.BudgTransactionDetaileDto);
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
                vm.BudgTransactionDto.DocTypeId = 8;
                vm.BudgTransactionDto.StatusId = 2;
                vm.BudgTransactionDto.IsDeleted = false;
                vm.BudgTransactionDto.CreatedOn = DateTime.UtcNow;
                vm.BudgTransactionDto.Code = code;
                vm.BudgTransactionDto.CreatedBy = (int)_session.UserId;

                var CustomerId = await mainServiceManager.SysCustomerService.GetOne(s => s.Id, x => x.Code == vm.BudgTransactionDto.CustomerCode && x.IsDeleted == false && x.CusTypeId == vm.BudgTransactionDto.AccAccountType);
                vm.BudgTransactionDto.CustomerId = CustomerId.Data;
                var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == vm.BudgTransactionDto.CostCenterCode && x.IsDeleted == false);
                vm.BudgTransactionDto.CcId = CostCenterId.Data;




                var addRes = await gbServiceManager.BudgTransactionsService.AddDetaile2(vm);
                if (addRes.Succeeded)
                {
                    ViewData["Code"] = addRes.Data.Code;

                    var addFile = await filesHelper.SaveFiles(addRes.Data.Id, 125);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }

                    TempData.AddSuccessMessage("success");
                    var ddl = await GetDDl(localization.GetResource1("Choose"));
                    obj.BudgTransactionDto.Id = addRes.Data.Id;
                    return View(obj);
                    //return RedirectToAction(nameof(Index));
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
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                TempData.AddErrorMessage($"{ex.Message}");

                return View(obj);
            }
        }


        #endregion "transactions_Add"
        //=================transactions_Update================================
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {

            var chk = await permission.HasPermission(2085, PermissionType.Edit);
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

                long mainId = EncryptionHelper.Decrypt<long>(encId);
              
                var getItem = await gbServiceManager.BudgTransactionsService.GetForUpdate<BudgTransactionEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var isExist = await gbServiceManager.BudgTransactionsService.GetOne(c => c.ReferenceNo == mainId && c.IsDeleted == false);
                    if (isExist.Succeeded && isExist.Data != null)
                    {
                        TempData.AddErrorMessage("قد تم مسبقا تحويل الى  ارتباط نهائي");
                    }
                    var ddl = await GetDDlWithDefault(getItem.Data, localization.GetResource1("Choose"));
                    await filesHelper.HandleFilesEdit(mainId, 125);
                    var model = await gbServiceManager.BudgTransactionDetaileService.GetAllM(x => x.TId == mainId && x.IsDeleted == false);
                    //if (model.Data.Count() > 0) { 
                 
                    //--------------------------------------------------------------
                    var model2 = model.Data.OrderBy(x => x.Id).FirstOrDefault();
                    var AccData = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == model2.AccAccountId);
                    if (AccData.Succeeded)
                    {
                        model2.AccAccountCode = AccData.Data.AccAccountCode;
                        model2.AccAccountName = AccData.Data.AccAccountName;

                    }
                    else
                    {
                        TempData.AddErrorMessage($"البند رقم {model2.AccAccountId} غير موجود");
                        return RedirectToAction(nameof(Index));
                    }
                    int lang = session.Language;
                    var SysCustomer = await mainServiceManager.SysCustomerService.GetById(getItem.Data.CustomerId ?? 0);
                    if (SysCustomer.Succeeded)
                    {

                        getItem.Data.CustomerCode = SysCustomer.Data.Code;
                        if (lang == 1)
                        {
                            getItem.Data.CustomerName = SysCustomer.Data.Name;
                        }
                        else
                        {
                            getItem.Data.CustomerName = SysCustomer.Data.Name2;
                        }

                    }

                    var CostCenters = await accServiceManager.AccCostCenterService.GetById(getItem.Data.CcId ?? 0);
                    if (CostCenters.Succeeded)
                    {
                        getItem.Data.CostCenterCode = CostCenters.Data.CostCenterCode;
                        if (lang == 1)
                        {
                            getItem.Data.CostCenterName = CostCenters.Data.CostCenterName;
                        }
                        else
                        {
                            getItem.Data.CostCenterName = CostCenters.Data.CostCenterName2;
                        }
                    }
                    //}
                    //--------------------------------------------------------------
                    // تحويل البيانات إلى العرض

                
                    var viewModel = new BudgTransactionEditVM
                    {
                        BudgTransactionEditDto = getItem.Data,
                        BudgTransactionDetaileEditDto = model2

                    };
                    return View(viewModel);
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
        public async Task<IActionResult> Edit(BudgTransactionEditVM obj)
        {


            if (!ModelState.IsValid)
            {
                var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto, localization.GetResource1("Choose"));
                return View(obj);
            }
            try
            {

                var isExist = await gbServiceManager.BudgTransactionsService.GetOne(c => c.ReferenceNo == obj.BudgTransactionEditDto.Id && c.IsDeleted == false);
                if (isExist.Succeeded && isExist.Data != null)
                {
                    TempData.AddErrorMessage("لا يمكنك  التعديل  قد تم مسبقا تحويل الى  ارتباط نهائي");
                    var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto, localization.GetResource1("Choose"));

                    return View(obj);
                }

                var CustomerId = await mainServiceManager.SysCustomerService.GetOne(s => s.Id, x => x.Code == obj.BudgTransactionEditDto.CustomerCode && x.IsDeleted == false && x.CusTypeId == obj.BudgTransactionEditDto.AccAccountType);
                obj.BudgTransactionEditDto.CustomerId = CustomerId.Data;
                var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == obj.BudgTransactionEditDto.CostCenterCode && x.IsDeleted == false);
                obj.BudgTransactionEditDto.CcId = CostCenterId.Data;


                if (obj.BudgTransactionDetaileEditDto.AccAccountId == 0 || obj.BudgTransactionDetaileEditDto.AccAccountId == null)
                {
                    var AccAccountIdFrom = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileEditDto.AccAccountCode && x.IsDeleted == false);
                    obj.BudgTransactionDetaileEditDto.AccAccountId = AccAccountIdFrom.Data;

                }



                var vm = new BudgTransactionEditVM { BudgTransactionEditDto = obj.BudgTransactionEditDto };

                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.BudgTransactionEditDto.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto, localization.GetResource1("Choose"));

                    return View(obj);
                }
                obj.BudgTransactionDetaileEditDto.CostCenterCode = null;
                obj.BudgTransactionDetaileEditDto.CostCenterName2 = null;
                obj.BudgTransactionDetaileEditDto.TypeID = 1;
                obj.BudgTransactionDetaileEditDto.CcId = 0;
                vm.Children.Add(obj.BudgTransactionDetaileEditDto);
                vm.BudgTransactionEditDto.DocTypeId = 8;
                vm.BudgTransactionEditDto.StatusId = 2;
                vm.BudgTransactionEditDto.IsDeleted = false;
                vm.BudgTransactionEditDto.FinYear = _session.FinYear;
                var addRes = await gbServiceManager.BudgTransactionsService.UpdateDetaile2(vm);
                if (addRes.Succeeded)
                {
                    await filesHelper.UpdateFiles(addRes.Data.Id, 125);
                    var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto, localization.GetResource1("Choose"));

                    TempData.AddSuccessMessage("success");
                    //return RedirectToAction(nameof(Index));
                    return View(obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto, localization.GetResource1("Choose"));
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto, localization.GetResource1("Choose"));

                TempData.AddErrorMessage($"{ex.Message}");

                return View(obj);
            }
        }

        #endregion "transactions_Update"
        //=================transactions_Delete================================

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(2085, PermissionType.Delete);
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
        #region==========Print==

        public async Task<ActionResult> PrintAdd(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(2085, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الارتباط أولا";
                    return RedirectToAction("Add");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الارتباط أولا";
                    return RedirectToAction("Add");
                }

                var Budg = await gbServiceManager.BudgTransactionsService.GetOneVW(i => i.Id == Id && i.FlagDelete == false);
                if (Budg.Succeeded && Budg.Data != null)
                {
                    var DeptName = await mainServiceManager.SysDepartmentService.GetOne(S => S.Name, x => x.Id == Budg.Data.DeptID);
                    var AccAccountName = await mainServiceManager.SysCustomerService.GetOne(S => S.Name, x => x.Id == Budg.Data.CustomerId);
                    string EmpCode = "";
                    var Detailsdata = await gbServiceManager.BudgTransactionDetaileService.GetOneVW(c => c.TId == Budg.Data.Id);
                    string ItemsName = "";
                    string ItemsNo = "";
                    decimal Amount = 0;
                    if (Detailsdata.Succeeded)
                    {
                        ItemsName = Detailsdata.Data.AccAccountName;
                        ItemsNo = Detailsdata.Data.AccAccountCode;
                        Amount = Detailsdata.Data.Debit;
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
                        };

                        return View(obj);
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

            TempData["ErrorMessage"] = "يرجى اضافة الارتباط أولا";
            return RedirectToAction("Add");
        }

        public async Task<ActionResult> PrintEdit(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(2085, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الارتباط أولا";
                    return RedirectToAction("Index");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة الارتباط أولا";
                    return RedirectToAction("Index");
                }

                var Budg = await gbServiceManager.BudgTransactionsService.GetOneVW(i => i.Id == Id && i.FlagDelete == false);
                if (Budg.Succeeded && Budg.Data != null)
                {
                    var DeptName = await mainServiceManager.SysDepartmentService.GetOne(S => S.Name, x => x.Id == Budg.Data.DeptID);
                    var AccAccountName = await mainServiceManager.SysCustomerService.GetOne(S => S.Name, x => x.Id == Budg.Data.CustomerId);
                    string EmpCode = "";
                    var Detailsdata = await gbServiceManager.BudgTransactionDetaileService.GetOneVW(c => c.TId == Budg.Data.Id);
                    string ItemsName = "";
                    string ItemsNo = "";
                    decimal Amount = 0;
                    if (Detailsdata.Succeeded)
                    {
                        ItemsName = Detailsdata.Data.AccAccountName;
                        ItemsNo = Detailsdata.Data.AccAccountCode;
                        Amount = Detailsdata.Data.Debit;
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
                        };

                        return View(obj);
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

            TempData["ErrorMessage"] = "يرجى اضافة الارتباط أولا";
            return RedirectToAction("Edit", new { encId = encId });
        }


        #endregion
        #region "transactions_Excel"

        public async Task<IActionResult> PrintIndex(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(2085, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));
            try
            {
              
                    var res = await Filter(filter);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                    //get facility data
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
                    return View("Index", model);

                }

                return View("PrintIndex", model);
            }
            catch (Exception exp)
            {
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

                                // Add title to the worksheet
                                worksheet.Cells["A1"].Value = localization.GetCoreResource("InitialCorrelation");
                                worksheet.Cells["A1:I1"].Merge = true; // Merge cells for the title
                                worksheet.Cells["A1:I1"].Style.Font.Size = 16;
                                worksheet.Cells["A1:I1"].Style.Font.Bold = true;
                                worksheet.Cells["A1:I1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                int row = 2; // Starting row for data

                                // Insert table headers
                                var headers = new List<string>
                    {
                         localization.GetCoreResource("linkNo"),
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
                                var fileName = $"LinksInitial-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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


    }
}
