using Logix.Application.Common;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.PUR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.SAL;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Drawing;
using System.Globalization;
using Logix.Application.DTOs.PUR;
using Logix.Domain.PUR;
using Logix.Domain.ACC;
using Microsoft.EntityFrameworkCore;
using Logix.Application.Services.PUR;
using Microsoft.VisualBasic;
using Polly.Caching;
using Logix.Domain.OPM;
using Logix.Application.DTOs.ACC;
using Logix.Domain.Main;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class OPmPurchasesInvoiceController : Controller
    {
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IOPMServiceManager oPMServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPURServiceManager pURServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly ISalServiceManager salServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly ISysConfigurationHelper configurationHelper;

        public OPmPurchasesInvoiceController(IPermissionHelper permission, IDDListHelper listHelper, ISessionHelper session
            , ILocalizationService localization, IOPMServiceManager oPMServiceManager, IMainServiceManager mainServiceManager,
            IPURServiceManager pURServiceManager
             , IHrServiceManager hRServiceManager
            , ISalServiceManager salServiceManager
            , IAccServiceManager accServiceManager,
                ISysConfigurationHelper configurationHelper
            )
        {
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
            this.oPMServiceManager = oPMServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.pURServiceManager = pURServiceManager;
            this.hrServiceManager = hRServiceManager;
            this.salServiceManager = salServiceManager;
            this.accServiceManager = accServiceManager;
            this.configurationHelper = configurationHelper;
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
           
            var AllDDLContractId = await oPMServiceManager.OpmContractService.GetAll();
            var deDDLContractId = AllDDLContractId.Data?.Where(d => d.IsDeleted == false && d.TransTypeId==2).ToList();
            var DDLContractId = listHelper.GetFromList<long>(deDDLContractId.Select(s => new DDListItem<long> { Name = s.Code.ToString() + " : " + " اسم " + s.Name, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLContractId), DDLContractId);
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
            //-------------------------------------------------DDLCashOnhand
            var allCashOnhand = await accServiceManager.AccCashOnHandListVwService.GetAllVW();
            var deCashOnhand = allCashOnhand.Data.Where(d => d.IsDeleted == false && d.FacilityId == session.FacilityId);

            var DDLCashOnhand = listHelper.GetFromList<long>(deCashOnhand.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.AccAccountId ?? 0 }), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCashOnhand), DDLCashOnhand);
            //-------------------------------------------------DDLPeriods
            var allPeriods = await accServiceManager.AccPeriodsService.GetAllVW();
            var dePeriods = allPeriods.Data.Where(d => d.PeriodState == 1 && d.FacilityId == session.FacilityId && d.FinYear == session.FinYear);
            var DDLPeriods = listHelper.GetFromList<long>(dePeriods.Select(s => new DDListItem<long> { Name = lang == 1 ? s.PeriodDate : s.PeriodDate2 ?? s.PeriodDate, Value = s.PeriodId }), selectedValue: session.PeriodId, hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLPeriods), DDLPeriods);
            //----------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(PURTransactionsEditDto model, bool hasDefault = true, string defaultText = null)
        {
            if (model == null)
            {
                return await GetDDl();
            }
            int lang = session.Language;
            var ddlvm = new DDLViewModel();



            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }),selectedValue:model.BranchId??0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(model.CurrencyId), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);
            //-------------------------------------------------------


            var allPaymentTerm = await salServiceManager.SalPaymentTermService.GetAll();
            var PaymentTerm = allPaymentTerm.Data.Where(d => d.IsDeleted == false);
            var DDLPaymentTerm = listHelper.GetFromList<int>(PaymentTerm.Select(s => new DDListItem<int> { Name = lang == 1 ? s.PaymentTerms : s.PaymentTerms2 ?? s.PaymentTerms, Value = (int)s.Id }),selectedValue:model.PaymentTermsId??0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLPaymentTerm), DDLPaymentTerm);
            //-------------------------------------------------DDLPeriods
            var allPeriods = await accServiceManager.AccPeriodsService.GetAllVW();
            var dePeriods = allPeriods.Data.Where(d => d.PeriodState == 1 && d.FacilityId == session.FacilityId && d.FinYear == session.FinYear);
            var DDLPeriods = listHelper.GetFromList<long>(dePeriods.Select(s => new DDListItem<long> { Name = lang == 1 ? s.PeriodDate : s.PeriodDate2 ?? s.PeriodDate, Value = s.PeriodId }), selectedValue: session.PeriodId, hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLPeriods), DDLPeriods);
            //-------------------------------------------------DDLCashOnhand
            var allCashOnhand = await accServiceManager.AccCashOnHandListVwService.GetAllVW();
            var deCashOnhand = allCashOnhand.Data.Where(d => d.IsDeleted == false && d.FacilityId == session.FacilityId);

            var DDLCashOnhand = listHelper.GetFromList<long>(deCashOnhand.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.AccAccountId ?? 0 }), selectedValue: (long)(model.AccAccountCash ?? 0), defaultText: defaultText);
            //var DDLCashOnhand = listHelper.GetFromList<long>(deCashOnhand.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.AccAccountId ?? 0 }), defaultText: defaultText);

            ddlvm.AddList(nameof(DDLCashOnhand), DDLCashOnhand);      ///---------------------------------------------------
            //------------------------------------------
            var AllDDLContractId = await oPMServiceManager.OpmContractService.GetAll();
            var deDDLContractId = AllDDLContractId.Data?.Where(d => d.IsDeleted == false && d.TransTypeId == 2).ToList();
            var DDLContractId = listHelper.GetFromList<long>(deDDLContractId.Select(s => new DDListItem<long> { Name = s.Code.ToString() + " : " + " اسم " + s.Name, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLContractId), DDLContractId);
            //-----------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<DDLViewModel> GetDDlWithDefault(PURTransactionsDto model, bool hasDefault = true, string defaultText = null)
        {
            //using in index
            if (model == null)
            {
                return await GetDDl();
            }
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), selectedValue: model.BranchId ?? 0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            
            //------------------------------------------
            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);
            //-------------------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        #endregion "transactions_load"

        #region "transactions_Search"
        public async Task<IActionResult> Index(PURTransactionsDto filter)
        {
            var chk = await permission.HasPermission(1987, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<PURTransactionsDto, PURTransactionsVw>(filter, new List<PURTransactionsVw>());

            await GetDDlWithDefault(filter, true, "all");

            try
            {
                var res = await Filter(filter, 9);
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
                TempData["error"] = $"EXP: {exp.Message}";
                return View("Index", model);
            }
        }

        [NonAction]
        public async Task<IQueryable<PURTransactionsVw>?> Filter(PURTransactionsDto filter, int TransTypeId)
        {
            try
            {
                var items = await pURServiceManager.PURTransactionsService.GetAllVW(a => a.IsDeleted == false && a.TransTypeId == TransTypeId);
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
                    if (!string.IsNullOrEmpty(filter.SupplierCode))
                    {
                        res = res.Where(s => s.SupplierCode != null && s.SupplierCode.Equals(filter.SupplierCode));
                    }

                    return res;
                }

                TempData["error"] = items.Status.message;
                return null;
            }
            catch (Exception ex)
            {
                TempData["error"] = $"EXP: {ex.Message}";
                return null;
            }
        }
       
        
        #endregion "transactions_Search"


        #region "transactions_Invoices_Add"

        public async Task<IActionResult> Add()
        {
            await GetDDl(hasDefault: true, defaultText: "choose");

            try
            {
              
                var chk = await permission.HasPermission(1987, PermissionType.Add);
                if (!chk)
                {
                    return View("AccessDenied");
                }

                var Items = new List<OpmPURTransactionsDetailsDto>();
                session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.AddOPmPurchasesInvoiceitems, Items);

                return View(new PURTransactionsDto());
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Add(PURTransactionsDto obj)
        {
           
            await GetDDl(hasDefault: true, defaultText: "choose");
            if (!ModelState.IsValid)
            {
                return View(obj);
            }
            try
            {
                obj.TransTypeId = 9;

                var PURVw = new PURTransactionsVM { PURTransactionsDto = obj };

                if (!string.IsNullOrEmpty(obj.SupplierCode))
                {
                    var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == obj.SupplierCode && s.CusTypeId == 1 && s.IsDeleted == false);
                    if (cudid.Succeeded)
                    {
                        PURVw.PURTransactionsDto.VendorId = cudid.Data;
                    }
                }
                //-------------------------------------
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.PeriodId == PURVw.PURTransactionsDto.PeriodId &&
                                DateTime.TryParseExact(obj.Date1, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                //--------------------الترقيم حسب النوع الاساسي
                String Code = null;
                long ParentID = 0;
                  var ParentConutID =await pURServiceManager.PURTransactionsTypeService.GetOne(s=>s.Id,x=>x.Id== obj.TransTypeId);
                ParentID = ParentConutID.Data;
                string NumberingByYear = await configurationHelper.GetValue(123, session.FacilityId);
                string NOByBranch = await configurationHelper.GetValue(159, session.FacilityId);
                var finYearCode = new AccFinancialYearDto();

                var res = await accServiceManager.AccFinancialYearService.GetAll(
                 s => s.IsDeleted == false && s.FacilityId == session.FacilityId);
                if (res.Succeeded)
                {
                    if (obj.Date1 != null)
                    {
                        DateTime parsedDate = DateTime.ParseExact(obj.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                    finYearCode = res.Data.FirstOrDefault(x=>
                         parsedDate >= DateTime.ParseExact(x.StartDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)
                            && parsedDate <= DateTime.ParseExact(x.EndDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)

                        );

                    }
                }
                var FinYearGregorian = finYearCode.FinYearGregorian;
                // Assuming finYearCode is of type string
                var FinYearGregorian2 = FinYearGregorian.ToString().Substring(2, 2);
                //&& parsedDate >= DateTime.ParseExact(s.StartDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)
                //    && parsedDate <= DateTime.ParseExact(s.EndDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)

                long No = 0;
                string BranchCode = null;
                if (NOByBranch=="1")
                {
                    
                   var Branch  =await mainServiceManager.InvestBranchService.GetOne(x => x.BranchId == obj.BranchId);
                  if(Branch.Succeeded) 
                    {
                        BranchCode = Branch.Data.BranchCode;
                    }
                    var Notype = await pURServiceManager.PURTransactionsTypeService.GetAll(x => x.ParentId == (int)ParentID);
                    //var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId && Notype.Data.Any(s => s.Id ==(long) obj.TransTypeId));
                    var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId && x.TransTypeId==obj.TransTypeId);
                    long codeAut = 0;
                    if (PurNo.Succeeded)
                    {
                        var filteredItems = PurNo.Data;
                        codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                    }
                    No = codeAut;
                }
                //---------------------------------------------
                if(NumberingByYear=="1")
                {
                    var Notype = await pURServiceManager.PURTransactionsTypeService.GetAll(x => x.ParentId == (int)ParentID);
                    //var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId && Notype.Data.Any(s => s.Id == x.TransTypeId)
                    var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId &&  x.TransTypeId ==obj.TransTypeId && x.Date1.Substring(1, 4) == obj.Date1.Substring(1, 4));
                    long codeAut = 0;
                    if (PurNo.Succeeded)
                    {
                        var filteredItems = PurNo.Data;
                        codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                    }
                    var ParentCode = await pURServiceManager.PURTransactionsTypeService.GetOne(s => s.Code, x => x.Id == obj.TransTypeId);
                    No = codeAut;
                    Code = ParentCode.Data + BranchCode + '-' + FinYearGregorian2 + '-' + No.ToString();
                    
                }
                else
                {
                    var ParentCode = await pURServiceManager.PURTransactionsTypeService.GetOne(s => s.Code, x => x.Id == obj.TransTypeId);

                    Code = ParentCode + BranchCode + '-' + No.ToString();
                }
                //-----------------------------------------
                if (NumberingByYear == "1")
                {
                    var Notype = await pURServiceManager.PURTransactionsTypeService.GetAll(x => x.ParentId == (int)ParentID);
                    var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId  && x.Date1.Substring(0, 4) == obj.Date1.Substring(0, 4) && x.TransTypeId == obj.TransTypeId);

                    ////var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId && Notype.Data.Any(s => s.Id == x.TransTypeId)
                    //&& x.Date1.Substring(0, 4) == obj.Date1.Substring(0, 4) );
                    long codeAut = 0;
                    if (PurNo.Succeeded)
                    {
                        var filteredItems = PurNo.Data;
                        codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                    }
                    var ParentCode = await pURServiceManager.PURTransactionsTypeService.GetOne(s => s.Code, x => x.Id == obj.TransTypeId);
                    No = codeAut;
                    Code = ParentCode.Data + FinYearGregorian2 + '-' + No.ToString();
                   
                }
                else
                {
                    var ParentCode = await pURServiceManager.PURTransactionsTypeService.GetOne(s => s.Code, x => x.Id == obj.TransTypeId);
                    var Notype = await pURServiceManager.PURTransactionsTypeService.GetAll(x => x.ParentId == (int)ParentID);
                    //var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.FacilityId == session.FacilityId && Notype.Data.Any(s => s.Id == x.TransTypeId));
                    var PurNo = await pURServiceManager.PURTransactionsService.GetAll(x => x.FacilityId == session.FacilityId && x.TransTypeId == obj.TransTypeId);
                    long codeAut = 0;
                    if (PurNo.Succeeded)
                    {
                        var filteredItems = PurNo.Data;
                        codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty().Max() + 1;
                    }
                    No = codeAut;
                    Code = ParentCode.Data + '-' + No.ToString();
                  
                }
                obj.No=No;  
                obj.Code = Code;

                    PURVw.DetailsList.AddRange(session.GetData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.AddOPmPurchasesInvoiceitems));

              
                PURVw.PURTransactionsDto.StatusId = 1;
                PURVw.PURTransactionsDto.CustomerType = 1;
                PURVw.PURTransactionsDto.DocTypeId = 102;
                PURVw.PURTransactionsDto.Subtotal = Convert.ToDecimal(PURVw.PURTransactionsDto.Total)  - Convert.ToDecimal(PURVw.PURTransactionsDto.DiscountAmount);

                var AddRes = await pURServiceManager.PURTransactionsService.AddDelInvoices(PURVw);
                if (AddRes.Succeeded)
                {
                    ViewData["Code"] = AddRes.Data.Code;
                    var Items = new List<OpmPURTransactionsDetailsDto>();
                    session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.AddOPmPurchasesInvoiceitems, Items);
                    obj.Code = AddRes.Data.Code;
                    obj.Id = AddRes.Data.Id;
                    TempData.AddSuccessMessage("success");
                  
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
         
            var chk = await permission.HasPermission(1987, PermissionType.Edit);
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
                var detailes = new List<OpmPURTransactionsDetailsDto>();
                session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems, detailes);


                long mainId = EncryptionHelper.Decrypt<long>(encId);
                var getItem = await pURServiceManager.PURTransactionsService.GetForUpdate<PURTransactionsEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    int lang = session.Language;
                    var SysCustomer = await mainServiceManager.SysCustomerService.GetById(getItem.Data.VendorId ?? 0);
                    if (SysCustomer.Succeeded)
                    {

                        getItem.Data.SupplierCode = SysCustomer.Data.Code;
                        if (lang == 1)
                        {
                            getItem.Data.SupplierName = SysCustomer.Data.Name;
                        }
                        else
                        {
                            getItem.Data.SupplierName = SysCustomer.Data.Name2;
                        }

                    }
                    var JID = await accServiceManager.AccJournalMasterService.GetOne(x => x.JCode, s => s.ReferenceNo == getItem.Data.Id && s.DocTypeId == 102 &&s.IsDeleted==false);
                    getItem.Data.JID = JID.Data;
                    await GetDDlWithDefault(getItem.Data, hasDefault: true, defaultText: "choose");

                    await HandleItemsEdit(getItem.Data.Id);
                    //// تحويل البيانات إلى العرض
                    //var viewModel = new PURTransactionsEditVM
                    //{
                    //    PURTransactionsDto = getItem.Data,

                    //};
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
        public async Task<IActionResult> Edit(PURTransactionsEditDto obj)
        {
        

            if (!ModelState.IsValid)
            {

                await GetDDlWithDefault(obj, hasDefault: true, defaultText: "choose");
                return View(obj);
            }
            try
            {


                var PURVw = new PURTransactionsEditVM { PURTransactionsDto = obj };

                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.PeriodId == PURVw.PURTransactionsDto.PeriodId &&
                                DateTime.TryParseExact(obj.Date1, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    return View(obj);
                }
                if (!string.IsNullOrEmpty(obj.SupplierCode))
                {
                    var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == PURVw.PURTransactionsDto.SupplierCode && s.CusTypeId == 1 && s.IsDeleted == false);
                    if (cudid.Succeeded)
                    {
                        PURVw.PURTransactionsDto.VendorId = cudid.Data;
                    }
                }

                PURVw.PURTransactionsDto.RecipientName = obj.SupplierName;


                PURVw.DetailsList.AddRange(session.GetData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems));

                PURVw.PURTransactionsDto.StatusId = 1;
                PURVw.PURTransactionsDto.CustomerType = 1;
                PURVw.PURTransactionsDto.DocTypeId = 102;
                PURVw.PURTransactionsDto.Subtotal = Convert.ToDecimal(PURVw.PURTransactionsDto.Total)  - Convert.ToDecimal(PURVw.PURTransactionsDto.DiscountAmount);

                var AddRes = await pURServiceManager.PURTransactionsService.UpdateDelInvoices(PURVw);
                if (AddRes.Succeeded)
                {

                    var Items = new List<OpmPURTransactionsDetailsDto>();
                    session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems, Items);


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
            var chk = await permission.HasPermission(1987, PermissionType.Delete);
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
                var ACCJournalStatus = await accServiceManager.AccJournalMasterService.GetAll(x => x.ReferenceNo == Id && x.DocTypeId == 102 && x.StatusId == 2 && x.IsDeleted == false);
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
        public async Task<IActionResult> ItemsAdd(OpmPURTransactionsDetailsDto obj)
        {
            try
            {

                List<OpmPURTransactionsDetailsDto> results = session.GetData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.AddOPmPurchasesInvoiceitems) ?? new List<OpmPURTransactionsDetailsDto>(); if (results == null)
                {
                    results = new List<OpmPURTransactionsDetailsDto>();
                }
                await GetDDl();
                var ContractItem = await oPMServiceManager.OpmContractItemService.GetAllVW(e => e.IsDeleted == false);
                if (ContractItem.Succeeded)
                {
                    var res = ContractItem.Data.AsQueryable();
                    if (obj.ContractId > 0)
                        res = res.Where(r => r.ContractId > 0 && r.ContractId.Equals(obj.ContractId));

                    obj.IsDeleted = false;

                    int IncreasId = results.Count + 1;
                    foreach (var item in res)
                    {
                        var chkItemExist = await oPMServiceManager.OpmPurTransactionsDetailsService.GetAll(x => x.IsDeleted == false && x.itemsID == item.Id);


                        if (chkItemExist.Succeeded)
                        {
                            if (chkItemExist.Data.Any())
                            {
                                await GetDDl();
                                TempData["itemsError"] = "قد تمت الاضافة مسبقا";
                                return PartialView("_AddItems");
                            }
                        }
                        bool exist = false;
                        foreach (var session in results)
                        {
                           
                                if (session.ContractId ==obj.ContractId && session.itemsID == item.Id)
                                {
                                    exist = true;
                                    break;
                                }

                              
                            }
                        if (exist)
                        {
                            TempData["itemsError"] = "لا يمكن تكرار البند";
                            return PartialView("_AddItems");
                        }
                        decimal? VatAmount = (item.Total * obj.Vat) / 100;
                        OpmPURTransactionsDetailsDto result = new OpmPURTransactionsDetailsDto()
                        {
                            itemsID = item.Id,
                            IncreasId = IncreasId,
                            ContractId = item.ContractId,
                            ContractName = item.ContractName,
                            ContractCode = item.ContractCode,
                            Salary=item.Salary,
                            WorkHours=item.WorkHours,
                            Qty=item.Qty,
                            Total=item.Total,
                            VatAmount= VatAmount,
                            Net=(item.Total + VatAmount)
                        };

                        results.Add(result);
                        IncreasId += 1;
                    }
                    session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.AddOPmPurchasesInvoiceitems, results.ToList());
                }

                return PartialView("_AddItems");
            }
            catch (Exception ex)
            {
                TempData["EmpError"] = $"Exp: {ex.Message}";
                return PartialView("_AddItems", obj);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteItem(int Id)
        {
           
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {

                    var items = session.GetData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.AddOPmPurchasesInvoiceitems);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            items.Remove(itemToRemove);
                            session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.AddOPmPurchasesInvoiceitems, items);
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

        [HttpGet]
        public async Task<IActionResult> GetTotalView()
        {
         
            try
            {
                return PartialView("_TotalView", new PURTransactionsDto());
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_TotalView", new PURTransactionsDto());
            }
        }
        #endregion "transactions_Detailes_Add"

        #region "transactions_Detailes_Edit"
        private async Task HandleItemsEdit(long Id)
        {
            int lang = session.Language;
            if (Id != 0)
            {
                var model = await oPMServiceManager.OpmPurTransactionsDetailsService.GetAll(x => x.TransactionId == Id && x.IsDeleted == false);

                var Detailes = session.GetData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems);
                if (Detailes == null)
                {
                    Detailes = new List<OpmPURTransactionsDetailsDto>();
                }
                var No = 1;
                if (model != null)
                {
                    foreach (var obj in model.Data)
                    {

                        var OpmPurTransactions = await oPMServiceManager.OpmContractItemService.GetOneVW(x => x.Id == obj.itemsID);
                        if (OpmPurTransactions.Succeeded)
                        {
                            obj.ContractCode = OpmPurTransactions.Data.ContractCode;
                            obj.ContractName = OpmPurTransactions.Data.ContractName;
                            obj.Salary = OpmPurTransactions.Data.Salary;
                            obj.WorkHours = OpmPurTransactions.Data.WorkHours;
                            obj.Qty = OpmPurTransactions.Data.Qty;
                           
                        }
                        var temp = Detailes.ToList();
                        if (temp != null)
                        {
                            Detailes.Add(obj);
                            No += No;
                        }
                    }

                    session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems, Detailes);

                }
                else
                {
                }



            }
        }
        public async Task<IActionResult> DeleteItemInEdit(int Id)
        {
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.Id == Id);
                        if (itemToRemove.Id == 0)
                        {
                            items.Remove(itemToRemove);

                        }
                        else
                        {
                            foreach (var item in items)
                            {
                                if (item.Id == Id)
                                {
                                    item.IsDeleted = true;
                                    item.ModifiedBy = (int)session.UserId;
                                    item.ModifiedOn = DateTime.Now;
                                }
                            }
                            session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems, items);
                            return PartialView("_EditItems");
                        }
                    }
                }

                TempData["itemsErrorEdit"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_EditItems");
            }
            catch (Exception ex)
            {
                TempData["itemsErrorEdit"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_EditItems");
            }

        }



        public async Task<IActionResult> ItemAddInEdit(OpmPURTransactionsDetailsDto obj)
        {
            try
            {
                List<OpmPURTransactionsDetailsDto> results = session.GetData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems) ?? new List<OpmPURTransactionsDetailsDto>();
                if (results == null)
                {
                    results = new List<OpmPURTransactionsDetailsDto>();
                }
                await GetDDl();
                var employees = await oPMServiceManager.OpmContractItemService.GetAllVW(e => e.IsDeleted == false);
                if (employees.Succeeded)
                {
                    var res = employees.Data.AsQueryable();
                    if (obj.ContractId > 0)
                        res = res.Where(r => r.ContractId > 0 && r.ContractId.Equals(obj.ContractId));

                    obj.IsDeleted = false;

                    int IncreasId = results.Count + 1;
                    foreach (var item in res)
                    {
                        var chkItemExist = await oPMServiceManager.OpmPurTransactionsDetailsService.GetAll(x => x.IsDeleted == false && x.itemsID == item.Id);


                        if (chkItemExist.Succeeded)
                        {
                            if (chkItemExist.Data.Any())
                            {
                                await GetDDl();
                                TempData["itemsErrorEdit"] = "قد تمت الاضافة مسبقا";
                                return PartialView("_EditItems");
                            }
                        }
                        bool exist = false;
                        foreach (var session in results)
                        {

                            if (session.ContractId == obj.ContractId && session.itemsID == item.Id)
                            {
                                exist = true;
                                break;
                            }


                        }
                        if (exist)
                        {
                            TempData["itemsErrorEdit"] = "لا يمكن تكرار البند";
                            return PartialView("_EditItems");
                        }
                        decimal? VatAmount = (item.Total * obj.Vat) / 100;
                        OpmPURTransactionsDetailsDto result = new OpmPURTransactionsDetailsDto()
                        {
                            itemsID = item.Id,
                            IncreasId = IncreasId,
                            ContractId = item.ContractId,
                            ContractName = item.ContractName,
                            ContractCode = item.ContractCode,
                            Salary = item.Salary,
                            WorkHours = item.WorkHours,
                            Qty = item.Qty,
                            Total = item.Total,
                            VatAmount = VatAmount,
                            IsDeleted=false,
                            Net = (item.Total + VatAmount)
                        };

                        results.Add(result);
                        IncreasId += 1;
                    }
                    session.AddData<List<OpmPURTransactionsDetailsDto>>(SessionKeys.EditOPmPurchasesInvoiceitems, results.ToList());
                }

                return PartialView("_EditItems");
            }
            catch (Exception ex)
            {
                TempData["itemsErrorEdit"] = $"Exp: {ex.Message}";
                return PartialView("_EditItems", obj);
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetTotalViewInEdit()
        {
            

            try
            {
                return PartialView("_EditTotalView", new PURTransactionsEditDto());
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_EditTotalView", new PURTransactionsEditDto());
            }
        }

        #endregion "transactions_Detailes_Edit"
        #region "transactions_Excel"


        [HttpPost]
        public async Task<IActionResult> ExportExcel(PURTransactionsDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<PURTransactionsDto, PURTransactionsVw>(filter, new List<PURTransactionsVw>());
            int lang = session.Language;
            try
            {

                var res = await Filter(filter, 9);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // Starting row for data

                            // Add title to the file
                            string title = localization.GetPUResource("PurchasesBill");
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetPUResource("BillNo"),
                        localization.GetPUResource("BillDate"),
                        localization.GetPUResource("PaymentType"),
                        localization.GetPUResource("DeliveryDate"),
                        localization.GetPUResource("SupplierName"),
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
                                    worksheet.Cells[row, 3].Value = item.PaymentTerms;
                                }

                                worksheet.Cells[row, 4].Value = item.DeliveryAddress;
                                if (lang == 1)
                                {
                                    worksheet.Cells[row, 5].Value = item.SupplierName;
                                }
                                else
                                {
                                    worksheet.Cells[row, 5].Value = item.SupplierName;
                                }

                                worksheet.Cells[row, 6].Value = string.Format("{0:N2}", item.Total);
                                worksheet.Cells[row, 7].Value = string.Format("{0:N2}", item.VatAmount);
                                worksheet.Cells[row, 8].Value = string.Format("{0:N2}", item.DiscountAmount);
                                worksheet.Cells[row, 9].Value = string.Format("{0:N2}", item.Subtotal);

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

                            var fileName = $"OPmPurchasesInvoice-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);
                        }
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

        #region ==================== Print Invoices ============================
        public async Task<IActionResult> PrintIndex(PURTransactionsDto filter)
        {
            var chk = await permission.HasPermission(1987, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<PURTransactionsDto, PURTransactionsVw>(filter, new List<PURTransactionsVw>());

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

                    var res = await Filter(filter, 9);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                        return View("PrintIndex", model);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                }

                return View("PrintIndex", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("PrintIndex", model);
            }
        }
        #endregion

        public async Task<ActionResult> PrintInvoice(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1987, PermissionType.Print);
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
                var invoice = await pURServiceManager.PURTransactionsService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmPurTransactionsDetailsService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
                    if (invoiceDetails.Succeeded && invoiceDetails.Data.Any())
                    {
                        var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                        if (facilityt.Succeeded && facilityt.Data != null)
                        {
                            var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.Id == invoice.Data.VendorId && c.IsDeleted == false);
                            if (customer.Succeeded && customer.Data != null)
                            {
                                decimal? TotalWithoutVat = 0;
                                decimal? TotalVat = 0;
                                decimal? TotalWithVat = 0;

                                foreach (var item in invoiceDetails.Data)
                                {
                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    TotalWithVat += item.Net;

                                    //var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    //item.CatName = jobName.Data;
                                }
                                var Detailes = new List<OpmPURTransactionsDetailsDto>();
                                if (invoiceDetails != null)
                                {
                                    foreach (var obj2 in invoiceDetails.Data)
                                    {

                                        var OpmPurTransactions = await oPMServiceManager.OpmContractItemService.GetOneVW(x => x.Id == obj2.itemsID);
                                        if (OpmPurTransactions.Succeeded)
                                        {
                                            obj2.ContractCode = OpmPurTransactions.Data.ContractCode;
                                            obj2.ContractName = OpmPurTransactions.Data.ContractName;
                                            obj2.Salary = OpmPurTransactions.Data.Salary;
                                            obj2.WorkHours = OpmPurTransactions.Data.WorkHours;
                                            obj2.Qty = OpmPurTransactions.Data.Qty;

                                        }
                                        Detailes.Add(obj2);

                                    }


                                }
                                PrintPURInvoiceVM obj = new PrintPURInvoiceVM()
                                {
                                    FacilityLogo = facilityt.Data.LogoPrint,

                                    QrCode = Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),

                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DeliveryDate = invoice.Data.DeliveryDate,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    CustomerAddress = customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    //CustomerProject=customer.Data.

                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = session.GetData<SysUser>("user").UserFullname,

                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = TotalWithVat,
                                    InvoiceDetails = Detailes.ToList()
                                };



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
            try
            {
                var chk = await permission.HasPermission(1987, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Index");
                }
                long InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة الفاتورة أولا");
                    return RedirectToAction("Index");
                }

                //get invoice data
                var invoice = await pURServiceManager.PURTransactionsService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmPurTransactionsDetailsService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
                    if (invoiceDetails.Succeeded && invoiceDetails.Data.Any())
                    {
                        var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                        if (facilityt.Succeeded && facilityt.Data != null)
                        {
                            var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.Id == invoice.Data.VendorId && c.IsDeleted == false);
                            if (customer.Succeeded && customer.Data != null)
                            {
                                decimal? TotalWithoutVat = 0;
                                decimal? TotalVat = 0;
                                decimal? TotalWithVat = 0;

                                foreach (var item in invoiceDetails.Data)
                                {
                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    TotalWithVat += item.Net;

                                    //var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    //item.CatName = jobName.Data;
                                }
                                var Detailes = new List<OpmPURTransactionsDetailsDto>();
                                if (invoiceDetails != null)
                                {
                                    foreach (var obj2 in invoiceDetails.Data)
                                    {

                                        var OpmPurTransactions = await oPMServiceManager.OpmContractItemService.GetOneVW(x => x.Id == obj2.itemsID);
                                        if (OpmPurTransactions.Succeeded)
                                        {
                                            obj2.ContractCode = OpmPurTransactions.Data.ContractCode;
                                            obj2.ContractName = OpmPurTransactions.Data.ContractName;
                                            obj2.Salary = OpmPurTransactions.Data.Salary;
                                            obj2.WorkHours = OpmPurTransactions.Data.WorkHours;
                                            obj2.Qty = OpmPurTransactions.Data.Qty;

                                        }
                                            Detailes.Add(obj2);

                                    }


                                }
                                PrintPURInvoiceVM obj = new PrintPURInvoiceVM()
                                {
                                    FacilityLogo = facilityt.Data.LogoPrint,

                                    QrCode = Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),

                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DeliveryDate = invoice.Data.DeliveryDate,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    CustomerAddress = customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    //CustomerProject=customer.Data.

                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = session.GetData<SysUser>("user").UserFullname,

                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = TotalWithVat,
                                    InvoiceDetails = Detailes.ToList()
                                };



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
                var chk = await permission.HasPermission(1987, PermissionType.Print);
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

                var JID = await accServiceManager.AccJournalMasterService.GetOneVW(s => s.ReferenceNo == InvoiceId && s.DocTypeId == 102 && s.FlagDelete == false);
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
                var chk = await permission.HasPermission(1987, PermissionType.Print);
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

                var JID = await accServiceManager.AccJournalMasterService.GetOneVW(s => s.ReferenceNo == InvoiceId && s.DocTypeId == 102 && s.FlagDelete == false);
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
    }
}