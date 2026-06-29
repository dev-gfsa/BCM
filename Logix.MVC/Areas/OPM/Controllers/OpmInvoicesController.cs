using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.SAL;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Logix.Domain.OPM;
using Logix.Domain.SAL;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Globalization;
using System.Linq;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class OpmInvoicesController : Controller
    {
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IOPMServiceManager oPMServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly ISalServiceManager salServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPMServiceManager pmServiceManager;
        private readonly IFilesHelper filesHelper;
        private readonly IExportService _exportService;
        private readonly IWebHostEnvironment env;
        private readonly ISysConfigurationHelper configurationHelper;

        public OpmInvoicesController(ISysConfigurationHelper configurationHelper, IPermissionHelper permission, IDDListHelper listHelper, ISessionHelper session
            , ILocalizationService localization, IOPMServiceManager oPMServiceManager, IMainServiceManager mainServiceManager
             , IHrServiceManager hRServiceManager
            , ISalServiceManager salServiceManager
            , IAccServiceManager accServiceManager
            , IPMServiceManager pmServiceManager
            , IFilesHelper filesHelper
            , IExportService exportService
            ,IWebHostEnvironment env
            )
        {
            this.configurationHelper = configurationHelper;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
            this.oPMServiceManager = oPMServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.hrServiceManager = hRServiceManager;
            this.salServiceManager = salServiceManager;
            this.accServiceManager = accServiceManager;
            this.pmServiceManager = pmServiceManager;
            this.filesHelper = filesHelper;
            this._exportService = exportService;
            this.env = env;
        }
        #region "transactions_load"

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDl(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;


            ////------------------------------------------

            var AllDDLMsId = await oPMServiceManager.OpmPayrollService.GetAll();
            var deDDLMsId = AllDDLMsId.Data?.Where(d => d.IsDeleted == false).ToList();
            var DDLMsId = listHelper.GetFromList<long>(deDDLMsId.Select(s => new DDListItem<long> { Name = s.MsCode.ToString() + " : " + " للشهر" + s.MsMothTxt, Value = s.MsId }), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLMsId), DDLMsId);
            //---------------------------------------------------
            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //--------------------------------------------------------
            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);
            //------------------------------------------
            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);
            //-------------------------------------------------------
            var allPaymentTerm = await salServiceManager.SalPaymentTermService.GetAll();
            var PaymentTerm = allPaymentTerm.Data.Where(d => d.IsDeleted == false);
            var DDLPaymentTerm = listHelper.GetFromList<int>(PaymentTerm.Select(s => new DDListItem<int> { Name = lang == 1 ? s.PaymentTerms : s.PaymentTerms2 ?? s.PaymentTerms, Value = (int)s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLPaymentTerm), DDLPaymentTerm);
            ///---------------------------------------------------
            ///      var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);
            //-------------------------------------------------DDLCashOnhand
            //var allCashOnhand = await accServiceManager.AccCashOnHandListVwService.GetAllVW();
            //var deCashOnhand = allCashOnhand.Data.Where(d => d.IsDeleted == false && d.FacilityId == session.FacilityId);

            //var DDLCashOnhand = listHelper.GetFromList<long>(deCashOnhand.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.AccAccountId ?? 0 }), defaultText: defaultText);
            //ddlvm.AddList(nameof(DDLCashOnhand), DDLCashOnhand);
            //-------------------------------------------------DDLPeriods
            var allPeriods = await accServiceManager.AccPeriodsService.GetAllVW();
            var dePeriods = allPeriods.Data.Where(d => d.PeriodState == 1 && d.FacilityId == session.FacilityId && d.FinYear == session.FinYear);
            var DDLPeriods = listHelper.GetFromList<long>(dePeriods.Select(s => new DDListItem<long> { Name = lang == 1 ? s.PeriodDate : s.PeriodDate2 ?? s.PeriodDate, Value = s.PeriodId }), selectedValue: session.PeriodId, hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLPeriods), DDLPeriods);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]

        public async Task<DDLViewModel> GetDDlWithDefault(OpmTransactionEditVM model, bool hasDefault = true, string defaultText = "choose")
        {
            if (model == null)
            {
                return await GetDDl();
            }
            int lang = session.Language;
            var ddlvm = new DDLViewModel();



            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }),selectedValue:model.SalTransactionDto.BranchId??0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var DDLCurrencys = listHelper.GetFromList<int>(deCurrency.Select(s => new DDListItem<int> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: model.SalTransactionDto.CurrencyId??0, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);
            //-------------------------------------------------------


            var allPaymentTerm = await salServiceManager.SalPaymentTermService.GetAll();
            var PaymentTerm = allPaymentTerm.Data.Where(d => d.IsDeleted == false);
            var DDLPaymentTerm = listHelper.GetFromList<int>(PaymentTerm.Select(s => new DDListItem<int> { Name = lang == 1 ? s.PaymentTerms : s.PaymentTerms2 ?? s.PaymentTerms, Value = (int)s.Id }), selectedValue: (int)(model.SalTransactionDto.PaymentTermsId), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLPaymentTerm), DDLPaymentTerm);
            //-------------------------------------------------DDLPeriods
            var allPeriods = await accServiceManager.AccPeriodsService.GetAllVW();
            var dePeriods = allPeriods.Data.Where(d => d.PeriodState == 1 && d.FacilityId == session.FacilityId && d.FinYear == session.FinYear);
            var DDLPeriods = listHelper.GetFromList<long>(dePeriods.Select(s => new DDListItem<long> { Name = lang == 1 ? s.PeriodDate : s.PeriodDate2 ?? s.PeriodDate, Value = s.PeriodId }), selectedValue: session.PeriodId, hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLPeriods), DDLPeriods);
            //-------------------------------------------------DDLCashOnhand
            //var allCashOnhand = await accServiceManager.AccCashOnHandListVwService.GetAllVW();
            //var deCashOnhand = allCashOnhand.Data.Where(d => d.IsDeleted == false && d.FacilityId == session.FacilityId);

            //var DDLCashOnhand = listHelper.GetFromList<long>(deCashOnhand.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.AccAccountId ?? 0 }), selectedValue: (long)(model.SalTransactionDto.AccAccountCash), defaultText: defaultText);
            //ddlvm.AddList(nameof(DDLCashOnhand), DDLCashOnhand);      ///---------------------------------------------------
              //------------------------------------------
            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText:"all");
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(SalTransactionDto filter, bool hasDefault = true, string defaultText = "all")
        {
            //using in index
            if (filter == null)
            {
                return await GetDDl();
            }
            int lang = session.Language;
            var ddlvm = new DDLViewModel();

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), selectedValue: filter.BranchId ?? 0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultitems(OPMTransactionsDetailsDto filter, bool hasDefault = true, string defaultText = "all")
        {
            //using in index
            if (filter == null)
            {
                return await GetDDl();
            }
            int lang = session.Language;
            var ddlvm = new DDLViewModel();

            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }),selectedValue:Convert.ToInt64(filter.MsMonth), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
          
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }),selectedValue: Convert.ToInt64(filter.LocationId), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [HttpGet]
        public async Task<IActionResult> GetLocations(string cusCode)
        {
            //var Items = new List<OPMTransactionsDetailsDto>();
            //session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll, Items);
            ////جلب المواقع الخاصة بالعقد
            if (cusCode == "0")
            {
                var locations = new SelectList(new List<DDListItem<OpmContractLocation>>());
                return Json(new { locations });
            }
            else if (string.IsNullOrEmpty(cusCode))
            {
                var allLocations = await mainServiceManager.SysDepartmentService.GetAll(d => d.IsDeleted == false && d.TypeId == 2 && d.StatusId == 1);
                if (allLocations.Succeeded && allLocations.Data.Any())
                {
                    var locations2 = listHelper.GetFromList<long>(allLocations.Data.Select(l => new DDListItem<long> { Name = (session.Language == 1) ? l.Name : l.Name2 ?? l.Name, Value = l.Id }), hasDefault: true, defaultText: "choose");
                    return Json(new { locations = locations2 });
                }
            }
            else
            {
                var contract = await oPMServiceManager.OpmContractService.GetOne(c => c.Id, c => c.Code != null && c.Code.Equals(cusCode) && c.IsDeleted == false);
                if (contract.Succeeded && contract.Data > 0)
                {
                    var allLocations = await oPMServiceManager.OpmContractLocationService.GetAllVW(d => d.ContractId != null && d.ContractId == contract.Data && d.IsDeleted == false);
                    if (allLocations.Succeeded && allLocations.Data.Any())
                    {
                        var locations = listHelper.GetFromList<long>(allLocations.Data.DistinctBy(l => l.LocationId).Select(l => new DDListItem<long> { Name = (session.Language == 1) ? l.LocationName : l.LocationName2 ?? l.LocationName, Value = l.LocationId ?? 0 }), hasDefault: true, defaultText: "choose");
                        return Json(new { locations });
                    }
                }
            }

            var emptyLocations = new SelectList(new List<DDListItem<OpmContractLocation>>());
            return Json(new { locations = emptyLocations });
        }
        #endregion "transactions_load"

        #region "transactions_Search"
        public async Task<IActionResult> Index(SalTransactionDto filter)
        {
            var chk = await permission.HasPermission(1988, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());

            await GetDDlWithDefault(filter, true, "all");

            try
            {
                var res = await Filter(filter, 8);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("Index", model);
                }
                model.ListModel = res.ToList();
                if (!model.ListModel.Any())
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
        public async Task<IQueryable<SalTransactionsVw>?> Filter(SalTransactionDto filter, int TransTypeId)
        {
            try
            {
                var items = await salServiceManager.SalTransactionService.GetAllVW(a => a.IsDeleted == false && a.TransTypeId == TransTypeId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    if (filter == null)
                    {
                        return res;
                    }
                    if (!string.IsNullOrEmpty(filter.Code))
                    {
                        res = res.Where(s => s.Code != null && s.Code.Contains(filter.Code));
                    }
                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(s => s.BranchId != null && s.BranchId.Equals(filter.BranchId));
                    }

                    if (!string.IsNullOrEmpty(filter.FromDate))
                    {
                        res = res.Where(s => s.Date1 != null && (DateTime.ParseExact(s.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= DateTime.ParseExact(filter.FromDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }
                    if (!string.IsNullOrEmpty(filter.ToDate))
                    {
                        res = res.Where(s => s.Date1 != null && (DateTime.ParseExact(s.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= DateTime.ParseExact(filter.ToDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }

                    if (filter.EmpId != null && filter.EmpId > 0)
                    {
                        res = res.Where(s => s.EmpId != null && s.EmpId.Equals(filter.EmpId));
                    }
                    if (!string.IsNullOrEmpty(filter.CustomerCode))
                    {
                        res = res.Where(s => s.CustomerCode != null && s.CustomerCode.Equals(filter.CustomerCode));
                    }
                    if (!string.IsNullOrEmpty(filter.CustomerName))
                    {
                        res = res.Where(s => s.CustomerName != null && s.CustomerName.Contains(filter.CustomerName));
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


        #region "transactions_Invoices_Add"

        public async Task<IActionResult> Add()
        {
            try
            {
                setErrors();
                var chk = await permission.HasPermission(1988, PermissionType.Add);
                if (!chk)
                {
                    return View("AccessDenied");
                }



              
                var vm = new OpmTransactionAddVM ();

                await GetDDl(hasDefault: true, defaultText: "choose");
                var Items = new List<OPMTransactionsDetailsDto>();
                session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll, Items);
                var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == session.EmpId && e.IsDeleted == false);
                if(employee.Succeeded&&employee.Data != null)
                {
                    vm.SalTransactionDto.EmpCode = employee.Data.EmpId;
                    vm.SalTransactionDto.EmpName = (session.Language == 1) ? employee.Data.EmpName : employee.Data.EmpName2;
                }
                
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Add(OpmTransactionAddVM obj)
        {
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            var Detailes = session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll);

            if (Detailes.Count == 0)
            {

                TempData.AddWarningMessage("Addrecordsfirst");
                return View(obj);
            }
            if (!ModelState.IsValid)
            {
                return View(obj);
            }
            try
            {


                var SalVw = new SalTransactionVM { SalTransactionDto = obj.SalTransactionDto };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.PeriodId == SalVw.SalTransactionDto.PeriodId &&
                                DateTime.TryParseExact(obj.SalTransactionDto.Date1, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {

                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                if (!string.IsNullOrEmpty(obj.SalTransactionDto.CustomerCode))
                {
                    var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == SalVw.SalTransactionDto.CustomerCode && s.CusTypeId == 2 && s.IsDeleted == false);
                    if (cudid.Succeeded)
                    {
                        SalVw.SalTransactionDto.CustomerId = cudid.Data;
                    }
                }

                SalVw.SalTransactionDto.RecipientName = obj.SalTransactionDto.CustomerName;

                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == SalVw.SalTransactionDto.EmpCode);
                if (Eid.Succeeded)
                {
                    SalVw.SalTransactionDto.EmpId = Eid.Data;
                }
                //--------------------الترقيم حسب النوع الاساسي
                int SysAppTypeId = 1;
                String Code = null;
                long NO = 0;
                string POSCode = obj.SalTransactionDto.Code; //--فقط للإحتفاظ برقم الكود الجاي من نقاط البيع
                long POSNo = NO;   ///--فقط للإحتفاظ برقم الكود الجاي من نقاط البيع
                string Fin_year_Code;
                Boolean? NOByBranch = false;
                Boolean InvnumberingYearly = false;
                var SALSetting = await salServiceManager.SalSettingService.GetOne(x => x.FacilityId == session.FacilityId);
                if (SALSetting.Succeeded)
                {
                    NOByBranch = SALSetting.Data.NoByBranch ?? false;
                    InvnumberingYearly = SALSetting.Data.InvNumberingYearly ?? false;

                }
                //-----------------------------------
                var finYearCode = new AccFinancialYearDto();

                var res = await accServiceManager.AccFinancialYearService.GetAll(
                 s => s.IsDeleted == false && s.FacilityId == session.FacilityId);
                if (res.Succeeded)
                {
                    if (obj.SalTransactionDto.Date1 != null)
                    {
                        DateTime parsedDate = DateTime.ParseExact(obj.SalTransactionDto.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        finYearCode = res.Data.FirstOrDefault(x =>
                             parsedDate >= DateTime.ParseExact(x.StartDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)
                                && parsedDate <= DateTime.ParseExact(x.EndDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)

                            );

                    }
                }
                //---------------------------------------------------
                if (finYearCode == null)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");

                    return View(obj);
                }
                var FinYearGregorian = finYearCode.FinYearGregorian;
                // Assuming finYearCode is of type string
                var FinYearGregorian2 = FinYearGregorian.ToString().Substring(2, 2);

                long No = 0;
                string BranchCode = "";
                long codeAut = 0;

                if (NOByBranch == true)
                {

                    var Branch = await mainServiceManager.InvestBranchService.GetOne(x => x.BranchId == obj.SalTransactionDto.BranchId);
                    if (Branch.Succeeded)
                    {
                        BranchCode = Branch.Data.BranchCode;
                    }

                    var SalNo = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 8 && x.BranchId == obj.SalTransactionDto.BranchId && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2);
                    if (SalNo.Succeeded)
                    {

                        var filteredItems = SalNo.Data;
                        codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                        No = codeAut;
                    }

                    if (InvnumberingYearly == true)
                    {
                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 8 && x.BranchId == obj.SalTransactionDto.BranchId && x.FacilityId == session.FacilityId && x.Date1.Substring(1, 4) == obj.SalTransactionDto.Date1.Substring(1, 4));
                        if (SalNoy.Succeeded)
                        {

                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                            No = codeAut;
                        }
                     

                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 8);
                        if (TransactionsType.Succeeded)

                        {

                            Code = TransactionsType.Data.Code + BranchCode + '-' + FinYearGregorian2 + '-' + No.ToString();
                        }
                    }
                    else
                    {
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 8);
                        if (TransactionsType.Succeeded)

                        {
                            No = codeAut;
                            Code = TransactionsType.Data.Code + BranchCode + '-' + No.ToString();
                        }
                    }
                }
                else
                {
                    if (InvnumberingYearly == true)
                    {
                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 8 && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2 && x.Date1.Substring(1, 4) == obj.SalTransactionDto.Date1.Substring(1, 4));
                        if (SalNoy.Succeeded)
                        {

                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                            No = codeAut;
                        }
                       
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 8);
                        if (TransactionsType.Succeeded)

                        {
                            Code = TransactionsType.Data.Code + '-' + FinYearGregorian2 + '-' + No.ToString();
                        }
                    }
                    else
                    {
                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 8  && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2); //--استبعاد الترقيم الجالي من نقاط البيع
                        if (SalNoy.Succeeded)
                        {

                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                            No = codeAut;
                        }
                       
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 8);
                        if (TransactionsType.Succeeded)

                        {
                            Code = TransactionsType.Data.Code + '-' + No.ToString();
                        }
                    }
                }


                //======/*==*/=============
                obj.SalTransactionDto.Code = Code;
                obj.SalTransactionDto.No = No;

                SalVw.DetailsList.AddRange(session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll));

                SalVw.SalTransactionDto.TransTypeId = 8;
                SalVw.SalTransactionDto.CustomerType = 2;
                SalVw.SalTransactionDto.DocTypeId = 101;
                //SalVw.SalTransactionDto.DocTypeId = 101;

                SalVw.SalTransactionDto.StatusId = 1;
                SalVw.SalTransactionDto.Subtotal = Convert.ToDecimal(SalVw.SalTransactionDto.Total) - Convert.ToDecimal(SalVw.SalTransactionDto.DiscountAmount);

                var AddRes = await salServiceManager.SalTransactionService.AddDelInvoices(SalVw);
                if (AddRes.Succeeded)
                {
                    ViewData["Code"] = AddRes.Data.Code;
                    var Items = new List<OPMTransactionsDetailsDto>();
                    session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll, Items);



                    // انشاء ال QR 
                    var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facility.Succeeded)
                    {
                        var invPath = Path.Join(env.WebRootPath, FilesPath.InvoiceQrPath);
                        var zacatPath = Path.Join(env.WebRootPath, FilesPath.ZacatQrPath);
                        var qrResInvoice = QRHelper.GenerateQRforInvoice(invPath, AddRes.Data.Id??0, facility.Data.FacilityName, facility.Data.VatNumber, AddRes.Data.Total ?? 0, AddRes.Data.DiscountAmount , AddRes.Data.VatAmount ?? 0, AddRes.Data.Date1, AddRes.Data.Code);
                        var qrResZATAC = QRHelper.GenerateQRforZATCA(zacatPath ,AddRes.Data.Id??0, facility.Data.FacilityName, facility.Data.VatNumber, AddRes.Data.Total ?? 0, AddRes.Data.DiscountAmount , AddRes.Data.VatAmount ?? 0, AddRes.Data.Date1, AddRes.Data.Code);
                        if (!string.IsNullOrEmpty(qrResZATAC))
                        {
                            Console.WriteLine($"====  QR added successfully at: {qrResInvoice}");
                        }
                    }
                    ////حفظ المرفق
                    //string empCodes = "";
                    //foreach (var item in SalVw.DetailsList)
                    //{
                    //    var emps = await oPMServiceManager.OpmContarctEmpService.GetAllVW(e => e.ItemsId == item.ItemId && e.IsDeleted == false);
                    //    if (emps.Succeeded && emps.Data.Any())
                    //    {
                    //        foreach (var emp in emps.Data)
                    //        {
                    //            if (!string.IsNullOrEmpty(empCodes))
                    //            {
                    //                empCodes += "," + emp.EmpCode;
                    //            }
                    //            else
                    //            {
                    //                empCodes += emp.EmpCode;
                    //            }
                    //        }
                    //    }
                    //}

                    ////if (!string.IsNullOrEmpty(empCodes))
                    ////{
                    ////    var chkSave = await SaveInvoiceAttachment(empCodes, AddRes.Data.Id??0);
                    ////    if (chkSave)
                    ////        TempData.AddSuccessMessage("success");
                    ////    else
                    ////        TempData.AddErrorMessage("تم حفظ بيانات الفاتورة، لكن حدث خطأ أثناء حفظ مرفق الفاتورة");
                    ////}
                    ////else
                    ////{
                    ////    TempData.AddErrorMessage("تم حفظ بيانات الفاتورة، لكن لا يوجد رقم لأي موظف من أجل حفظ مرفق الفاتورة");
                    ////}
                    TempData.AddSuccessMessage("success");
                    obj.SalTransactionDto = AddRes.Data;
                    return View(obj);
                }
                else
                {
                    TempData.AddErrorMessage($"{AddRes.Status.message}");
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View(obj);
            }
        }
        #endregion "transactions_Invoices_Add"

        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {
            setErrors();
            var chk = await permission.HasPermission(1988, PermissionType.Edit);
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
                var detailes = new List<OPMTransactionsDetailsDto>();
                session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll, detailes);


                long mainId = EncryptionHelper.Decrypt<long>(encId);
                var getItem = await salServiceManager.SalTransactionService.GetForUpdate<SalTransactionEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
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
                    var HrEmp = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id == getItem.Data.EmpId && x.IsDeleted == false);
                    if (HrEmp.Succeeded)
                    {

                        getItem.Data.EmpCode = HrEmp.Data.EmpId;
                        if (lang == 1)
                        {
                            getItem.Data.EmpName = HrEmp.Data.EmpName;
                        }
                        else
                        {
                            getItem.Data.EmpName = HrEmp.Data.EmpName2;
                        }

                    }
                    var JID = await accServiceManager.AccJournalMasterService.GetOne(x => x.JCode, s => s.ReferenceNo == getItem.Data.Id && s.DocTypeId == 101 &&s.IsDeleted==false);
                    getItem.Data.JID = JID.Data;



                    await HandleItemsEdit(getItem.Data.Id);
                    //await filesHelper.HandleFilesEdit(getItem.Data.Id, 126);
                    // تحويل البيانات إلى العرض
                    var viewModel = new OpmTransactionEditVM
                    {
                        SalTransactionDto = getItem.Data,

                    };
                    await GetDDlWithDefault(viewModel);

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
        public async Task<IActionResult> Edit(OpmTransactionEditVM obj)
        {

            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
            await GetDDlWithDefault(obj, hasDefault: true, defaultText: "choose");

            if (!ModelState.IsValid)
            {

                //await GetDDlWithDefault(obj, hasDefault: true, defaultText: "choose");
                return View(obj);
            }
          

            try
            {

                var Detailes = session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll);

                if (Detailes.Where(x=>x.IsDeleted==false).Count() == 0)
                {

                    TempData.AddWarningMessage("Addrecordsfirst");
                    return View(obj);
                }

                var SalVw = new SalTransactionEditVM { SalTransactionEditDto = obj.SalTransactionDto };

                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.PeriodId == SalVw.SalTransactionEditDto.PeriodId &&
                                DateTime.TryParseExact(obj.SalTransactionDto.Date1, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    await GetDDlWithDefault(obj, hasDefault: true, defaultText: "choose");

                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                if (!string.IsNullOrEmpty(obj.SalTransactionDto.CustomerCode))
                {
                    var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == SalVw.SalTransactionEditDto.CustomerCode && s.CusTypeId == 2 && s.IsDeleted == false);
                    if (cudid.Succeeded)
                    {
                        SalVw.SalTransactionEditDto.CustomerId = cudid.Data;
                    }
                }

                SalVw.SalTransactionEditDto.RecipientName = obj.SalTransactionDto.CustomerName;
                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == SalVw.SalTransactionEditDto.EmpCode);
                if (Eid.Succeeded)
                {
                    SalVw.SalTransactionEditDto.EmpId = Eid.Data;
                }

                SalVw.DetailsList.AddRange(session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll));
                SalVw.SalTransactionEditDto.TransTypeId = 8;
                SalVw.SalTransactionEditDto.CustomerType = 2;
                SalVw.SalTransactionEditDto.DocTypeId = 101;
                SalVw.SalTransactionEditDto.StatusId = 1;
                SalVw.SalTransactionEditDto.Subtotal = Convert.ToDecimal(SalVw.SalTransactionEditDto.Total) - Convert.ToDecimal(SalVw.SalTransactionEditDto.DiscountAmount);

                var AddRes = await salServiceManager.SalTransactionService.UpdateDelInvoices(SalVw);
                if (AddRes.Succeeded)
                {
                    var invPath = Path.Join(env.WebRootPath, FilesPath.InvoiceQrPath);
                    var zacatPath = Path.Join(env.WebRootPath, FilesPath.ZacatQrPath);
                    // حذف الصورة السابقة للفاتورة
                    if (System.IO.File.Exists($"{invPath}/{AddRes.Data.Id}.jpg"))
                    {
                        System.IO.File.Delete($"{invPath}/{AddRes.Data.Id}.jpg");
                    }

                    // حذف الصورة السابقة للزكاة
                    if (System.IO.File.Exists($"{zacatPath}/{AddRes.Data.Id}.jpg"))
                    {
                        System.IO.File.Delete($"{zacatPath}/{AddRes.Data.Id}.jpg");
                    }
                    var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facility.Succeeded)
                    {
                        
                        var qrResInvoice = QRHelper.GenerateQRforInvoice(invPath, AddRes.Data.Id , facility.Data.FacilityName, facility.Data.VatNumber, AddRes.Data.Total ?? 0, AddRes.Data.DiscountAmount ?? 0, AddRes.Data.VatAmount ?? 0, AddRes.Data.Date1, AddRes.Data.Code);
                        var qrResZATAC = QRHelper.GenerateQRforZATCA(zacatPath, AddRes.Data.Id , facility.Data.FacilityName, facility.Data.VatNumber, AddRes.Data.Total ?? 0, AddRes.Data.DiscountAmount ?? 0, AddRes.Data.VatAmount ?? 0, AddRes.Data.Date1, AddRes.Data.Code);
                        if (!string.IsNullOrEmpty(qrResZATAC))
                        {
                            Console.WriteLine($"====  QR added successfully at: {qrResInvoice}");
                        }
                    }
                    var Items = new List<OPMTransactionsDetailsDto>();
                    session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll, Items);
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    await GetDDlWithDefault(obj, hasDefault: true, defaultText: "choose");
                    TempData.AddErrorMessage($"{AddRes.Status.message}");
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                await GetDDlWithDefault(obj, hasDefault: true, defaultText: "choose");
                TempData.AddErrorMessage($"{ex.Message}");
                return View(obj);
            }
        }

        #endregion "transactions_Update"

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1988, PermissionType.Delete);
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

                var ACCJournalStatus = await accServiceManager.AccJournalMasterService.GetAll(x => x.ReferenceNo == Id && x.DocTypeId == 101 && x.StatusId == 2 && x.IsDeleted == false);
                if (ACCJournalStatus != null && ACCJournalStatus.Data.Count() > 0)

                {
                    string DeleteToJournal = localization.GetSALResource("CantDeleteBecauseHasPostedToJournal");
                    TempData.AddWarningMessage(DeleteToJournal);
                    return RedirectToAction(nameof(Index));

                }
                var del = await salServiceManager.SalTransactionService.Remove(Id);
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

        #region "transactions_Detailes_Add"
        

        [HttpPost]
        public async Task<IActionResult> DeleteItem(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");

            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            items.Remove(itemToRemove);
                            session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll, items);
                            return PartialView("_AddItems");
                        }
                    }
                }

                TempData["itemsError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_AddItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_AddItems");
            }

        }

        public async Task<IActionResult> ItemsAdd(OPMTransactionsDetailsDto obj)
        {

            List<OPMTransactionsDetailsDto> results = session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll) ?? new List<OPMTransactionsDetailsDto>(); if (results == null)
            {
                results = new List<OPMTransactionsDetailsDto>();
            }

            //new
       

            try
            {

                if (!ModelState.IsValid)
                {
                    await GetDDlWithDefaultitems(obj);
                    return PartialView("_AddItems");
                }

                await GetDDlWithDefaultitems(obj);


                var items = await oPMServiceManager.OpmPayrollDService.GetAllVW(x => x.IsDeleted==false);
                if (items.Succeeded)
                {


                    if (items == null)
                    {
                        TempData["itemsError"] = "لديك بيانات فارغة في بعض حقول الموظف";
                        return PartialView("_AddItems");

                    }



                    var res = items.Data.AsQueryable();


                    if (!string.IsNullOrEmpty(obj.ContractCode))
                    {

                        res = res.Where(r => r.ContractCode != null && r.ContractCode.Equals(obj.ContractCode));

                    }


                    if (obj.LocationId > 0)
                        res = res.Where(r => r.LocationId > 0 && r.LocationId == obj.LocationId);
                    if (!string.IsNullOrEmpty(obj.MsMonth))
                    {
                        res = res.Where(r => !string.IsNullOrEmpty(r.MsMonth) && r.MsMonth.Contains(obj.MsMonth));
                    }
                    //---------------------------------------------
                    foreach (var item in res)
                    {

                        bool exist = false;
                        foreach (var session in results)
                        {
                            var ContractId = await oPMServiceManager.OpmContractService.GetOne(x => x.Id, s => s.Code == obj.ContractCode);
                            if (ContractId.Succeeded)
                            {
                                if (session.ContractId == ContractId.Data && session.MsMonth == obj.MsMonth && session.ItemId == item.ItemsId && session.LocationId==obj.LocationId)
                                {
                                    exist = true;
                                    break;
                                }

                                if (exist)
                                {
                                    await GetDDlWithDefaultitems(obj);
                                    TempData["itemsError"] = "لا يمكن تكرار البند";
                                    return PartialView("_AddItems");
                                }
                            }
                        }
                        //=============

                        //check if invoice details exist
                        //var FinYear = await accServiceManager.AccFinancialYearService.GetOne(s => s.FinYearGregorian, x => x.FinYear == session.FinYear);
                        //var chkItemExist = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(d => d.ContractId == item.ContractId && d.MsMonth == obj.MsMonth && d.ItemsId == item.ItemsId && d.IsDeleted == false && d.FinancelYear == FinYear.Data);

                        var chkItemExist = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(d => d.ContractId == item.ContractId && d.MsMonth == obj.MsMonth && d.ItemsId == item.ItemsId && d.IsDeleted==false && d.LocationId==item.LocationId);
                        if (chkItemExist.Succeeded)
                        {
                            if (chkItemExist.Data.Any())
                            {
                                await GetDDlWithDefaultitems(obj);
                                TempData["itemsError"] = "قد تمت الاضافة مسبقا";
                                return PartialView("_AddItems");
                            }
                        }

                    }
                    if (res.Count() == 0)
                    {
                        await GetDDlWithDefaultitems(obj);
                        TempData["itemsError"] = localization.GetResource1("NosearchResult");
                        return PartialView("_AddItems");
                    }
                    var x = res.GroupBy(l => new
                    {
                        l.LocationId,
                        l.JobCatagoriesId,
                        l.CatName,
                        l.CatName2,
                        l.NationalityId,
                        l.NationalityName,
                        l.NationalityName2,
                        l.MsId,
                        l.MsCode,
                        l.MsDate,
                        l.MsMonth,
                        l.MsMothTxt,
                        l.FinancelYear,
                        l.ContractId,
                        l.ContractCode,
                        l.ContractName,
                        l.ItemsId,
                       
                    })
 .Select(g => new
 {
     LocationId = g.Key.LocationId,
     Job_CatagoriesID = g.Key.JobCatagoriesId,
     NationalityID = g.Key.NationalityId,
     NationalityName = g.Key.NationalityName,
     CatName = g.Key.CatName,
     TotalNet = g.Sum(p => p.Net),
     Msid = g.Key.MsId,
     MsCode = g.Key.MsCode ?? 1,
     MsDate = g.Key.MsDate,
     MsMonth = g.Key.MsMonth,
     MsMothTxt = g.Key.MsMothTxt,
     FinancelYear = g.Key.FinancelYear,
     ContractId = g.Key.ContractId,
     ContractCode = g.Key.ContractCode,
     ContractName = g.Key.ContractName,
     Counter = g.Count(),
     CountDayWork = g.Sum(p => p.CountDayWork),
     HOverTime = g.Sum(p => p.HOverTime),
     CntAbsence = g.Sum(p => p.CntAbsence),
     ItemsId = g.Key.ItemsId,
     HOverPrice = g.Sum(p => p.HOverPrice),
     Absenceprice = g.Sum(p => p.Absenceprice),
     Salary=g.Select(p => p.Salary).FirstOrDefault(),
     OverTime=g.Sum(p => p.OverTime),

 })
 .ToList();

                    int IncreasId = results.Count + 1;
                    int AccordingTo = 1;
                    foreach (var item in x)
                    {
                        decimal? HOvertotal = Math.Round(item.HOverPrice * item.HOverTime??0, 2);
                        
                        decimal dayPrice;
                        decimal.TryParse(string.Format("{0:N2}", (item.TotalNet/item.Counter) / 30), out dayPrice);
                        decimal? VatAmount = Math.Round((item.TotalNet * obj.Vat ?? 0) / 100, 2);

                        OPMTransactionsDetailsDto result = new OPMTransactionsDetailsDto()
                        {
                            ContractId = item.ContractId,
                            JobCatagoriesId = item.Job_CatagoriesID,
                            NationalityId = item.NationalityID,
                            Total = item.TotalNet,
                            IncreasId = IncreasId,
                            NationalityName = item.NationalityName,
                            CatName = item.CatName,
                            Msid = item.Msid,
                            MsCode = item.MsCode,
                            MsDate = item.MsDate,
                            MsMonth = item.MsMonth,
                            MsMothTxt = item.MsMothTxt,
                            FinancelYear = item.FinancelYear,
                            Vat = obj.Vat,
                            VatAmount = VatAmount,
                            Net = (item.TotalNet + VatAmount),
                            ContractCode = item.ContractCode,
                            ContractName = item.ContractName,
                            Qty = item.Counter,
                            CountDayWork = item.CountDayWork,
                            DayPrice = dayPrice,
                            OverTime = item.HOverTime,
                            DaysAbsence = item.CntAbsence,
                            HOverPrice = item.HOverPrice,
                            HOvertotal = item.OverTime,
                            Absenceprice = Math.Round(item.Absenceprice??0, 2),
                            ItemsId = item.ItemsId,
                            ItemId = item.ItemsId,
                            LocationId = item.LocationId
                        };
                        results.Add(result);
                    }
                    if (results.Count() == 0)
                    {
                        await GetDDlWithDefaultitems(obj);
                        TempData["itemsError"] = localization.GetResource1("NosearchResult");
                        return PartialView("_AddItems");
                    }

                    session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.AddOPMPayroll, results);
                    return PartialView("_AddItems");
                }
            }
            catch (Exception ex)
            {
                await GetDDlWithDefaultitems(obj);
                TempData["itemsError"] = $"Exp: {ex.Message}";
            }

            // Add a return statement in case the code reaches this point without returning earlier
            return PartialView("_AddItems");
        }
        [HttpGet]
        public async Task<IActionResult> GetTotalView()
        {
            setErrors();
            try
            {
                return PartialView("_TotalView", new OpmTransactionAddVM());
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_TotalView", new OpmTransactionAddVM());
            }
        }
        #endregion "transactions_Detailes_Add"

        #region "transactions_Detailes_Edit"
        private async Task HandleItemsEdit(long Id)
        {
            int lang = session.Language;
            if (Id != 0)
            {
                var model = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(x => x.TransactionId == Id && x.IsDeleted == false);

                var Detailes = session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll);
                if (Detailes == null)
                {
                    Detailes = new List<OPMTransactionsDetailsDto>();
                }
                var No = 1;
                if (model != null)
                {
                    foreach (var obj in model.Data)
                    {
                        obj.IncreasId = No;
                        
                        var Department = await mainServiceManager.SysLookupDataService.GetOne(x => x.Code == Convert.ToInt64(obj.JobCatagoriesId) && x.CatagoriesId == 5 && x.Isdel == false);
                        if (Department.Succeeded)
                        {
                            if (lang == 1)
                            {
                                obj.CatName = Department.Data.Name;
                            }
                            else
                            {
                                obj.CatName = Department.Data.Name2;
                            }


                        }

                        var Nationality = await mainServiceManager.SysLookupDataService.GetOne(x => x.Code == obj.NationalityId && x.CatagoriesId == 40 && x.Isdel == false);
                        if (Nationality.Succeeded)
                        {
                            if (lang == 1)
                            {
                                obj.NationalityName = Nationality.Data.Name;
                            }
                            else
                            {
                                obj.NationalityName = Nationality.Data.Name2;
                            }


                        }
                        var temp = Detailes.ToList();
                        if (temp != null)
                        {
                            Detailes.Add(obj);
                            No += No;
                        }
                    }

                    session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll, Detailes);

                }
                else
                {
                }



            }
        }
        public async Task<IActionResult> DeleteItemInEdit(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove.Id == 0)
                        {
                            items.Remove(itemToRemove);

                        }
                        else
                        {
                            foreach (var item in items)
                            {
                                if (item.IncreasId == Id)
                                {
                                    item.IsDeleted = true;
                                    item.ModifiedBy = (int)session.UserId;
                                    item.ModifiedOn = DateTime.Now;
                                }
                            }
                            session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll, items);
                            return PartialView("_EditItems");
                        }
                    }
                }

                TempData["itemsError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_EditItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_EditItems");
            }

        }


        public async Task<IActionResult> ItemAddInEdit(OPMTransactionsDetailsDto obj)
        {

            
            List<OPMTransactionsDetailsDto> results = session.GetData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll) ?? new List<OPMTransactionsDetailsDto>(); if (results == null)
            {
                results = new List<OPMTransactionsDetailsDto>();
            }

            //new


            try
            {

                if (!ModelState.IsValid)
                {
                    await GetDDlWithDefaultitems(obj);
                    return PartialView("_EditItems");
                }

                await GetDDlWithDefaultitems(obj);


                var items = await oPMServiceManager.OpmPayrollDService.GetAllVW(x => x.IsDeleted == false);
                if (items.Succeeded)
                {


                    if (items == null)
                    {
                        TempData["itemsError"] = "لديك بيانات فارغة في بعض حقول الموظف";
                        return PartialView("_AddItems");

                    }



                    var res = items.Data.AsQueryable();


                    if (!string.IsNullOrEmpty(obj.ContractCode))
                    {

                        res = res.Where(r => r.ContractCode != null && r.ContractCode.Equals(obj.ContractCode));

                    }


                    if (obj.LocationId > 0)
                        res = res.Where(r => r.LocationId > 0 && r.LocationId == obj.LocationId);
                    if (!string.IsNullOrEmpty(obj.MsMonth))
                    {
                        res = res.Where(r => !string.IsNullOrEmpty(r.MsMonth) && r.MsMonth.Contains(obj.MsMonth));
                    }
                    //---------------------------------------------
                    foreach (var item in res)
                    {

                        bool exist = false;
                        foreach (var session in results.Where(x => x.IsDeleted == false))
                        {
                            var ContractId = await oPMServiceManager.OpmContractService.GetOne(x => x.Id, s => s.Code == obj.ContractCode);
                            if (ContractId.Succeeded)
                            {
                                if (session.ContractId == ContractId.Data && session.MsMonth == obj.MsMonth && session.ItemId == item.ItemsId &&session.LocationId==obj.LocationId)
                                {
                                    exist = true;
                                    break;
                                }

                                if (exist)
                                {
                                    await GetDDlWithDefaultitems(obj);
                                    TempData["itemsError"] = "لا يمكن تكرار البند";
                                    return PartialView("_EditItems");
                                }
                            }
                        }
                        //=============

                        //check if invoice details exist
                        var chkItemExist = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(d => d.ContractId == item.ContractId && d.MsMonth == obj.MsMonth && d.ItemsId == item.ItemsId && d.IsDeleted == false &&d.LocationId==item.LocationId);
                        if (chkItemExist.Succeeded)
                        {
                            if (chkItemExist.Data.Any())
                            {
                                await GetDDlWithDefaultitems(obj);
                                TempData["itemsError"] = "قد تمت الاضافة مسبقا";
                                return PartialView("_EditItems");
                            }
                        }

                    }
                    if (res.Count() == 0)
                    {
                        await GetDDlWithDefaultitems(obj);
                        TempData["itemsError"] = localization.GetResource1("NosearchResult");
                        return PartialView("_EditItems");
                    }
                    var x = res.GroupBy(l => new
                    {
                        l.LocationId,

                        l.JobCatagoriesId,
                        l.CatName,
                        l.CatName2,
                        l.NationalityId,
                        l.NationalityName,
                        l.NationalityName2,
                        l.MsId,
                        l.MsCode,
                        l.MsDate,
                        l.MsMonth,
                        l.MsMothTxt,
                        l.FinancelYear,
                        l.ContractId,
                        l.ContractCode,
                        l.ContractName,
                        l.ItemsId
                    })
 .Select(g => new
 {
     LocationId = g.Key.LocationId,
     Job_CatagoriesID = g.Key.JobCatagoriesId,
     NationalityID = g.Key.NationalityId,
     NationalityName = g.Key.NationalityName,
     CatName = g.Key.CatName,
     TotalNet = g.Sum(p => p.Net),
     //TotalWithDiscount= g.Sum(p => p.Net)-obj.DiscountAmount,
     Msid = g.Key.MsId,
     MsCode = g.Key.MsCode ?? 1,
     MsDate = g.Key.MsDate,
     MsMonth = g.Key.MsMonth,
     MsMothTxt = g.Key.MsMothTxt,
     FinancelYear = g.Key.FinancelYear,
     ContractId = g.Key.ContractId,
     ContractCode = g.Key.ContractCode,
     ContractName = g.Key.ContractName,
     Counter = g.Count(),
     CountDayWork = g.Sum(p => p.CountDayWork),
     HOverTime = g.Sum(p => p.HOverTime),
     CntAbsence = g.Sum(p => p.CntAbsence),
     ItemsId = g.Key.ItemsId,
     HOverPrice = g.Sum(p => p.HOverPrice),
     Absenceprice = g.Sum(p => p.Absenceprice),
     OverTime = g.Sum(p => p.OverTime),

 })
 .ToList();

                    int IncreasId = results.Count + 1;
                    int AccordingTo = 1;
                    foreach (var item in x)
                    {
                        decimal? HOvertotal = Math.Round(item.HOverPrice * item.HOverTime ?? 0, 2);




                        decimal dayPrice;
                        decimal.TryParse(string.Format("{0:N2}", (item.TotalNet / item.Counter) / 30), out dayPrice);
                        decimal? VatAmount = Math.Round((item.TotalNet * obj.Vat ?? 0) / 100, 2);

                        OPMTransactionsDetailsDto result = new OPMTransactionsDetailsDto()
                        {
                            ContractId = item.ContractId,
                            JobCatagoriesId = item.Job_CatagoriesID,
                            NationalityId = item.NationalityID,
                            Total = item.TotalNet,
                            IncreasId = IncreasId,
                            NationalityName = item.NationalityName,
                            CatName = item.CatName,
                            Msid = item.Msid,
                            MsCode = item.MsCode,
                            MsDate = item.MsDate,
                            MsMonth = item.MsMonth,
                            MsMothTxt = item.MsMothTxt,
                            FinancelYear = item.FinancelYear,
                            Vat = obj.Vat,
                            VatAmount = VatAmount,
                            Net = (item.TotalNet + VatAmount),
                            ContractCode = item.ContractCode,
                            ContractName = item.ContractName,
                            Qty = item.Counter,
                            CountDayWork = item.CountDayWork,
                            DayPrice = dayPrice,
                            OverTime = item.HOverTime,
                            HOvertotal = item.OverTime,
                            DaysAbsence = item.CntAbsence,
                            HOverPrice = item.HOverPrice,
                            Absenceprice = Math.Round(item.Absenceprice ?? 0, 2),
                            ItemsId = item.ItemsId,
                            ItemId = item.ItemsId,
                            LocationId = item.LocationId
                        };
                        results.Add(result);
                    }
                    if (results.Count() == 0)
                    {
                        await GetDDlWithDefaultitems(obj);
                        TempData["itemsError"] = localization.GetResource1("NosearchResult");
                        return PartialView("_EditItems");
                    }


                    session.AddData<List<OPMTransactionsDetailsDto>>(SessionKeys.EditOPMPayroll, results);

                    return PartialView("_EditItems");
                }
            }
            catch (Exception ex)
            {
                await GetDDlWithDefaultitems(obj);
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_EditItems");
            }

            // Add a return statement in case the code reaches this point without returning earlier
            return PartialView("_EditItems");
        }

     



        [HttpGet]
        public async Task<IActionResult> GetTotalViewInEdit()
        {
            setErrors();

            try
            {
                return PartialView("_EditTotalView", new OpmTransactionEditVM());
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_EditTotalView", new OpmTransactionEditVM());
            }
        }

        #endregion "transactions_Detailes_Edit"
        #region "transactions_Excel"

        [HttpPost]
        public async Task<IActionResult> ExportExcel(SalTransactionDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());
            int lang = session.Language;

            try
            {
                var res = await Filter(filter, 8);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // Starting row for data

                            // Add title to the file
                            string title = localization.GetSALResource("SalesInvoice");
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetSALResource("InvoiceNo"),
                        localization.GetSALResource("InvoiceDate"),
                        localization.GetSALResource("InvoiceType"),
                        localization.GetSALResource("DueDate"),
                        localization.GetSALResource("Customer"),
                        localization.GetSALResource("InvoiceValue"),
                          localization.GetSALResource("TTax"),
                          localization.GetSALResource("Discount"),
                           localization.GetCommonResource("total"),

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

                            decimal SumTotal = 0;
                            decimal SumDiscountAmount = 0;
                            decimal SumVatAmount = 0;
                            decimal SumSubtotal = 0;

                            // Loop through data and insert rows
                            foreach (var item in res)
                            {
                                worksheet.Cells[row, 1].Value = item.Code;
                                worksheet.Cells[row, 2].Value = item.Date1;
                                if (lang == 1)
                                {
                                    worksheet.Cells[row, 3].Value = item.PaymentTerms;
                                }
                                else
                                {
                                    worksheet.Cells[row, 3].Value = item.PaymentTerms2;
                                }

                                worksheet.Cells[row, 4].Value = item.DueDate;
                                if (lang == 1)
                                {
                                    worksheet.Cells[row, 5].Value = item.CustomerName;
                                }
                                else
                                {
                                    worksheet.Cells[row, 5].Value = item.CustomerName2;
                                }

                                //worksheet.Cells[row, 6].Value = string.Format("{0:N2}", item.Total);
                                worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0.00";
                                worksheet.Cells[row, 6].Value = item.Total;
                                worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0.00";
                                worksheet.Cells[row,7 ].Value = item.VatAmount;
                                worksheet.Cells[row, 8].Style.Numberformat.Format = "#,##0.00";
                                worksheet.Cells[row, 8].Value = item.DiscountAmount;

                                worksheet.Cells[row, 9].Style.Numberformat.Format = "#,##0.00";
                                worksheet.Cells[row, 9].Value = item.Subtotal;
                              

                                row++;

                                // Calculate totals
                                SumTotal += item.Total ?? 0;
                                SumVatAmount += item.VatAmount ?? 0;
                                SumDiscountAmount += item.DiscountAmount ?? 0;
                                SumSubtotal += item.Subtotal ?? 0;
                            }

                            // Calculate balance


                            // Insert the totals row
                            worksheet.Cells[row, 5].Value = "Total";
                            worksheet.Cells[row, 6].Value = string.Format("{0:N2}", SumTotal);
                            worksheet.Cells[row, 7].Value = string.Format("{0:N2}", SumVatAmount);
                            worksheet.Cells[row, 8].Value = string.Format("{0:N2}", SumDiscountAmount);
                            worksheet.Cells[row, 9].Value = string.Format("{0:N2}", SumSubtotal);

                            // Merge the cells for the totals row
                            worksheet.Cells[row, 1, row, 3].Merge = true;

                            // Format the totals row
                            var totalsRange = worksheet.Cells[row, 1, row, 6];
                            totalsRange.Style.Font.Bold = true;
                            totalsRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            totalsRange.Style.Fill.BackgroundColor.SetColor(Color.LightYellow);

                            row++;

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;

                            var fileName = $"OpmInvoices-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);
                        }
                }

                return View("Index", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }

        #endregion "transactions_Excel"


        #region=========== Save Invoice Attachment========

        public async Task<bool> SaveInvoiceAttachment(string EmpCode,long Id)
        {
            var report = await GetHrAttendanceReport(EmpCode);

            var res = report.AsQueryable();

            int lang = session.Language;
            int TrngTotal = 0;
            int AddTimeTotal = 0;
            int DelayTotal = 0;
            int TaskTotal = 0;
            int LeaveEarlyTotal = 0;
            int PermissionTotal = 0;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                int row = 1; // Starting row for data

                // Add title to the file
                string title = localization.GetSALResource("SalesInvoice");
                worksheet.Cells[row, 1].Value = title;
                worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                worksheet.Cells[row, 1].Style.Font.Bold = true;
                worksheet.Cells[row, 1].Style.Font.Size = 14;
                worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                row++;

                // Insert table headers
                var headers = new List<string>
                    {
                        localization.GetCommonResource("day"),
                        localization.GetCommonResource("Tdate"),
                        localization.GetCommonResource("branch"),
                        localization.GetHrResource("DeptSec"),
                        localization.GetHrResource("LocationProject"),
                        localization.GetHrResource("EmpNo"),
                        localization.GetHrResource("EmpName"),
                        localization.GetHrResource("Shift"),
                        localization.GetHrResource("DefaultEntryTime"),
                        localization.GetHrResource("EntryTime"),
                        localization.GetHrResource("DefaultExitTime"),
                        localization.GetHrResource("ExitTime"),
                        localization.GetHrResource("late"),
                        localization.GetHrResource("EarlyLeave"),
                        localization.GetHrResource("PermissionHours"),
                        localization.GetHrResource("TasksHours"),
                        localization.GetHrResource("TrainingHours"),
                        localization.GetHrResource("CompensationHours"),
                        localization.GetCommonResource("total"),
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

                // Loop through data and insert rows
                foreach (var item in res)
                {
                    TrngTotal += (item.Dto.Trng ?? 0);
                    AddTimeTotal += (item.Dto.addTime ?? 0);
                    DelayTotal += (item.Dto.Delay ?? 0);
                    TaskTotal += (item.Dto.Task ?? 0);
                    LeaveEarlyTotal += (item.Dto.LeaveEarly ?? 0);
                    PermissionTotal += (item.Dto.Permission ?? 0);

                    if (lang == 1)
                        worksheet.Cells[row, 1].Value = item.Dto.Day_Name;
                    else
                        worksheet.Cells[row, 1].Value = item.Dto.Day_Name2;

                    worksheet.Cells[row, 2].Value = item.Dto.Day_Date_Gregorian;
                    if (lang == 1)
                    {
                        worksheet.Cells[row, 3].Value = item.Dto.BRA_NAME;
                    }
                    else
                    {
                        worksheet.Cells[row, 3].Value = item.Dto.BRA_NAME2;
                    }

                    if (lang == 1)
                        worksheet.Cells[row, 4].Value = item.Dto.Dep_Name;
                    else
                        worksheet.Cells[row, 4].Value = item.Dto.Dep_name2;

                    if (lang == 1)
                    {
                        worksheet.Cells[row, 5].Value = item.Dto.Location_Name;
                    }
                    else
                    {
                        worksheet.Cells[row, 5].Value = item.Dto.Location_Name2;
                    }

                    worksheet.Cells[row, 6].Value = item.Dto.Emp_Code;

                    if (lang == 1)
                        worksheet.Cells[row, 7].Value = item.Dto.Emp_name;
                    else
                        worksheet.Cells[row, 7].Value = item.Dto.Emp_name;

                    worksheet.Cells[row, 8].Value = item.Dto.TimeTable_Name;
                    worksheet.Cells[row, 9].Value = string.Format("{0:HH:mm}", item.Dto.Def_Time_In);
                    worksheet.Cells[row, 10].Value = string.Format("{0:HH:mm}", item.Dto.Time_In);
                    worksheet.Cells[row, 11].Value = string.Format("{0:HH:mm}", item.Dto.Def_Time_Out);
                    worksheet.Cells[row, 12].Value = string.Format("{0:HH:mm}", item.Dto.Time_Out);
                    worksheet.Cells[row, 13].Value = item.DelayH_M;
                    worksheet.Cells[row, 14].Value = item.LeaveEarlyH_M;
                    worksheet.Cells[row, 15].Value = string.Format("{0:N2}", item.PermissionH_M);
                    worksheet.Cells[row, 16].Value = string.Format("{0:N2}", item.TaskH_M);
                    worksheet.Cells[row, 17].Value = string.Format("{0:N2}", item.Dto.Trng);//training hours
                    worksheet.Cells[row, 18].Value = item.AddTimeH_M;
                    worksheet.Cells[row, 19].Value = "";//total

                    row++;
                }

                //calculate totals

                string hourAlias = localization.GetHrResource("Hour");
                string minuteAlias = localization.GetHrResource("Minute");

                //DelayTotal total
                int hourD = DelayTotal / 60;
                int minuteD = DelayTotal - (hourD * 60);
                worksheet.Cells[row, 13].Value = hourD.ToString() + hourAlias + minuteD.ToString() + minuteAlias;

                //LeaveEarly total
                int hourL = LeaveEarlyTotal / 60;
                int minuteL = LeaveEarlyTotal - (hourL * 60);
                worksheet.Cells[row, 14].Value = hourL.ToString() + hourAlias + minuteL.ToString() + minuteAlias;

                //Permission total
                int hourP = PermissionTotal / 60;
                int minuteP = PermissionTotal - (hourP * 60);
                worksheet.Cells[row, 15].Value = hourP.ToString() + hourAlias + minuteP.ToString() + minuteAlias;

                //Permission total
                int hourTask = TaskTotal / 60;
                int minuteTask = TaskTotal - (hourTask * 60);
                worksheet.Cells[row, 16].Value = hourTask.ToString() + hourAlias + minuteTask.ToString() + minuteAlias;

                //TrngTotal total
                int hourT = TrngTotal / 60;
                int minuteT = TrngTotal - (hourT * 60);
                worksheet.Cells[row, 17].Value = hourT.ToString() + hourAlias + minuteT.ToString() + minuteAlias;

                //AddTimeTotal total
                int hourA = AddTimeTotal / 60;
                int minuteA = AddTimeTotal - (hourA * 60);
                worksheet.Cells[row, 18].Value = hourA.ToString() + hourAlias + minuteA.ToString() + minuteAlias;

                // Merge the cells for the totals row
                worksheet.Cells[row, 1, row, 11].Merge = true;

                var totalsRange = worksheet.Cells[row, 1, row, 18];
                totalsRange.Style.Font.Bold = true;
                totalsRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                totalsRange.Style.Fill.BackgroundColor.SetColor(Color.LightYellow);

                row++;

                // Auto-fit column widths
                worksheet.Cells.AutoFitColumns();

                // Save the file
                var stream = new MemoryStream(package.GetAsByteArray());
                stream.Position = 0;

                var fileName = $"OpmInvoices-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileStreamResult = File(stream, contentType, fileName);

                var memoryStream = new MemoryStream();
                await fileStreamResult.FileStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;
                string ext = "xlsx";
                // Create a new FormFile, then save file
                var formFile = new FormFile(memoryStream, 0, memoryStream.Length, null, fileStreamResult.FileDownloadName);
                var url = await filesHelper.SaveFile(formFile);
                //take url of file to save it in database
                var addFile = await filesHelper.SaveFiles2(Id, 126, 0, url,session.UserId,ext);

                return addFile;
            }
        }

        public async Task<List<HrAttendanceReportVM>> GetHrAttendanceReport(string EmpCodes)
        {
            List<HrAttendanceReportVM> vm = new List<HrAttendanceReportVM>();

            var empCodesArray = EmpCodes.Split(',');
            foreach (var empCode in empCodesArray)
            {
                if (string.IsNullOrEmpty(empCode))
                    continue;

                var report = await hrServiceManager.HrEmployeeService.GetHrAttendanceReport(empCode, 0, 0, 0, 0, 0, 0, 0);

                if (report.Succeeded)
                {
                    foreach (var item in report.Data)
                    {
                        HrAttendanceReportVM innerItem = new HrAttendanceReportVM();

                        innerItem.Dto = item;

                        if (item.Trng > 0)
                        {
                            int hours = item.Trng / 60 ?? 0;
                            int minutes = item.Trng - (hours * 60) ?? 0;
                            innerItem.TrngH_M = (hours.ToString() + " : " + minutes.ToString()).ToString(CultureInfo.InvariantCulture);
                        }
                        if (item.addTime > 0)
                        {
                            int hours = item.addTime / 60 ?? 0;
                            int minutes = item.addTime - (hours * 60) ?? 0;
                            innerItem.AddTimeH_M = hours.ToString() + " : " + minutes.ToString();
                        }
                        if (item.Delay > 0)
                        {
                            int hours = item.Delay / 60 ?? 0;
                            int minutes = item.Delay - (hours * 60) ?? 0;
                            innerItem.DelayH_M = hours.ToString() + " : " + minutes.ToString();
                        }
                        else item.Delay = 0;
                        if (item.Task > 0)
                        {
                            int hours = item.Task / 60 ?? 0;
                            int minutes = item.Task - (hours * 60) ?? 0;
                            innerItem.TaskH_M = hours.ToString() + " : " + minutes.ToString();
                        }
                        if (item.LeaveEarly > 0)
                        {
                            int hours = item.LeaveEarly / 60 ?? 0;
                            int minutes = item.LeaveEarly - (hours * 60) ?? 0;
                            innerItem.LeaveEarlyH_M = (hours.ToString() + " : " + minutes.ToString()).ToString(CultureInfo.InvariantCulture);
                        }
                        if (item.Permission > 0)
                        {
                            int hours = item.Permission / 60 ?? 0;
                            int minutes = item.Permission - (hours * 60) ?? 0;
                            innerItem.PermissionH_M = (hours.ToString() + " : " + minutes.ToString()).ToString(CultureInfo.InvariantCulture);
                        }

                        vm.Add(innerItem);
                    }

                }
            }

            return vm;
        }

        #endregion

        #region==========Print==
        public async Task<IActionResult> Print(SalTransactionDto filter)
        {
            var chk = await permission.HasPermission(1988, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());

            await GetDDlWithDefault(filter, true, "all");

            try
            {
                //get facility data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;

                    model.FacilityName = facilityData.FacilityName ?? "";
                    model.FacilityName2 = facilityData.FacilityName2 ?? "";
                    string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
                    model.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
                    model.FacilityMobile = facilityData.FacilityMobile ?? "";
                    model.FacilityLogoPrint = facilityData.LogoPrint ?? "";
                    model.UserName = session.GetData<SysUser>("user").UserFullname ?? "";
               
                    var res = await Filter(filter, 8);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("Print", model);
                }
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");

                }
               
                return View("Print", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Print", model);
            }
        }

        public async Task<ActionResult> PrintInvoice(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1988, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Add");
                }
                long InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Add");
                }

                //get invoice data
                string MonthName = "";
                var invoice = await salServiceManager.SalTransactionService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
                    if (invoiceDetails.Succeeded && invoiceDetails.Data.Any())
                    {
                        var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                        if (facilityt.Succeeded && facilityt.Data != null)
                        {
                            var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.Id == invoice.Data.CustomerId && c.IsDeleted == false);
                            if (customer.Succeeded && customer.Data != null)
                            {
                                decimal? TotalWithoutVat = 0;
                                decimal? TotalVat = 0;
                                decimal? TotalWithVat = 0;

                                var visitedMsMonths = new HashSet<int>(); // مجموعة لتخزين الأرقام المكررة

                                foreach (var item in invoiceDetails.Data)
                                {
                                    var msMonth = int.Parse(item.MsMonth);

                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    TotalWithVat += item.Net;

                                    var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    item.CatName = jobName.Data;

                                    if (!visitedMsMonths.Contains(msMonth))
                                    {
                                        visitedMsMonths.Add(msMonth);
                                        // قم بعرض الرقم هنا
                                        Console.WriteLine(msMonth);



                                        var itemsMonth = await hrServiceManager.InvestMonthService.GetAll(l => l.MonthId == int.Parse(item.MsMonth));
                                        if (itemsMonth.Succeeded)
                                        {
                                            var invoiceMonth = itemsMonth.Data.DistinctBy(e => e.MonthId).AsQueryable();

                                            foreach (var Month in invoiceMonth)
                                            {
                                                if (!string.IsNullOrEmpty(MonthName))
                                                {
                                                    MonthName += " - " + Month.MonthName;
                                                }
                                                else
                                                {
                                                    MonthName += Month.MonthName;
                                                }
                                            }
                                        }
                                    }
                                }
                                string EmpCode = "";
                                var userdata = await mainServiceManager.SysUserService.GetOneVW(c => c.UserId == session.UserId);
                                if (userdata.Succeeded)
                                {
                                    EmpCode = userdata.Data.EmpCode;
                                }
                                var url = await configurationHelper.GetValue(266);
                                PrintInvoiceVM obj = new PrintInvoiceVM()
                                {
                                    FacilityLogo = url + "/images/" + facilityt.Data.LogoPrint,

                                    QrCode= Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),
                                    Note=invoice.Data.Notes,
                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DueDate = invoice.Data.DueDate,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    CustomerAddress = customer.Data.Address,
                                    //CustomerAddress = customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    //CustomerProject=customer.Data.

                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = EmpCode,

                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = (TotalWithVat) - (invoice.Data.DiscountAmount),
                                    InvoiceDetails = invoiceDetails.Data.ToList(),
                                    DiscountAmount = invoice.Data.DiscountAmount,
                                    TotalDiscounted = TotalWithoutVat - invoice.Data.DiscountAmount,

                                };

                                var invoiceLocations = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(l => l.IsDeleted == false && l.TransactionId == invoice.Data.Id);

                                if (invoiceLocations.Succeeded)
                                {
                                    var qoutLocations = invoiceLocations.Data.DistinctBy(e => e.LocationId).AsQueryable();
                                    var visitedLocations = new HashSet<long?>(); // تغيير النوع إلى long?

                                    foreach (var location in qoutLocations)
                                    {
                                        if (location.LocationId != null && !visitedLocations.Contains(location.LocationId.Value))
                                        {
                                            visitedLocations.Add(location.LocationId.Value);
                                            var locationName = await mainServiceManager.SysDepartmentService.GetOne(d => d.Name, d => d.Id == location.LocationId.Value);

                                            if (locationName.Succeeded && locationName.Data != null)
                                            {
                                                if (!string.IsNullOrEmpty(obj.CustomerProject))
                                                {
                                                    obj.CustomerProject += " - " + locationName.Data;
                                                }
                                                else
                                                {
                                                    obj.CustomerProject += locationName.Data;
                                                }
                                            }
                                        }
                                    }
                                }
                                obj.MonthName = MonthName;

                                return View(obj);
                            }
                            else
                            {
                                TempData.AddErrorMessage($"{customer.Status.message}");
                                return RedirectToAction("Add");
                            }
                        }
                        else
                        {
                            TempData.AddErrorMessage($"{facilityt.Status.message}");
                            return RedirectToAction("Add");
                        }
                    }
                    else
                    {
                        TempData.AddErrorMessage($"{invoiceDetails.Status.message}");
                        return RedirectToAction("Add");
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{invoice.Status.message}");
                    return RedirectToAction("Add");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Add");
            }
        }

        public async Task<ActionResult> PrintEditInvoice(string encId)
        {
            long InvoiceId = 0;
            try
            {
                var chk = await permission.HasPermission(1988, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Index");
                }
                 InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Index");
                }

                //get invoice data
                string MonthName = "";
                string CustomerProject = "";
                var invoice = await salServiceManager.SalTransactionService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
                    if (invoiceDetails.Succeeded && invoiceDetails.Data.Any())
                    {
                        var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                        if (facilityt.Succeeded && facilityt.Data != null)
                        {
                            var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.Id == invoice.Data.CustomerId && c.IsDeleted == false);
                            if (customer.Succeeded && customer.Data != null)
                            {
                                decimal? TotalWithoutVat = 0;
                                decimal? TotalVat = 0;
                                decimal? TotalWithVat = 0;

                                var visitedMsMonths = new HashSet<int>(); // مجموعة لتخزين الأرقام المكررة

                                foreach (var item in invoiceDetails.Data)
                                {
                                    var msMonth = int.Parse(item.MsMonth);

                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    TotalWithVat += item.Net;

                                    var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    item.CatName = jobName.Data;

                                    if (!visitedMsMonths.Contains(msMonth))
                                    {
                                        visitedMsMonths.Add(msMonth);
                                        // قم بعرض الرقم هنا
                                        Console.WriteLine(msMonth);

                                       

                                        var itemsMonth = await hrServiceManager.InvestMonthService.GetAll(l => l.MonthId == int.Parse(item.MsMonth));
                                        if (itemsMonth.Succeeded)
                                        {
                                            var invoiceMonth = itemsMonth.Data.DistinctBy(e => e.MonthId).AsQueryable();

                                            foreach (var Month in invoiceMonth)
                                            {
                                                if (!string.IsNullOrEmpty(MonthName))
                                                {
                                                    MonthName += " - " + Month.MonthName;
                                                }
                                                else
                                                {
                                                    MonthName += Month.MonthName;
                                                }
                                            }
                                        }
                                    }
                                }
                                
                                string EmpCode = "";
                                var userdata = await mainServiceManager.SysUserService.GetOneVW(c => c.UserId == session.UserId);
                                if (userdata.Succeeded)
                                {
                                    EmpCode = userdata.Data.EmpCode;
                                }
                                var url = await configurationHelper.GetValue(266);
                                PrintInvoiceVM obj = new PrintInvoiceVM()
                                {
                                    FacilityLogo = url + "/images/" + facilityt.Data.LogoPrint,
                                    Note = invoice.Data.Notes,
                                    QrCode = Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),

                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DueDate = invoice.Data.DueDate,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    CustomerAddress = customer.Data.Address,
                                    //CustomerAddress = customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    //CustomerProject=customer.Data.

                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = EmpCode,

                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = (TotalWithVat )-(invoice.Data.DiscountAmount),

                                    InvoiceDetails = invoiceDetails.Data.ToList(),
                                    DiscountAmount= invoice.Data.DiscountAmount,
                                    TotalDiscounted= TotalWithoutVat- invoice.Data.DiscountAmount,
                                };


                                var invoiceLocations = await oPMServiceManager.OpmTransactionsDetailsService.GetAll(l => l.IsDeleted == false && l.TransactionId == invoice.Data.Id);

                                if (invoiceLocations.Succeeded)
                                {
                                    var qoutLocations = invoiceLocations.Data.DistinctBy(e => e.LocationId).AsQueryable();
                                    var visitedLocations = new HashSet<long?>(); // تغيير النوع إلى long?

                                    foreach (var location in qoutLocations)
                                    {
                                        if (location.LocationId != null && !visitedLocations.Contains(location.LocationId.Value))
                                        {
                                            visitedLocations.Add(location.LocationId.Value);
                                            var locationName = await mainServiceManager.SysDepartmentService.GetOne(d => d.Name, d => d.Id == location.LocationId.Value);

                                            if (locationName.Succeeded && locationName.Data != null)
                                            {
                                                if (!string.IsNullOrEmpty(obj.CustomerProject))
                                                {
                                                    obj.CustomerProject += " - " + locationName.Data;
                                                }
                                                else
                                                {
                                                    obj.CustomerProject += locationName.Data;
                                                }
                                            }
                                        }
                                    }
                                }
                                obj.MonthName = MonthName;
                                return View(obj);
                            }
                            else
                            {
                                TempData.AddErrorMessage($"{customer.Status.message}");
                                return RedirectToAction("Edit", new { encId = encId });
                            }
                        }
                        else
                        {
                            TempData.AddErrorMessage($"{facilityt.Status.message}");
                            return RedirectToAction("Edit", new { encId = encId });
                        }
                    }
                    else
                    {
                        TempData.AddErrorMessage($"{invoiceDetails.Status.message}");
                        return RedirectToAction("Edit", new { encId = encId });
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{invoice.Status.message}");
                    return RedirectToAction("Edit", new { encId = encId });
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Edit", new { encId = encId });
            }
        }

        public async Task<ActionResult> printjournalentryAdd(string encId)
        {
            long InvoiceId = 0;
            try
            {
                var chk = await permission.HasPermission(1988, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Add");
                }
                InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Add");
                }

                //get invoice data

                var JID = await accServiceManager.AccJournalMasterService.GetOneVW(s => s.ReferenceNo == InvoiceId && s.DocTypeId == 101 && s.FlagDelete == false);
                var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facilityt.Succeeded && facilityt.Data != null)
                {

                    var invoice = await accServiceManager.AccJournalMasterExportVwService.GetAll(i => i.JId == JID.Data.JId && i.FlagDelete == false);

                    if (invoice.Succeeded && invoice.Data != null)
                    {
                        var AccJournalSignature = await accServiceManager.AccJournalSignatureVwService.GetOne(x => x.FacilityId == session.FacilityId);
                        PrintAccJournalMasterVM obj = new PrintAccJournalMasterVM()
                        {
                            FinYearName = JID.Data.FinYearGregorian,
                            Description = JID.Data.JDescription,
                            JCode = JID.Data.JCode,
                            BraName = JID.Data.BraName,
                            BraName2 = JID.Data.BraName2,
                            JDateGregorian = JID.Data.JDateGregorian,
                            ReferenceCode = JID.Data.ReferenceCode,
                            StatusId = JID.Data.StatusId,
                            DocTypeId = JID.Data.DocTypeId,
                            DocTypeName = JID.Data.DocTypeName,
                            DocTypeName2 = JID.Data.DocTypeName,
                            ReferenceNo = JID.Data.ReferenceNo,
                            FacilityLogo = facilityt.Data.LogoPrint,
                            FacilityName = facilityt.Data.FacilityName,
                            FacilityName2 = facilityt.Data.FacilityName2,
                            UserFullname = JID.Data.UserFullname,
                            ChequNo = Convert.ToInt32(JID.Data.ChequNo),

                            Details = invoice.Data.ToList(),
                            AccJournalSignatureVw = AccJournalSignature.Data,
                        };
                        return View(obj);

                    }
                    else
                    {
                        //TempData.AddErrorMessage($"{invoice.Status.message}");
                        return RedirectToAction("Add");
                    }

                }
                return RedirectToAction("Add");

            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Add");
            }
        }

        public async Task<ActionResult> printjournalentry(string encId)
        {
            long InvoiceId = 0;
            try
            {
                var chk = await permission.HasPermission(1988, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Index");
                }
                InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Index");
                }

                //get invoice data

                var JID = await accServiceManager.AccJournalMasterService.GetOneVW(s => s.ReferenceNo == InvoiceId && s.DocTypeId == 101 &&s.FlagDelete==false);
                var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facilityt.Succeeded && facilityt.Data != null)
                {

                    var invoice = await accServiceManager.AccJournalMasterExportVwService.GetAll(i => i.JId == JID.Data.JId && i.FlagDelete == false);
                    if (invoice.Succeeded && invoice.Data != null)
                    {
                        var AccJournalSignature= await accServiceManager.AccJournalSignatureVwService.GetOne(x=>x.FacilityId==session.FacilityId);
                        PrintAccJournalMasterVM obj = new PrintAccJournalMasterVM()
                        {
                            FinYearName = JID.Data.FinYearGregorian,
                            Description=JID.Data.JDescription,
                            JCode = JID.Data.JCode,
                            BraName= JID.Data.BraName,
                            BraName2 = JID.Data.BraName2,
                            JDateGregorian = JID.Data.JDateGregorian,
                            ReferenceCode = JID.Data.ReferenceCode,
                            StatusId= JID.Data.StatusId,
                            DocTypeId = JID.Data.DocTypeId,
                            DocTypeName = JID.Data.DocTypeName,
                            DocTypeName2 = JID.Data.DocTypeName,
                            ReferenceNo=JID.Data.ReferenceNo,
                            FacilityLogo = facilityt.Data.LogoPrint,
                            FacilityName = facilityt.Data.FacilityName,
                            FacilityName2 = facilityt.Data.FacilityName2,
                            UserFullname=JID.Data.UserFullname,
                            ChequNo = Convert.ToInt32(JID.Data.ChequNo),

                            Details = invoice.Data.ToList(),
                            AccJournalSignatureVw= AccJournalSignature.Data,
                        };
                        return View(obj);

                    }
                    else
                    {
                        //TempData.AddErrorMessage($"{invoice.Status.message}");
                        return RedirectToAction("Edit", new { encId = encId });
                    }

                }
                return RedirectToAction("Edit", new { encId = encId });

            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Edit", new { encId = encId });
            }
        }
        #endregion

        #region==========ReportDetaile==
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultReport(OPMTransactionsDetailsDto filter, bool hasDefault = true, string defaultText = "all")
        {
            //using in index
            if (filter == null)
            {
                return await GetDDl();
            }
            int lang = session.Language;
            var ddlvm = new DDLViewModel();

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), selectedValue: filter.BranchId ?? 0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<IActionResult> ReportDInvoices(OPMTransactionsDetailsDto filter)
        {
            var chk = await permission.HasPermission(2038, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OPMTransactionsDetailsDto, OPMTransactionsDetailsVw>(filter, new List<OPMTransactionsDetailsVw>());

            await GetDDlWithDefaultReport(filter, true, "all");

            try
            {
                var res = await ReportDFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("ReportDInvoices", model);
                }
                model.ListModel = res.ToList();
                if (!model.ListModel.Any())
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                return View("ReportDInvoices", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("ReportDInvoices", model);
            }
        }

        [NonAction]
        public async Task<IQueryable<OPMTransactionsDetailsVw>?> ReportDFilter(OPMTransactionsDetailsDto filter)
        {
            try
            {
                var items = await oPMServiceManager.OpmTransactionsDetailsService.GetAllVW(a => a.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    if (filter == null)
                    {
                        return res;
                    }
                    if (!string.IsNullOrEmpty(filter.Code))
                    {
                        res = res.Where(s => s.Code != null && s.Code.Contains(filter.Code));
                    }
                    if (!string.IsNullOrEmpty(filter.ContractCodeS))
                        res = res.Where(e => e.ContractCode != null && e.ContractCode.Equals(filter.ContractCodeS));

                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(s => s.BranchId != null && s.BranchId.Equals(filter.BranchId));
                    }

                    if (!string.IsNullOrEmpty(filter.FromDate))
                    {
                        res = res.Where(s => s.Date1 != null && (DateTime.ParseExact(s.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= DateTime.ParseExact(filter.FromDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }
                    if (!string.IsNullOrEmpty(filter.ToDate))
                    {
                        res = res.Where(s => s.Date1 != null && (DateTime.ParseExact(s.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= DateTime.ParseExact(filter.ToDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }

                    if (!string.IsNullOrEmpty(filter.EmpCode))
                    {
                        res = res.Where(s => s.EmpCode != null && s.EmpCode.Equals(filter.EmpCode));
                    }
                    if (!string.IsNullOrEmpty(filter.CustomerCode))
                    {
                        res = res.Where(s => s.CustomerCode != null && s.CustomerCode.Equals(filter.CustomerCode));
                    }
                    if (!string.IsNullOrEmpty(filter.CustomerName))
                    {
                        res = res.Where(s => s.CustomerName != null && s.CustomerName.Contains(filter.CustomerName));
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

        #region "transactions_Excel"
        public async Task<IActionResult> PrintDInvoices(OPMTransactionsDetailsDto filter)
        {
            var chk = await permission.HasPermission(2038, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OPMTransactionsDetailsDto, OPMTransactionsDetailsVw>(filter, new List<OPMTransactionsDetailsVw>());

            await GetDDlWithDefaultReport(filter, true, "all");

            try
            {
                //get facility data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;

                    model.FacilityName = facilityData.FacilityName ?? "";
                    model.FacilityName2 = facilityData.FacilityName2 ?? "";
                    string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
                    model.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
                    model.FacilityMobile = facilityData.FacilityMobile ?? "";
                    model.FacilityLogoPrint = facilityData.LogoPrint ?? "";
                    model.UserName = session.GetData<SysUser>("user").UserFullname ?? "";
                    var res = await ReportDFilter(filter);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                        return View("PrintDInvoices", model);
                    }
                }
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                }

                return View("PrintDInvoices", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("PrintDInvoices", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExportExcelReportD(OPMTransactionsDetailsDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<OPMTransactionsDetailsDto, OPMTransactionsDetailsVw>(filter, new List<OPMTransactionsDetailsVw>());
            int lang = session.Language;
            try
            {
                var res = await ReportDFilter(filter);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // Starting row for data

                            // Add title to the file
                            string title = localization.GetSALResource("DetailedInvoicesReport");
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 16].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                        //localization.GetSALResource("InvoiceNo"),
                        //localization.GetSALResource("InvoiceDate"),
                        localization.GetSALResource("Customer"),
                        localization.GetPMResource("ContractNo"),
                        localization.GetHrResource("JobName"),
                        localization.GetHrResource("Nationality"),
                          localization.GetCoreResource("Counter"),
                          localization.GetCoreResource("CountDayWork"),
                           localization.GetCoreResource("DayPrice"),
                            localization.GetCommonResource("total"),
                            localization.GetHrResource("Overtime"),
                             localization.GetCoreResource("WatchPrice"),
                              localization.GetCoreResource("Overtimetotal"),
                               localization.GetCoreResource("DaysAbsence"),
                                 localization.GetCoreResource("Absenceprice"),
                                  localization.GetSALResource("VatRate"),
                                    localization.GetSALResource("VatAmount"),
                                      localization.GetSALResource("Net"),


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
                            decimal sumQty = 0;
                            decimal sumCountDayWork = 0;
                            decimal sumDayPrice = 0;
                            decimal sumOverTime = 0;
                            decimal sumHOverPrice = 0;
                            decimal sumHOvertotal = 0;
                            decimal sumDaysAbsence = 0;
                            decimal sumAbsenceprice = 0;
                            decimal sumVat = 0;
                            decimal sumVatAmount = 0;
                            decimal sumNet = 0;

                            decimal SumTotal = 0;
                            decimal SumDiscountAmount = 0;
                            decimal SumVatAmount = 0;
                            decimal SumSubtotal = 0;

                            // Loop through data and insert rows
                            foreach (var item in res)
                            {
                               
                                if (lang == 1)
                                {
                                    worksheet.Cells[row, 1].Value = item.CustomerName;
                                    worksheet.Cells[row, 2].Value = item.ContractCode;
                                    worksheet.Cells[row, 3].Value = item.CatName;
                                    worksheet.Cells[row, 4].Value = item.NationalityName;
                                }
                                else
                                {
                                    worksheet.Cells[row, 1].Value = item.CustomerName2;
                                    worksheet.Cells[row, 2].Value = item.ContractCode;
                                    worksheet.Cells[row, 3].Value = item.CatName2;
                                    worksheet.Cells[row, 4].Value = item.NationalityName2;
                                }


                                worksheet.Cells[row, 5].Value = string.Format("{0:N2}", item.Qty);
                                worksheet.Cells[row, 6].Value = string.Format("{0:N2}", item.CountDayWork);
                             
                                worksheet.Cells[row, 7].Value = string.Format("{0:N2}", item.DayPrice);
                                worksheet.Cells[row, 8].Value = string.Format("{0:N2}", item.Total);
                                worksheet.Cells[row, 9].Value = string.Format("{0:N2}", item.OverTime);
                                worksheet.Cells[row, 10].Value = string.Format("{0:N2}", item.HOverPrice);
                                worksheet.Cells[row, 11].Value = string.Format("{0:N2}", item.HOvertotal);
                                worksheet.Cells[row, 12].Value = string.Format("{0:N2}", item.DaysAbsence);
                                worksheet.Cells[row, 13].Value = string.Format("{0:N2}", item.Absenceprice);
                                worksheet.Cells[row, 14].Value = string.Format("{0:N2}", item.Vat);
                                worksheet.Cells[row, 15].Value = string.Format("{0:N2}", item.VatAmount);
                                worksheet.Cells[row, 16].Value = string.Format("{0:N2}", item.Net);

                                row++;

                                // Calculate totals
                                sumQty += item.Qty??0;
                                sumCountDayWork += item.CountDayWork ?? 0;
                                sumDayPrice += item.DayPrice ?? 0;
                                sumOverTime += item.OverTime ?? 0;
                                sumHOverPrice += item.HOverPrice ?? 0;
                                sumHOvertotal += item.HOvertotal ?? 0;
                                 sumDaysAbsence += item.DaysAbsence ?? 0;
                                 sumAbsenceprice += item.Absenceprice ?? 0;
                                sumVat = 0;
                                sumVatAmount = 0;
                                 sumNet = 0;
                                SumTotal += item.Total ?? 0;
                                SumVatAmount += item.VatAmount ?? 0;
                                sumVat += item.Vat ?? 0;
                                SumSubtotal += item.Net ?? 0;
                            }

                            // Calculate balance


                            // Insert the totals row
                            worksheet.Cells[row, 4].Value = "Total";
                            worksheet.Cells[row, 5].Value = string.Format("{0:N2}", sumQty);
                            worksheet.Cells[row, 6].Value = string.Format("{0:N2}", sumCountDayWork);
                            worksheet.Cells[row, 7].Value = string.Format("{0:N2}", sumDayPrice);
                            worksheet.Cells[row, 8].Value = string.Format("{0:N2}", SumSubtotal);
                            worksheet.Cells[row, 9].Value = string.Format("{0:N2}", sumOverTime);
                            worksheet.Cells[row, 10].Value = string.Format("{0:N2}", sumHOverPrice);
                            worksheet.Cells[row, 11].Value = string.Format("{0:N2}", sumHOvertotal);
                            worksheet.Cells[row, 12].Value = string.Format("{0:N2}", sumDaysAbsence);
                            worksheet.Cells[row, 13].Value = string.Format("{0:N2}", sumAbsenceprice);
                            worksheet.Cells[row, 14].Value = string.Format("{0:N2}", sumVat);
                            worksheet.Cells[row, 15].Value = string.Format("{0:N2}", SumVatAmount);
                            worksheet.Cells[row, 16].Value = string.Format("{0:N2}", SumSubtotal);
                            // Merge the cells for the totals row
                            worksheet.Cells[row, 1, row, 3].Merge = true;

                            // Format the totals row
                            var totalsRange = worksheet.Cells[row, 1, row, 16];
                            totalsRange.Style.Font.Bold = true;
                            totalsRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            totalsRange.Style.Fill.BackgroundColor.SetColor(Color.LightYellow);

                            row++;

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;

                            var fileName = $"OpmInvoicesD-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);
                        }
                }

                return View("ReportDInvoices", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("ReportDInvoices", model);
            }
        }

        #endregion "transactions_Excel"
        #endregion
    }
}
