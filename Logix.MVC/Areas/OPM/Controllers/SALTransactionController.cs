using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Common;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.SAL;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Services;
using Logix.Domain.Main;
using Logix.Domain.OPM;
using Logix.Domain.SAL;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Drawing;
using System.Globalization;
using System.Reflection.Emit;
using AutoMapper;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Rotativa.AspNetCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Rotativa;
using DinkToPdf.Contracts;
using DinkToPdf;
using ZXing.Common;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using HarfBuzzSharp;
using QuestPDF.Drawing;
using Org.BouncyCastle.Ocsp;
//using Rotativa;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class SALTransactionController : Controller
    {
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IOPMServiceManager oPMServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly ISalServiceManager salServiceManager;
        private readonly IExportService exportService;
        private readonly IAccServiceManager accServiceManager;
        private readonly IFilesHelper filesHelper;
        private readonly IPMServiceManager pmServiceManager;
        private readonly IEmailService emailService;
        private readonly IMapper mapper;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly ICompositeViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConverter _pdfConverter;


        public SALTransactionController(IConverter pdfConverter,IPermissionHelper permission, IDDListHelper listHelper, ISessionHelper session
            , ILocalizationService localization, IOPMServiceManager oPMServiceManager, IMainServiceManager mainServiceManager
             , IHrServiceManager hRServiceManager
            , ISalServiceManager salServiceManager
            , IExportService exportService,
            IAccServiceManager accServiceManager,
            IFilesHelper filesHelper,
            IPMServiceManager pmServiceManager,
            IEmailService emailService,
            IMapper mapper,ISysConfigurationHelper configurationHelper, ICompositeViewEngine viewEngine
            , ITempDataProvider tempDataProvider,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _pdfConverter = pdfConverter;
            _httpContextAccessor = httpContextAccessor;
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;
            this.oPMServiceManager = oPMServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.hrServiceManager = hRServiceManager;
            this.salServiceManager = salServiceManager;
            this.exportService = exportService;
            this.accServiceManager = accServiceManager;
            this.filesHelper = filesHelper;
            this.pmServiceManager = pmServiceManager;
            this.emailService = emailService;
            this.mapper = mapper;
            this.configurationHelper = configurationHelper;
        }

        #region ===============Basci Actions (Index, Filter, Add, Edit, Delete)============
        public async Task<IActionResult> Index(SalTransactionDto filter)
        {
            var chk = await permission.HasPermission(1961, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            // var model2 = new SearchVM<SysCustomerDto, SysCustomerVw>(filter, new List<SysCustomerVw>());
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());

            await GetDDlSelected(filter, true, "all");

            try
            {
                var res = await Filter(filter, 7);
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
                    // var res1 = res.Where(s => s.IdNo == filter.IdNo);
                    //var res2 = res.Where(s => s.IdNo != null && s.IdNo.Contains("0123456789")).ToList();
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
                        res = res.Where(s => s.RecipientName != null && s.RecipientName.Contains(filter.CustomerName));
                    }

                    //if (!string.IsNullOrEmpty(filter.Mobile))
                    //{
                    //    res = res.Where(s => s.Mobile != null && s.Mobile.Contains(filter.Mobile));
                    //}
                    //if (!string.IsNullOrEmpty(filter.Name))
                    //{
                    //    res = res.Where(s => s.Name != null && s.Name.Contains(filter.Name));
                    //}
                    //if (!string.IsNullOrEmpty(filter.IdNo))
                    //{
                    //    res = res.Where(s => s.IdNo != null && s.IdNo.Contains(filter.IdNo));
                    //}
                    //if (!string.IsNullOrEmpty(filter.BankAccount))
                    //{
                    //    res = res.Where(s => s.BankAccount != null && s.BankAccount.Contains(filter.BankAccount));
                    //}
                    //if (filter.ItemPriceMId != null && filter.ItemPriceMId > 0)
                    //{
                    //    res = res.Where(s => s.ItemPriceMId != null && s.ItemPriceMId.Equals(filter.ItemPriceMId));
                    //}
                    //if (filter.Enable != null && filter.Enable > 0)
                    //{
                    //    res = res.Where(s => s.Enable != null && s.Enable.Equals(filter.Enable));
                    //}
                    //if (filter.ComanyType != null && filter.ComanyType > 0)
                    //{
                    //    res = res.Where(s => s.ComanyType != null && s.ComanyType.Equals(filter.ComanyType));
                    //}
                    //if (filter.BankId != null && filter.BankId > 0)
                    //{
                    //    res = res.Where(s => s.BankId != null && s.BankId.Equals(filter.BankId));
                    //}
                    //if (filter.GroupId != null && filter.GroupId > 0)
                    //{
                    //    res = res.Where(s => s.GroupId != null && s.GroupId.Equals(filter.GroupId));
                    //}
                    //if (filter.SalesType != null && filter.SalesType > 0)
                    //{
                    //    res = res.Where(s => s.SalesType != null && s.SalesType.Equals(filter.SalesType));
                    //}
                    //if (filter.IndustryId != null && filter.IndustryId > 0)
                    //{
                    //    res = res.Where(s => s.IndustryId != null && s.IndustryId.Equals(filter.IndustryId));
                    //}
                    //if (filter.CityId != null && filter.CityId > 0)
                    //{
                    //    res = res.Where(s => s.CityId.Equals(filter.CityId));
                    //}
                    res.OrderByDescending(x => x.Id);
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


        public async Task<IActionResult> Add()
        {
            try
            {
                //setErrors();
                var chk = await permission.HasPermission(1961, PermissionType.Add);
                if (!chk)
                {
                    return View("AccessDenied");
                }


                var qutList = new List<QuotationVM>();
                var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
                if (getQuts.Succeeded && getQuts.Data != null)
                {
                    foreach (var item in getQuts.Data)
                    {
                        qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = false });
                    }
                }
                var vm = new SalTransactionDto { QuotationList = qutList };

                //session.GetData<List<OpmTransactionsItemDto>>("Items") = Nullable;
                await GetDDl(hasDefault: true, defaultText: "choose");

                var Items = new List<OpmTransactionsItemDto>();
                session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems, Items);

                var Location = new List<OpmTransactionsLocationDto>();
                session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation, Location);

                session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
                var PaymenyTerms = await configurationHelper.GetValue(315);
                var AdditionalTerms = await configurationHelper.GetValue(316);
                if (!string.IsNullOrEmpty(PaymenyTerms))
                {
                    vm.PaymentTerms = PaymenyTerms;
                }
                if (!string.IsNullOrEmpty(AdditionalTerms))
                {
                    vm.ConditionsAddition = AdditionalTerms;
                }
                var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == session.EmpId && e.IsDeleted == false);
                if (employee.Succeeded && employee.Data != null)
                {
                    vm.EmpCode = employee.Data.EmpId;
                    vm.EmpName = (session.Language == 1) ? employee.Data.EmpName : employee.Data.EmpName2;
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
        public async Task<IActionResult> Add(SalTransactionDto obj)
        {
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
            await GetDDl(hasDefault: true, defaultText: "choose");

            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            try
            {
                //var Items1 = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems);

                //if (Items1.Count == 0)
                //{
                //    TempData.AddWarningMessage("الرجاء اضافة البنود");

                //    return View(obj);
                //}
                ////--------------------------------------------
                //var Location1 = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation);

                //if (Location1.Count == 0)
                //{

                //    TempData.AddWarningMessage("الرجاء اضافة المواقع");
                //    return View(obj);
                //}

                //int itemQty = 0;
                //int locationQty = 0;
                //foreach (var item in Items1)
                //{
                //    itemQty += Convert.ToInt32(item.Qty);
                //}

                //foreach (var item in Location1)
                //{
                //    locationQty += Convert.ToInt32(item.Qty);
                //}

                //if (itemQty != locationQty)
                //{
                //    TempData.AddErrorMessage("يجب أن يتساوى عدد الموظفين في البنود مع عددهم في المواقع");
                //    return View(obj);
                //}

                /////////
                //--------------------------------
                //--------------------الترقيم حسب النوع الاساسي
                int SysAppTypeId = 1;
                String Code = null;
                long NO = 0;
                string POSCode = obj.Code; //--فقط للإحتفاظ برقم الكود الجاي من نقاط البيع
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
                    if (obj.Date1 != null)
                    {
                        DateTime parsedDate = DateTime.ParseExact(obj.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        finYearCode = res.Data.FirstOrDefault(x =>
                             parsedDate >= DateTime.ParseExact(x.StartDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)
                                && parsedDate <= DateTime.ParseExact(x.EndDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture)

                            );

                    }
                }
                if (finYearCode == null)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");

                    return View(obj);
                }
                //---------------------------------------------------
                var FinYearGregorian = finYearCode.FinYearGregorian;
                // Assuming finYearCode is of type string
                var FinYearGregorian2 = FinYearGregorian.ToString().Substring(2, 2);

                long No = 0;
                string BranchCode = "";
                long codeAut = 0;

                if (NOByBranch == true)
                {
                    var Branch = await mainServiceManager.InvestBranchService.GetOne(x => x.BranchId == obj.BranchId);
                    if (Branch.Succeeded)
                    {
                        BranchCode = Branch.Data.BranchCode;
                    }


                    var SalNo = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2);

                    if (SalNo.Succeeded)
                    {
                        var filteredItems = SalNo.Data;
                        codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        No = codeAut;
                    }

                    if (InvnumberingYearly == true)
                    {

                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.BranchId == obj.BranchId && x.FacilityId == session.FacilityId && x.Date1.Substring(1, 4) == obj.Date1.Substring(1, 4));

                        if (SalNoy.Succeeded)
                        {
                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        }
                        No = codeAut;

                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
                        if (TransactionsType.Succeeded)
                        {
                            Code = TransactionsType.Data.Code + BranchCode + '-' + FinYearGregorian2 + '-' + No.ToString();
                        }
                    }
                    else
                    {
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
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
                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2 && x.Date1.Substring(1, 4) == obj.Date1.Substring(1, 4));
                        if (SalNoy.Succeeded)
                        {
                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        }
                        No = codeAut;
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
                        if (TransactionsType.Succeeded)
                        {
                            Code = TransactionsType.Data.Code + '-' + FinYearGregorian2 + '-' + No.ToString();
                        }
                    }
                    else
                    {
                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2); //--استبعاد الترقيم الجالي من نقاط البيع
                        if (SalNoy.Succeeded)
                        {
                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        }
                        No = codeAut;
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
                        if (TransactionsType.Succeeded)
                        {
                            Code = TransactionsType.Data.Code + '-' + No.ToString();
                        }
                    }
                }


                //======/*==*/=============
                obj.Code = Code;
                obj.No = No;


                var quts = "";
                if (obj.QuotationList != null)
                {
                    foreach (var qt in obj.QuotationList)
                    {
                        if (qt != null && qt.Selected)
                        {
                            if (!string.IsNullOrEmpty(quts))
                            {
                                quts += $",{qt.Code}";
                            }
                            else
                            {
                                quts += $"{qt.Code}";
                            }
                        }
                    }
                }
                obj.QuotationIncludes = quts;
                var SalVw = new SalTransactionVM { SalTransactionDto = obj };

                if (!string.IsNullOrEmpty(obj.CustomerCode))
                {
                    var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == SalVw.SalTransactionDto.CustomerCode && s.CusTypeId == 2 && s.IsDeleted == false);
                    if (cudid.Succeeded)
                    {
                        SalVw.SalTransactionDto.CustomerId = cudid.Data;
                    }
                }

                SalVw.SalTransactionDto.RecipientName = obj.CustomerName;

                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == SalVw.SalTransactionDto.EmpCode);
                if (Eid.Succeeded)
                {
                    SalVw.SalTransactionDto.EmpId = Eid.Data;
                }

                SalVw.Items.AddRange(session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems));
                SalVw.Locations.AddRange(session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation));
                //var getEmp = await hrServiceManager.HrEmployeeService.GetAll();

                SalVw.SalTransactionDto.TransTypeId = 7;
                SalVw.SalTransactionDto.StatusId = 1;

                SalVw.SalTransactionDto.Subtotal = Convert.ToDecimal(SalVw.SalTransactionDto.Total) - Convert.ToDecimal(SalVw.SalTransactionDto.DiscountAmount);
                //calculate totals
                if (SalVw.SalTransactionDto.Total == null)
                {
                    SalVw.SalTransactionDto.Total = SalVw.Items.Sum(s => s.Total) ?? 0.00m;
                }

                if (SalVw.SalTransactionDto.Subtotal == null)
                {
                    var totalVat = SalVw.Items.Sum(s => s.VatAmount) ?? 0.00m;
                    SalVw.SalTransactionDto.Subtotal = SalVw.SalTransactionDto.Total + totalVat;
                }

                var AddRes = await salServiceManager.SalTransactionService.AddDel(SalVw);
                if (AddRes.Succeeded)
                {
                    ViewData["Code"] = AddRes.Data.Code;
                    var Items = new List<OpmTransactionsItemDto>();
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems, Items);

                    var Location = new List<OpmTransactionsLocationDto>();
                    session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation, Location);

                    var addFile = await filesHelper.SaveFiles(AddRes.Data.Id ?? 0, 132);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }

                    TempData.AddSuccessMessage("success");
                    obj.Id = AddRes.Data.Id;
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


        public async Task<IActionResult> Edit(string encId)
        {
            setErrors();
            var chk = await permission.HasPermission(1961, PermissionType.Edit);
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
                var getItem = await salServiceManager.SalTransactionService.GetForUpdate<SalTransactionEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var editItem = new SalTransactionEditDto();
                    editItem = getItem.Data;

                    var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == editItem.EmpId);
                    if (employee.Succeeded && employee.Data != null)
                    {
                        editItem.EmpCode = employee.Data.EmpId;
                        editItem.EmpName = employee.Data.EmpName;
                    }

                    //get customer code, name by id from sysCustomer
                    var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 2 && c.Id == editItem.CustomerId);
                    if (customer.Succeeded && customer.Data != null)
                    {
                        editItem.CustomerCode = customer.Data.Code;
                        editItem.CustomerName = customer.Data.Name;
                    }

                    var itemsList = new List<OpmTransactionsItemDto>();

                    var items = await oPMServiceManager.OpmTransactionsItemService.GetAll(i => i.TransactionId == mainId && i.IsDeleted == false);
                    if (items.Succeeded && items.Data != null)
                    {
                        foreach (var item in items.Data)
                        {
                            item.IncreasId = (itemsList.Count + 1);
                            itemsList.Add(item);
                        }
                    }
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems, itemsList);

                    //get OpmTransactionLocations
                    var locationsList = new List<OpmTransactionsLocationDto>();
                    var salLocations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(c => c.TransactionId == mainId && c.IsDeleted == false);
                    if (salLocations.Succeeded && salLocations.Data != null)
                    {
                        foreach (var item in salLocations.Data)
                        {
                            var getDept = await mainServiceManager.SysDepartmentService.GetById((long)(item.LocationId ?? 0));
                            if (getDept.Succeeded && getDept.Data != null)
                            {
                                var dept = getDept.Data;
                                var cityName = "";
                                var getCity = await mainServiceManager.SysCitesService.GetById((long)(dept.CityId ?? 0));
                                if (getCity.Succeeded && getCity.Data != null)
                                {
                                    cityName = getCity.Data.CityName ?? "";
                                }
                                var locationDto = new OpmTransactionsLocationDto
                                {
                                    Id = item.Id,
                                    IncreasId = (locationsList.Count + 1),
                                    TransactionId = item.TransactionId,
                                    Qty = item.Qty,
                                    Latitude = dept.Latitude,
                                    Longitude = dept.Longitude,
                                    LocationId = (int)dept.Id,
                                    LocationName = dept.Name,
                                    CityName = cityName,
                                    CityId = dept.CityId,
                                    Address = dept.Address,
                                    ContactPerson = dept.ContactPerson,
                                    IsDeleted = false

                                };

                                locationsList.Add(locationDto);
                            }
                        }
                    }
                    session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation, locationsList);


                    //var ddl = await GetDDlWithDefault(new OpmTransactionsItemDto());
                    await GetDDl(hasDefault: false);

                    var qutList = new List<QuotationVM>();
                    var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
                    if (getQuts.Succeeded && getQuts.Data != null)
                    {
                        foreach (var item in getQuts.Data)
                        {
                            qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = false });
                        }
                    }

                    var currentQuts = editItem.QuotationIncludes ?? "";
                    var currList = currentQuts.Split(",");
                    if (!string.IsNullOrEmpty(currentQuts))
                    {
                        foreach (var d in currList)
                        {
                            foreach (var day in qutList)
                            {
                                if (day.Code == int.Parse(d))
                                {
                                    day.Selected = true;
                                    break;
                                }
                            }
                        }
                    }
                    editItem.CustomerName = editItem.RecipientName;
                    var PaymenyTerms = await configurationHelper.GetValue(315);
                    var AdditionalTerms = await configurationHelper.GetValue(316);
                    if (!string.IsNullOrEmpty(PaymenyTerms))
                    {
                        editItem.PaymentTerms = PaymenyTerms;
                    }
                    if (!string.IsNullOrEmpty(AdditionalTerms))
                    {
                        editItem.ConditionsAddition = AdditionalTerms;
                    }
                    var vm = new OpmTransactionEditVM { SalTransactionDto = editItem, QuotationList = qutList };
                    return View(vm);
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
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            if (!ModelState.IsValid)
            {
                return View(obj);
            }
            try
            {
                //var Items1 = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems);

                //if (Items1.Where(x => x.IsDeleted == false).Count() == 0)
                //{

                //    TempData.AddWarningMessage("الرجاء اضافة البنود");

                //    return View(obj);
                //}
                ////--------------------------------------------
                //var Location1 = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation);

                //if (Location1.Where(x => x.IsDeleted == false).Count() == 0)
                //{

                //    TempData.AddWarningMessage("الرجاء اضافة المواقع");
                //    return View(obj);
                //}

                //int itemQty = 0;
                //int locationQty = 0;
                //foreach (var item in Items1)
                //{
                //    itemQty += Convert.ToInt32(item.Qty);
                //}

                //foreach (var item in Location1)
                //{
                //    locationQty += Convert.ToInt32(item.Qty);
                //}

                //if (itemQty != locationQty)
                //{
                //    TempData.AddErrorMessage("يجب أن يتساوى عدد الموظفين في البنود مع عددهم في المواقع");
                //   return View(obj);
                //}

                var quts = "";
                if (obj.QuotationList != null)
                {
                    foreach (var qt in obj.QuotationList)
                    {
                        if (qt != null && qt.Selected)
                        {
                            if (!string.IsNullOrEmpty(quts))
                            {
                                quts += $",{qt.Code}";
                            }
                            else
                            {
                                quts += $"{qt.Code}";
                            }
                        }
                    }
                }
                obj.SalTransactionDto.QuotationIncludes = quts;
                var SalVw = new SalTransactionEditVM { SalTransactionEditDto = obj.SalTransactionDto };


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

                SalVw.Items.AddRange(session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems));
                SalVw.Locations.AddRange(session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation));

                SalVw.SalTransactionEditDto.StatusId = 1;
                SalVw.SalTransactionEditDto.Subtotal = Convert.ToDecimal(SalVw.SalTransactionEditDto.Total) - Convert.ToDecimal(SalVw.SalTransactionEditDto.DiscountAmount);

                var update = await salServiceManager.SalTransactionService.Update(SalVw);
                if (update.Succeeded)
                {
                    //var Items = new List<OpmTransactionsItemDto>();
                    //session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems, Items);

                    //var Location = new List<OpmTransactionsLocationDto>();
                    //session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation, Location);

                    TempData.AddSuccessMessage("success");
                    //return RedirectToAction(nameof(Index));
                    return View(obj);
                }
                else
                {
                    TempData.AddErrorMessage($"{update.Status.message}");
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View(obj);
            }
        }


        public async Task<ActionResult> Delete(long Id = 0)
        {
            if (Id == 0)
            {
                TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var chk = await permission.HasPermission(1961, PermissionType.Delete);
                if (!chk)
                {
                    return View("AccessDenied");
                }

                var delete = await salServiceManager.SalTransactionService.Remove(Id);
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
        #endregion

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

            var DDLGender = await listHelper.GetList(12, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLGender), DDLGender);

            var DDLNationality = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLNationality), DDLNationality);

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLQuotation = await listHelper.GetList(558, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLQuotation), DDLQuotation);

            var AllPolicy = await oPMServiceManager.OpmPolicyService.GetAll();
            var deptPolicy = AllPolicy.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLOverTime = listHelper.GetFromList<long>(deptPolicy.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLOverTime), DDLOverTime);

            var deptDelay = AllPolicy.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLDelay = listHelper.GetFromList<long>(deptDelay.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLDelay), DDLDelay);

            var deptAbsence = AllPolicy.Data?.Where(d => d.TypeId == 3 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLAbsence = listHelper.GetFromList<long>(deptAbsence.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLAbsence), DDLAbsence);



            var AllCity = await mainServiceManager.SysCitesService.GetAll();
            var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            var DDLCity = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = lang == 1 ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCity), DDLCity);


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);



            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlSelected(SalTransactionDto filter, bool hasDefault = true, string defaultText = "all")
        {
            if (filter == null)
            {
                return await GetDDl();
            }

            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLGender = await listHelper.GetList(12, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLGender), DDLGender);

            var DDLNationality = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLNationality), DDLNationality);

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLQuotation = await listHelper.GetList(558, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLQuotation), DDLQuotation);

            var AllPolicy = await oPMServiceManager.OpmPolicyService.GetAll();
            var deptPolicy = AllPolicy.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLOverTime = listHelper.GetFromList<long>(deptPolicy.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLOverTime), DDLOverTime);

            var deptDelay = AllPolicy.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLDelay = listHelper.GetFromList<long>(deptDelay.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLDelay), DDLDelay);

            var deptAbsence = AllPolicy.Data?.Where(d => d.TypeId == 3 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLAbsence = listHelper.GetFromList<long>(deptAbsence.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLAbsence), DDLAbsence);

            var AllCity = await mainServiceManager.SysCitesService.GetAll();
            var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            var DDLCity = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = lang == 1 ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCity), DDLCity);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.BranchId ?? 0);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: filter.CurrencyId ?? 0, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlForLocation(bool hasDefault = true, string defaultText = "all", long locationId = 0)
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLGender = await listHelper.GetList(12, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLGender), DDLGender);

            var DDLNationality = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLNationality), DDLNationality);

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLQuotation = await listHelper.GetList(558, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLQuotation), DDLQuotation);






            var AllPolicy = await oPMServiceManager.OpmPolicyService.GetAll();
            var deptPolicy = AllPolicy.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLOverTime = listHelper.GetFromList<long>(deptPolicy.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLOverTime), DDLOverTime);

            var deptDelay = AllPolicy.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLDelay = listHelper.GetFromList<long>(deptDelay.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLDelay), DDLDelay);

            var deptAbsence = AllPolicy.Data?.Where(d => d.TypeId == 3 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLAbsence = listHelper.GetFromList<long>(deptAbsence.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLAbsence), DDLAbsence);



            var AllCity = await mainServiceManager.SysCitesService.GetAll();
            var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            var DDLCity = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = lang == 1 ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCity), DDLCity);


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: locationId);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);



            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);

            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(OpmTransactionsItemDto model, bool hasDefault = true, string defaultText = "all")
        {
            if (model == null)
            {
                return await GetDDl();
            }
            int lang = session.Language;
            var ddlvm = new DDLViewModel();


            var DDLGender = await listHelper.GetList(12, selectedValue: model.GenderId ?? 0, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLGender), DDLGender);

            var DDLNationality = await listHelper.GetList(40, selectedValue: model.NationalityId ?? 0, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLNationality), DDLNationality);


            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);


            var AllPolicy = await oPMServiceManager.OpmPolicyService.GetAll();
            var deptPolicy = AllPolicy.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLOverTime = listHelper.GetFromList<long>(deptPolicy.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLOverTime), DDLOverTime);

            var deptDelay = AllPolicy.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLDelay = listHelper.GetFromList<long>(deptDelay.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLDelay), DDLDelay);

            var deptAbsence = AllPolicy.Data?.Where(d => d.TypeId == 3 && d.IsDeleted == false) ?? new List<OpmPolicyDto>();
            var DDLAbsence = listHelper.GetFromList<long>(deptAbsence.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLAbsence), DDLAbsence);



            var AllCity = await mainServiceManager.SysCitesService.GetAll();
            var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            var DDLCity = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = lang == 1 ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCity), DDLCity);


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var DDLCurrencys = listHelper.GetFromList<int>(deCurrency.Select(s => new DDListItem<int> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: model.CurrencyId ?? 0, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithLocation(OpmTransactionsLocationDto model, bool hasDefault = true, string defaultText = "all")
        {
            if (model == null)
            {
                return await GetDDl();
            }
            int lang = session.Language;
            var ddlvm = new DDLViewModel();

            var AllCity = await mainServiceManager.SysCitesService.GetAll();
            var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            var DDLCity = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = lang == 1 ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCity), DDLCity);


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [HttpGet]
        public async Task<IActionResult> GetTotalView()
        {
            setErrors();
            //await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                return PartialView("_TotalView", new SalTransactionDto());
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_TotalView", new SalTransactionDto());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTotalViewInEdit()
        {
            setErrors();
            //await GetDDl(hasDefault: true, defaultText: "choose");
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



        [HttpPost]
        public async Task<IActionResult> DeleteItem(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            items.Remove(itemToRemove);
                            session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems, items);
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

        [HttpPost]
        public async Task<IActionResult> DeleteItemInEdit(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            items.Remove(itemToRemove);

                            //make it isdeleted and save it again
                            //in partial view if isdeleted => not show, in service if isdeletes => update it in DB
                            if (itemToRemove.Id > 0)
                            {
                                var deletedItem = new OpmTransactionsItemDto() { Id = itemToRemove.Id, IsDeleted = true };
                                items.Add(deletedItem);
                            }
                            session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems, items);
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

        // [NonAction]

        public async Task<decimal> GetExchangeRateValue(long? ID)
        {
            try
            {
                var dataTemp = await mainServiceManager.SysExchangeRateService.GetAll(x => x.CurrencyFromID == ID);
                if (dataTemp.Succeeded)
                {
                    var data = dataTemp.Data.OrderBy(S => S.ExchangeDate).FirstOrDefault();
                    if (data != null)
                    {
                        return (data.ExchangeRate ?? 0);
                    }
                }

                return 0;

            }
            catch (Exception)
            {
                return 0;
            }
        }
        public async Task<IActionResult> GetLocationDataold(long ID)
        {
            var dataTemp = await mainServiceManager.SysDepartmentService.GetById(ID);
            // var locationData = (dataTemp.Data.Latitude && dataTemp.Data.Longitude) ?? 0;
            var Data = dataTemp.Data;
            return Json(Data);
        }


        public async Task<IActionResult> GetLocationData(long ID)
        {
            var dataTemp = await mainServiceManager.SysDepartmentService.GetById(ID);

            //if (dataTemp != null && dataTemp.Data != null)
            //{
            //    var latitude = dataTemp.Data.Latitude;
            //    var longitude = dataTemp.Data.Longitude;

            var responseData = new
            {
                Latitude = "Bass3232",
                Longitude = "32466767"
            };

            return Json(responseData);
            //}
            //else
            //{
            //    // يمكنك التعامل مع حالة عدم وجود البيانات هنا
            //    return Json(null);
            //}
        }




        //==============Items_Add=======

        #region "Items_Add"

        [HttpPost]
        public async Task<IActionResult> ItemsAdd(OpmTransactionsItemDto obj)
        {
            var ddl = await GetDDlWithDefault(obj);
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_AddItems", obj);
                    }
                    var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems);

                    if (Items == null)
                    {
                        Items = new List<OpmTransactionsItemDto>();
                    }
                    obj.IncreasId = Items.Count + 1;
                    obj.IsDeleted = false;
                    obj.GenderName = "";
                    obj.Total = (((obj.Salary ?? 0) * (obj.Qty ?? 0)) - (obj.DiscountAmount ?? 0));
                    Items.Add(obj);
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems, Items);
                }
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_AddItems", obj);
            }

            return PartialView("_AddItems");
        }

        [HttpPost]
        public async Task<IActionResult> ItemsAddInEdit(OpmTransactionsItemDto obj)
        {
            setErrors();
            var ddl = await GetDDlWithDefault(obj);
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_EditItems", obj);
                    }
                    var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems);
                    if (Items == null)
                    {
                        Items = new List<OpmTransactionsItemDto>();
                    }
                    obj.IncreasId = Items.Count + 1;
                    obj.IsDeleted = false;
                    obj.GenderName = "";
                    obj.Total = (((obj.Salary ?? 0) * (obj.Qty ?? 0)) - (obj.DiscountAmount ?? 0));
                    Items.Add(obj);
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems, Items);
                }
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_EditItems", obj);
            }

            return PartialView("_EditItems");
        }


        [HttpPost]
        public async Task<IActionResult> ItemsUpdate(long Id, int JobCatagoriesId, int NationalityId, int GenderId, decimal Qty, decimal WorkHours, decimal Salary, int OverTime, int Absence, int Delay, string Description)



        {
            //setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems);
                    if (Items != null)
                    {
                        var itemToRemove = Items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {


                            foreach (var item in Items)
                            {
                                if (item.IncreasId == Id)
                                {
                                    item.JobCatagoriesId = JobCatagoriesId;
                                    item.NationalityId = NationalityId;
                                    item.GenderId = GenderId;
                                    item.Qty = Qty;
                                    item.WorkHours = WorkHours;
                                    item.Salary = Salary;
                                    item.Total = (Salary) * (Qty);
                                    item.OverTimePolicy = OverTime;
                                    item.AbsencePolicy = Absence;
                                    item.LatePolicy = Delay;
                                    item.Description = Description;

                                }

                            }

                            session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems, Items);


                        }
                    }
                }
                else
                {
                    TempData["itemsError"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_EditItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_EditItems");
            }
        }
        public async Task<IActionResult> ItemsUpdateAdd(long Id, int JobCatagoriesId, int NationalityId, int GenderId, decimal Qty, decimal WorkHours, decimal Salary, int OverTime, int Absence, int Delay, string Description)



        {
            //setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems);
                    if (Items != null)
                    {
                        var itemToRemove = Items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {


                            foreach (var item in Items)
                            {
                                if (item.IncreasId == Id)
                                {
                                    item.JobCatagoriesId = JobCatagoriesId;
                                    item.NationalityId = NationalityId;
                                    item.GenderId = GenderId;
                                    item.Qty = Qty;
                                    item.WorkHours = WorkHours;
                                    item.Salary = Salary;
                                    item.Total = (Salary) * (Qty);
                                    item.OverTimePolicy = OverTime;
                                    item.AbsencePolicy = Absence;
                                    item.LatePolicy = Delay;
                                    item.Description = Description;
                                }

                            }

                            session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems, Items);


                        }
                    }
                }
                else
                {
                    TempData["itemsError"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_AddItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_AddItems");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ItemsUpdatesession()
        {
            //setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems);
                if (Items != null)
                {
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems, Items);

                }

                return PartialView("_EditItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_EditItems");
            }
        }
        public async Task<IActionResult> ItemsUpdatesession4Add()
        {
            //setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems);
                if (Items != null)
                {
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems, Items);

                }

                return PartialView("_AddItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_AddItems");
            }
        }

        #endregion "Items_Add"


        [HttpGet]
        public async Task<IActionResult> GetLocationsView(long Id)
        {
            setErrors();
            await GetDDlForLocation(hasDefault: true, defaultText: "choose", locationId: Id);
            try
            {
                if (Id != 0)
                {
                    var getDept = await mainServiceManager.SysDepartmentService.GetById(Id);
                    if (getDept.Succeeded && getDept.Data != null)
                    {
                        var dept = getDept.Data;
                        var cityName = "";
                        var getCity = await mainServiceManager.SysCitesService.GetOne(c => c.CityID == Convert.ToInt64(dept.CityId));
                        if (getCity.Succeeded && getCity.Data != null)
                        {
                            cityName = getCity.Data.CityName ?? "";
                        }
                        var locationDto = new OpmTransactionsLocationDto
                        {
                            Id = dept.Id,
                            Address = dept.Address,
                            CityId = dept.CityId,
                            ContactPerson = dept.ContactPerson,
                            Latitude = dept.Latitude,
                            Longitude = dept.Longitude,
                            CityName = cityName,
                            LocationName = dept.Name
                        };
                        return PartialView("_AddProject_Location", locationDto);
                    }
                }
                TempData["locationError"] = localization.GetMessagesResource("NoLocationFound");
                return PartialView("_AddProject_Location", new OpmTransactionsLocationDto());
            }
            catch (Exception ex)
            {
                TempData["locationError"] = $"Exp: {ex.Message}";
                return PartialView("_AddProject_Location", new OpmTransactionsLocationDto());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLocationsViewInEdit(long Id)
        {
            setErrors();
            await GetDDlForLocation(hasDefault: true, defaultText: "choose", locationId: Id);
            try
            {
                if (Id != 0)
                {
                    var getDept = await mainServiceManager.SysDepartmentService.GetById(Id);
                    if (getDept.Succeeded && getDept.Data != null)
                    {
                        var dept = getDept.Data;
                        var cityName = "";
                        var getCity = await mainServiceManager.SysCitesService.GetOne(c => c.CityID == Convert.ToInt64(dept.CityId));
                        if (getCity.Succeeded && getCity.Data != null)
                        {
                            cityName = getCity.Data.CityName ?? "";
                        }
                        var locationDto = new OpmTransactionsLocationDto
                        {
                            Id = dept.Id,
                            Address = dept.Address,
                            CityId = dept.CityId,
                            ContactPerson = dept.ContactPerson,
                            Latitude = dept.Latitude,
                            Longitude = dept.Longitude,
                            CityName = cityName,
                            LocationName = dept.Name

                        };
                        return PartialView("_EditProject_Location", locationDto);
                    }
                }
                TempData["locationError"] = localization.GetMessagesResource("NoLocationFound");
                return PartialView("_EditProject_Location", new OpmTransactionsLocationDto());
            }
            catch (Exception ex)
            {
                TempData["locationError"] = $"Exp: {ex.Message}";
                return PartialView("_EditProject_Location", new OpmTransactionsLocationDto());
            }
        }

        [HttpPost]
        public async Task<IActionResult> LocationAdd(OpmTransactionsLocationDto obj)
        {
            //setErrors();
            var ddl = await GetDDlWithLocation(obj);

            decimal? Qty = 0;
            decimal? LocationQty = 0;
            var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.AddSalTransactionItems);
            if (Items != null)
            {
                foreach (var itmes in Items)
                {
                    Qty += itmes.Qty;
                }
            }

            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_AddProject_Location", obj);
                    }
                    var Location = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation);
                    if (Location == null)
                    {
                        Location = new List<OpmTransactionsLocationDto>();
                    }
                    else
                    {
                        foreach (var Locationitme in Location)
                        {
                            LocationQty += Locationitme.Qty;
                        }
                    }
                    if ((LocationQty + obj.Qty) > Qty)
                    {
                        TempData["locationError"] = " لايمكن الاضافة  لان العدد في المواقع اكبر من الكمية في البنود ";
                        return PartialView("_AddProject_Location", obj);
                    }

                    var chkExist = Location.Find(l => l.LocationId == obj.LocationId && l.IsDeleted == false);
                    if (chkExist != null)
                    {
                        obj.Qty += chkExist.Qty;
                        Location.Remove(chkExist);
                    }

                    obj.IncreasId = Location.Count + 1;
                    obj.IsDeleted = false;
                    Location.Add(obj);
                    session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation, Location);
                }
            }
            catch (Exception ex)
            {
                TempData["testError"] = $"Exp: {ex.Message}";
                return PartialView("_AddProject_Location", obj);
            }
            return PartialView("_AddProject_Location");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLocation(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var locations = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation);
                    if (locations != null)
                    {
                        var itemToRemove = locations.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            locations.Remove(itemToRemove);
                            session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.AddSalTransactionLocation, locations);
                            return PartialView("_AddProject_Location");
                        }
                    }
                }

                TempData["locationError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_AddProject_Location");
            }
            catch (Exception ex)
            {
                TempData["locationError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_AddProject_Location");
            }

        }

        [HttpPost]
        public async Task<IActionResult> LocationAddInEdit(OpmTransactionsLocationDto obj)
        {
            setErrors();
            var ddl = await GetDDlWithLocation(obj);

            decimal? Qty = 0;
            decimal? LocationQty = 0;
            var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.EditSalTransactionItems);
            if (Items != null)
            {
                foreach (var itmes in Items.Where(X => X.IsDeleted == false))
                {
                    Qty += itmes.Qty;
                }
            }
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_EditProject_Location", obj);
                    }
                    var Location = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation);
                    if (Location == null)
                    {
                        Location = new List<OpmTransactionsLocationDto>();
                    }
                    else
                    {
                        foreach (var Locationitme in Location.Where(X => X.IsDeleted == false))
                        {
                            LocationQty += Locationitme.Qty;
                        }
                    }
                    if ((LocationQty + obj.Qty) > Qty)
                    {
                        TempData["locationError"] = " لايمكن الاضافة  لان العدد في المواقع اكبر من الكمية في البنود ";
                        return PartialView("_EditProject_Location", obj);
                    }

                    var chkExist = Location.Find(l => l.LocationId == obj.LocationId && l.IsDeleted == false);
                    if (chkExist != null)
                    {
                        obj.Qty += chkExist.Qty;
                        Location.Remove(chkExist);
                    }
                    obj.IncreasId = Location.Count + 1;
                    obj.IsDeleted = false;
                    Location.Add(obj);
                    session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation, Location);
                }
            }
            catch (Exception ex)
            {
                TempData["testError"] = $"Exp: {ex.Message}";
                return PartialView("_EditProject_Location", obj);
            }

            return PartialView("_EditProject_Location");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLocationInEdit(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var locations = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation);
                    if (locations != null)
                    {
                        var locationToRemove = locations.FirstOrDefault(x => x.IncreasId == Id);
                        if (locationToRemove != null)
                        {
                            locations.Remove(locationToRemove);

                            if (locationToRemove.Id > 0)
                            {
                                var deletedItem = new OpmTransactionsLocationDto() { Id = locationToRemove.Id, IsDeleted = true };
                                locations.Add(deletedItem);
                            }
                            session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.EditSalTransactionLocation, locations);
                            return PartialView("_EditProject_Location");
                        }

                    }
                }

                TempData["locationError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_EditProject_Location");
            }
            catch (Exception ex)
            {
                TempData["locationError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_EditProject_Location");
            }

        }



        #region =====Reports Methods

        public async Task<IActionResult> QuotationReport(SalTransactionDto filter)
        {
            var chk = await permission.HasPermission(2027, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());

            await GetDDlSelected(filter, true, "all");

            try
            {
                var res = await QuotationDataFilter(filter, 7);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("QuotationReport", model);
                }
                model.ListModel = res.ToList();
                if (!model.ListModel.Any())
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                return View("QuotationReport", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("QuotationReport", model);
            }
        }

        [NonAction]
        public async Task<IQueryable<SalTransactionsVw>?> QuotationDataFilter(SalTransactionDto filter, int TransTypeId)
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
                        res = res.Where(s => s.RecipientName != null && s.RecipientName.Contains(filter.CustomerName));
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

        [HttpPost]
        public async Task<IActionResult> QuotationExcel(SalTransactionDto filter, string format = ExportFormat.Excel)
        {
            await GetDDlSelected(filter, true, "all");
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());
            try
            {
                var res = await QuotationDataFilter(filter, 7);
                if (res != null && res.Count() > 0)
                {
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            using (var package = new ExcelPackage())
                            {
                                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                                int row = 1; // Starting row for data

                                // Add title to the file
                                string title = "تقرير عروض الأسعار";
                                worksheet.Cells[row, 1].Value = title;
                                worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                                worksheet.Cells[row, 1].Style.Font.Bold = true;
                                worksheet.Cells[row, 1].Style.Font.Size = 14;
                                worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                row++;

                                // Insert table headers
                                var headers = new List<string>
                    {
                        localization.GetSALResource("QQuotationNo"),
                        localization.GetSALResource("QQuotationDate"),
                        localization.GetCoreResource("Quotationexpirationdate"),
                        localization.GetSALResource("Customer"),
                        localization.GetSALResource("SupplyDate"),
                        localization.GetPMResource("SupplyDuration"),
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
                                    worksheet.Cells[row, 3].Value = item.ExpirationDate;

                                    worksheet.Cells[row, 4].Value = item.RecipientName;

                                    worksheet.Cells[row, 5].Value = item.DeliveryDate;
                                    worksheet.Cells[row, 6].Value = item.DeliveryTerm;

                                    worksheet.Cells[row, 7].Value = string.Format("{0:N2}", item.Subtotal);

                                    row++;


                                    SumSubtotal += item.Subtotal ?? 0;
                                }

                                // Calculate balance


                                // Insert the totals row
                                worksheet.Cells[row, 6].Value = "Total";
                                worksheet.Cells[row, 7].Value = string.Format("{0:N2}", SumSubtotal);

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

                                var fileName = $"QuotationReport-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                return File(stream, contentType, fileName);
                            }
                    }

                    model.ListModel = res.ToList();
                    return View("QuotationReport", model);
                }

                return View("QuotationReport", model);
            }
            catch (Exception exp)
            {

                TempData.AddErrorMessage($"{exp.Message}");
                return View("QuotationReport", model);
            }
        }

        #endregion



        [HttpPost]
        #region "transactions_Excel"

        [HttpPost]
        public async Task<IActionResult> ExportExcel(SalTransactionDto filter, string format = ExportFormat.Excel)
        {
            await GetDDlSelected(filter, true, "all");
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());
            int lang = session.Language;

            try
            {
                var res = await Filter(filter, 7);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // Starting row for data

                            // Add title to the file
                            string title = "عروض الأسعار";
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetSALResource("QQuotationNo"),
                        localization.GetSALResource("QQuotationDate"),
                        localization.GetCoreResource("Quotationexpirationdate"),
                        localization.GetSALResource("Customer"),
                        localization.GetSALResource("SupplyDate"),
                        localization.GetPMResource("SupplyDuration"),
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
                                worksheet.Cells[row, 3].Value = item.ExpirationDate;

                                worksheet.Cells[row, 4].Value = item.RecipientName;

                                worksheet.Cells[row, 5].Value = item.DeliveryDate;
                                worksheet.Cells[row, 6].Value = item.DeliveryTerm;

                                worksheet.Cells[row, 7].Value = string.Format("{0:N2}", item.Subtotal);

                                row++;


                                SumSubtotal += item.Subtotal ?? 0;
                            }

                            // Calculate balance


                            // Insert the totals row
                            worksheet.Cells[row, 6].Value = "Total";
                            worksheet.Cells[row, 7].Value = string.Format("{0:N2}", SumSubtotal);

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

                            var fileName = $"SalTransaction-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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

        #region ==================== Print Quotations ============================
        public async Task<IActionResult> PrintIndex(SalTransactionDto filter)
        {
            var chk = await permission.HasPermission(1961, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());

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

                    var res = await Filter(filter, 7);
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

        public async Task<ActionResult> PrintQuotation(string encId, int Report)
        {
            long InvoiceId = 0;
            try
            {
                var chk = await permission.HasPermission(1961, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("Add");
                }
                InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("Add");
                }
                //-----------------------------
                var url = await configurationHelper.GetValue(266);
                //-----------------------------مقدمة عرض السعر
                var intro = await configurationHelper.GetValue(317);
                //-----------------------------مقدمة  تفاصيل العرض

                var introductionDetails = await configurationHelper.GetValue(319);

                //get invoice data
                var invoice = await salServiceManager.SalTransactionService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmTransactionsItemService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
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

                                foreach (var item in invoiceDetails.Data)
                                {
                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    //TotalWithVat += item.Net;

                                    var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    item.JobCatagoriesName = jobName.Data;

                                    var nationalityName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.NationalityId && c.CatagoriesId == 40 && c.Isdel == false);
                                    item.NationalityName = nationalityName.Data;
                                }
                                string EmpCode = "";
                                var userdata = await mainServiceManager.SysUserService.GetOneVW(c => c.UserId == session.UserId);
                                if (userdata.Succeeded)
                                {
                                    EmpCode = userdata.Data.EmpCode;
                                }
                                string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);

                                string fileStamp = facilityt.Data.Stamp;
                              
                                string facilitytStamp = "";
                                if (!string.IsNullOrEmpty(fileStamp))
                                {
                                    facilitytStamp = fileStamp.Replace("~", "");
                                }
                                string EmpCodePrint = "";
                                string EmpName = "";
                                string EmpTitle = "";

                                EmpCodePrint = await configurationHelper.GetValue(318, session.FacilityId);
                                EmpCodePrint = await configurationHelper.GetValue(318, session.FacilityId);
                                if (!string.IsNullOrEmpty(EmpCodePrint))
                                {

                                    var Empdata = await hrServiceManager.HrEmployeeService.GetOneVW(c => c.EmpId == EmpCodePrint);
                                    if (Empdata.Succeeded)
                                    {
                                        if (session.Language == 1)
                                        {
                                            EmpName = Empdata.Data.EmpName;
                                            var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                            if (Title.Succeeded)
                                            {
                                                EmpTitle = Title.Data.Name;
                                            }

                                        }
                                        else
                                        {
                                            EmpName = Empdata.Data.EmpName2;
                                            var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                            if (Title.Succeeded)
                                            {
                                                if (session.Language == 1)
                                                {
                                                    EmpTitle = Title.Data.Name;
                                                }
                                                else
                                                {
                                                    EmpTitle = Title.Data.Name2;
                                                }

                                            }

                                        }

                                    }
                                }
                                else
                                {
                                    var Empdata = await hrServiceManager.HrEmployeeService.GetOneVW(c => c.Id == session.GetData<SysUser>("user").EmpId);

                                    var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                    if (Title.Succeeded)
                                    {
                                        EmpTitle = Title.Data.Name;
                                    }

                                    EmpName = session.GetData<SysUser>("user").UserFullname;

                                }
                                //----------------------------------------بيانات اتصال في العميل
                                //var CustomerContactdata = await mainServiceManager.SysCustomerContactService.GetAll(c => c.CusId == invoice.Data.CustomerId && c.IsDeleted == false);
                                //string CusContactName = "";
                                //string CusContactMobile = "";
                                //string CusContactPhone = "";
                                //string CusContactAddress = "";
                                //string CusContactJobName = "";
                                //string CusContactJobAddress = "";
                                //string CusContactEmail = "";

                                //if (CustomerContactdata.Succeeded && CustomerContactdata.Data.Count() > 0)
                                //{
                                //    var CustomerContact = CustomerContactdata.Data.FirstOrDefault();

                                //    CusContactName = CustomerContact.Name;
                                //    CusContactMobile = CustomerContact.Mobile;
                                //    CusContactPhone = CustomerContact.Phone;
                                //    CusContactJobName = CustomerContact.JobName;
                                //    CusContactJobAddress = CustomerContact.JobAddress;
                                //    CusContactEmail = CustomerContact.Email;
                                //}

                                PrintQuotationVM obj = new PrintQuotationVM()
                                {
                                    FacilityName = facilityt.Data.FacilityName ?? "",
                                    FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                                    FacilityAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName,
                                    FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                                    FacilityLogoPrint = facilityt.Data.LogoPrint ?? "",
                                    introduction = intro ?? "",
                                    introductionDetails = introductionDetails,
                                    FacilityLogo = url + "/images/" + facilityt.Data.LogoPrint,
                                    FacilityStamp = Facilityurl + facilitytStamp,

                                    QrCode = Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),
                                    PrintFooter = url + "/images/" + facilityt.Data.ImgFooter,
                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DueDate = invoice.Data.DueDate,
                                    UserNameTitle = EmpTitle,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    // CustomerAddress = customer.Data.Address ?? customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    CustomerAddress = customer.Data.Address,
                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = EmpCode,
                                    UserName = EmpName,
                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = TotalWithVat,
                                    InvoiceDetails = invoiceDetails.Data.ToList(),
                                    DeliveryTerm = invoice.Data.DeliveryTerm,
                                    Notes = invoice.Data.Notes,
                                    AdditionalCondition = invoice.Data.ConditionsAddition,
                                    DocumentNote = invoice.Data.DocumentNote,
                                    PaymentTerms = invoice.Data.PaymentTerms,
                                    DeliveryDate = invoice.Data.DeliveryDate,
                                    //-------------بيانات اتصال بالعميل
                                    CusContactName = customer.Data.CustomerName,
                                    CusContactMobile = customer.Data.CustomerMobile,
                                    CusContactPhone = customer.Data.Phone,
                                    CusContactAddress = customer.Data.Address,
                                    CusContactJobName = customer.Data.JobName,
                                    CusContactJobAddress = customer.Data.JobAddress,
                                    CusContactEmail = customer.Data.Email,
                                };

                                string quotIncludes = invoice.Data.QuotationIncludes ?? "";
                                if (!string.IsNullOrEmpty(quotIncludes))
                                {
                                    var quotIncludesArr = quotIncludes.Split(',');
                                    var quotIncludesEN = quotIncludes.Split(',');
                                    var getQuts = await mainServiceManager.SysLookupDataService.GetAll(x => x.CatagoriesId == 558);
                                    if (getQuts.Succeeded)
                                    {
                                        foreach (var item in getQuts.Data)
                                        {
                                            if (quotIncludesArr.Contains(item.Code.ToString()))
                                                obj.QuotIncludes.Add(item.Name ?? "");

                                            if (quotIncludesEN.Contains(item.Code.ToString()))
                                                obj.QuotIncludesEN.Add(item.Name2 ?? "");
                                        }
                                    }
                                }

                                //var projectId = await mainServiceManager.SysDepartmentService.GetOne(d => d.ProjectId, d => d.CustomerID != null && d.CustomerID == customer.Data.Id && d.IsDeleted == false);
                                //if (projectId.Data > 0)
                                //{
                                //    var projectName = await pmServiceManager.PMProjectsService.GetOne(p => p.Name, p => p.Id == projectId.Data && p.IsDeleted == false);
                                //    if (!string.IsNullOrEmpty(projectName.Data))
                                //    {
                                //        obj.CustomerProject = projectName.Data;
                                //    }
                                //}

                                var qoutLocations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(l => l.IsDeleted == false && l.TransactionId == invoice.Data.Id);
                                if (qoutLocations.Succeeded)
                                {
                                    foreach (var location in qoutLocations.Data)
                                    {
                                        var locationName = await mainServiceManager.SysDepartmentService.GetOne(d => d.Name, d => d.Id == location.LocationId);
                                        if (locationName.Succeeded && locationName.Data != null)
                                        {
                                            if (!string.IsNullOrEmpty(obj.CustomerProject))
                                                obj.CustomerProject += " - " + locationName.Data;
                                            else
                                                obj.CustomerProject += locationName.Data;
                                        }
                                    }
                                }
                                if (Report == 1 || Report == 0)
                                    return View(obj);
                                else
                                    return View("PrintEditQuotationReport2", obj);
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

        public async Task<ActionResult> PrintEditQuotation(string encId,int Report)
        {
            long InvoiceId = 0;
            try
            {
                var chk = await permission.HasPermission(1961, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("Index");
                }
                InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("Index");
                }
                //-----------------------------
                var url = await configurationHelper.GetValue(266);
                //-----------------------------مقدمة عرض السعر
                var intro = await configurationHelper.GetValue(317);
                //-----------------------------مقدمة  تفاصيل العرض

                var introductionDetails = await configurationHelper.GetValue(319);

                //get invoice data
                var invoice = await salServiceManager.SalTransactionService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmTransactionsItemService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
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

                                foreach (var item in invoiceDetails.Data)
                                {
                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    //TotalWithVat += item.Net;

                                    var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    item.JobCatagoriesName = jobName.Data;

                                    var nationalityName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.NationalityId && c.CatagoriesId == 40 && c.Isdel == false);
                                    item.NationalityName = nationalityName.Data;
                                }
                                string EmpCode = "";
                                var userdata = await mainServiceManager.SysUserService.GetOneVW(c => c.UserId == session.UserId);
                                if (userdata.Succeeded)
                                {
                                    EmpCode = userdata.Data.EmpCode;
                                }
                                string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);

                                string fileStamp = facilityt.Data.Stamp;
                                string facilitytStamp = "";
                                if (!string.IsNullOrEmpty(fileStamp))
                                {
                                     facilitytStamp = fileStamp.Replace("~", "");
                                }
                              
                                string EmpCodePrint = "";
                                string EmpName = "";
                                string EmpTitle = "";
                                EmpCodePrint = await configurationHelper.GetValue(318, session.FacilityId);
                                if (!string.IsNullOrEmpty(EmpCodePrint))
                                {

                                    var Empdata = await hrServiceManager.HrEmployeeService.GetOneVW(c => c.EmpId == EmpCodePrint);
                                    if (Empdata.Succeeded)
                                    {
                                        if (session.Language == 1)
                                        {
                                            EmpName = Empdata.Data.EmpName;
                                            var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                            if (Title.Succeeded)
                                            {
                                                EmpTitle = Title.Data.Name;
                                            }

                                        }
                                        else
                                        {
                                            EmpName = Empdata.Data.EmpName2;
                                            var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                            if (Title.Succeeded)
                                            {
                                                if (session.Language == 1)
                                                {
                                                    EmpTitle = Title.Data.Name;
                                                }
                                                else
                                                {
                                                    EmpTitle = Title.Data.Name2;
                                                }

                                            }

                                        }

                                    }
                                }
                                else
                                {
                                    var Empdata = await hrServiceManager.HrEmployeeService.GetOneVW(c => c.Id == session.GetData<SysUser>("user").EmpId);

                                    var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                    if (Title.Succeeded)
                                    {
                                        EmpTitle = Title.Data.Name;
                                    }

                                    EmpName = session.GetData<SysUser>("user").UserFullname;

                                }
                                //----------------------------------------بيانات اتصال في العميل
                                //var CustomerContactdata = await mainServiceManager.SysCustomerContactService.GetAll(c => c.CusId == invoice.Data.CustomerId && c.IsDeleted == false);
                                //string CusContactName = "";
                                //string CusContactMobile = "";
                                //string CusContactPhone = "";
                                //string CusContactAddress = "";
                                //string CusContactJobName = "";
                                //string CusContactJobAddress = "";
                                //string CusContactEmail = "";

                                //if (CustomerContactdata.Succeeded && CustomerContactdata.Data.Count()>0) {
                                //    var CustomerContact = CustomerContactdata.Data.FirstOrDefault();

                                //    CusContactName = CustomerContact.Name;
                                //    CusContactMobile = CustomerContact.Mobile;
                                //    CusContactPhone = CustomerContact.Phone;
                                //    CusContactJobName = CustomerContact.JobName;
                                //    CusContactJobAddress = CustomerContact.JobAddress;
                                //    CusContactEmail = CustomerContact.Email;
                                //}

                                PrintQuotationVM obj = new PrintQuotationVM()
                                {
                                    FacilityName = facilityt.Data.FacilityName ?? "",
                                    FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                                    FacilityAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName,
                                    FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                                    FacilityLogoPrint = facilityt.Data.LogoPrint ?? "",
                                    introduction= intro??"",
                                    introductionDetails= introductionDetails,
                                    FacilityLogo = url + "/images/" + facilityt.Data.LogoPrint,
                                    FacilityStamp=Facilityurl+ facilitytStamp,
                                   
                                    QrCode = Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),
                                    PrintFooter= url + "/images/" + facilityt.Data.ImgFooter,
                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DueDate = invoice.Data.DueDate,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    // CustomerAddress = customer.Data.Address ?? customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    CustomerAddress = customer.Data.Address,
                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = EmpCode,
                                    UserName = EmpName,
                                    UserNameTitle = EmpTitle,
                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = TotalWithVat,
                                    InvoiceDetails = invoiceDetails.Data.ToList(),
                                    DeliveryTerm = invoice.Data.DeliveryTerm,
                                    Notes = invoice.Data.Notes,
                                    AdditionalCondition = invoice.Data.ConditionsAddition,
                                    DocumentNote = invoice.Data.DocumentNote,
                                    PaymentTerms = invoice.Data.PaymentTerms,
                                    DeliveryDate = invoice.Data.DeliveryDate,
                                    //-------------بيانات اتصال بالعميل
                                     CusContactName = customer.Data.CustomerName,
                                    CusContactMobile = customer.Data.CustomerMobile,
                                    CusContactPhone = customer.Data.Phone,
                                    CusContactAddress = customer.Data.Address,
                                    CusContactJobName = customer.Data.JobName,
                                    CusContactJobAddress = customer.Data.JobAddress,
                                    CusContactEmail = customer.Data.Email,
                                };

                                string quotIncludes = invoice.Data.QuotationIncludes ?? "";
                                if (!string.IsNullOrEmpty(quotIncludes))
                                {
                                    var quotIncludesArr = quotIncludes.Split(',');
                                    var quotIncludesEN = quotIncludes.Split(',');
                                    var getQuts = await mainServiceManager.SysLookupDataService.GetAll(x => x.CatagoriesId == 558);
                                    if (getQuts.Succeeded)
                                    {
                                        foreach (var item in getQuts.Data)
                                        {
                                            if (quotIncludesArr.Contains(item.Code.ToString()))
                                                obj.QuotIncludes.Add(item.Name ?? "");

                                            if (quotIncludesEN.Contains(item.Code.ToString()))
                                                obj.QuotIncludesEN.Add(item.Name2 ?? "");
                                        }
                                    }
                                }

                                //var projectId = await mainServiceManager.SysDepartmentService.GetOne(d => d.ProjectId, d => d.CustomerID != null && d.CustomerID == customer.Data.Id && d.IsDeleted == false);
                                //if (projectId.Data > 0)
                                //{
                                //    var projectName = await pmServiceManager.PMProjectsService.GetOne(p => p.Name, p => p.Id == projectId.Data && p.IsDeleted == false);
                                //    if (!string.IsNullOrEmpty(projectName.Data))
                                //    {
                                //        obj.CustomerProject = projectName.Data;
                                //    }
                                //}

                                var qoutLocations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(l => l.IsDeleted == false && l.TransactionId == invoice.Data.Id);
                                if (qoutLocations.Succeeded)
                                {
                                    foreach (var location in qoutLocations.Data)
                                    {
                                        var locationName = await mainServiceManager.SysDepartmentService.GetOne(d => d.Name, d => d.Id == location.LocationId);
                                        if (locationName.Succeeded && locationName.Data != null)
                                        {
                                            if (!string.IsNullOrEmpty(obj.CustomerProject))
                                                obj.CustomerProject += " - " + locationName.Data;
                                            else
                                                obj.CustomerProject += locationName.Data;
                                        }
                                    }
                                }
                                if (Report==1||Report==0)
                                    return View(obj);
                                else
                                    return View("PrintEditQuotationReport2",obj);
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


        #endregion

        public async Task<IActionResult> PrintReportData(SalTransactionDto filter)
        {
            var chk = await permission.HasPermission(2027, PermissionType.Print);
            if (!chk)  
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());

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

                    var res = await Filter(filter, 7);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                        return View("PrintReportData", model);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                }

                return View("PrintReportData", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("PrintReportData", model);
            }
        }

        #region "transactions_Copies"
        public async Task<IActionResult> AddCopies(string encId)
        {
            setErrors();
            var chk = await permission.HasPermission(1961, PermissionType.Edit);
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
                var getItem = await salServiceManager.SalTransactionService.GetForUpdate<SalTransactionEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {

                    var editItem = mapper.Map<SalTransactionDto>(getItem.Data);

                    editItem.Id = 0;
                    var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == editItem.EmpId);
                    if (employee.Succeeded && employee.Data != null)
                    {
                        editItem.EmpCode = employee.Data.EmpId;
                        editItem.EmpName = employee.Data.EmpName;
                    }

                    //get customer code, name by id from sysCustomer
                    var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 2 && c.Id == editItem.CustomerId);
                    if (customer.Succeeded && customer.Data != null)
                    {
                        editItem.CustomerCode = customer.Data.Code;
                        editItem.CustomerName = customer.Data.Name;
                    }

                    var itemsList = new List<OpmTransactionsItemDto>();

                    var items = await oPMServiceManager.OpmTransactionsItemService.GetAll(i => i.TransactionId == mainId && i.IsDeleted == false);
                    if (items.Succeeded && items.Data != null)
                    {
                        foreach (var item in items.Data)
                        {
                            item.IncreasId = (itemsList.Count + 1);
                            item.Id = 0;
                            itemsList.Add(item);
                        }
                    }
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems, itemsList);

                    //get OpmTransactionLocations
                    var locationsList = new List<OpmTransactionsLocationDto>();
                    var salLocations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(c => c.TransactionId == mainId && c.IsDeleted == false);
                    if (salLocations.Succeeded && salLocations.Data != null)
                    {
                        foreach (var item in salLocations.Data)
                        {
                            var getDept = await mainServiceManager.SysDepartmentService.GetById((long)(item.LocationId ?? 0));
                            if (getDept.Succeeded && getDept.Data != null)
                            {
                                var dept = getDept.Data;
                                var cityName = "";
                                var getCity = await mainServiceManager.SysCitesService.GetById((long)(dept.CityId ?? 0));
                                if (getCity.Succeeded && getCity.Data != null)
                                {
                                    cityName = getCity.Data.CityName ?? "";
                                }
                                var locationDto = new OpmTransactionsLocationDto
                                {
                                    Id = 0,
                                    IncreasId = (locationsList.Count + 1),
                                    TransactionId = item.TransactionId,
                                    Qty = item.Qty,
                                    Latitude = dept.Latitude,
                                    Longitude = dept.Longitude,
                                    LocationId = (int)dept.Id,
                                    LocationName = dept.Name,
                                    CityName = cityName,
                                    CityId = dept.CityId,
                                    Address = dept.Address,
                                    ContactPerson = dept.ContactPerson,
                                    IsDeleted = false

                                };

                                locationsList.Add(locationDto);
                            }
                        }
                    }
                    session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.CopiesSalTransactionLocation, locationsList);


                    //var ddl = await GetDDlWithDefault(new OpmTransactionsItemDto());
                    await GetDDl(hasDefault: false);

                    var qutList = new List<QuotationVM>();
                    var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
                    if (getQuts.Succeeded && getQuts.Data != null)
                    {
                        foreach (var item in getQuts.Data)
                        {
                            qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = false });
                        }
                    }

                    var currentQuts = editItem.QuotationIncludes ?? "";
                    var currList = currentQuts.Split(",");
                    if (!string.IsNullOrEmpty(currentQuts))
                    {
                        foreach (var d in currList)
                        {
                            foreach (var day in qutList)
                            {
                                if (day.Code == int.Parse(d))
                                {
                                    day.Selected = true;
                                    break;
                                }
                            }
                        }
                    }
                    var PaymenyTerms = await configurationHelper.GetValue(315);
                    var AdditionalTerms = await configurationHelper.GetValue(316);
                    if (!string.IsNullOrEmpty(PaymenyTerms))
                    {
                        editItem.PaymentTerms = PaymenyTerms;
                    }
                    if (!string.IsNullOrEmpty(AdditionalTerms))
                    {
                        editItem.ConditionsAddition = AdditionalTerms;
                    }
                    editItem.CustomerName = editItem.RecipientName;
                    var vm = new OpmTransactionEditVM { SalTransactionCopiesDto = editItem, QuotationList = qutList };
                    return View(vm);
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

        public async Task<IActionResult> AddCopies(OpmTransactionEditVM obj)
        {
            setErrors();
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));

            await GetDDl(hasDefault: true, defaultText: "choose");

            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            try
            {

                //--------------------الترقيم حسب النوع الاساسي
                int SysAppTypeId = 1;
                String Code = null;
                long NO = 0;
                string POSCode = Code; //--فقط للإحتفاظ برقم الكود الجاي من نقاط البيع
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
                    if (obj.SalTransactionCopiesDto.Date1 != null)
                    {
                        DateTime parsedDate = DateTime.ParseExact(obj.SalTransactionCopiesDto.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture);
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
                    var Branch = await mainServiceManager.InvestBranchService.GetOne(x => x.BranchId == obj.SalTransactionCopiesDto.BranchId);
                    if (Branch.Succeeded)
                    {
                        BranchCode = Branch.Data.BranchCode;
                    }


                    var SalNo = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.BranchId == obj.SalTransactionCopiesDto.BranchId && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2);

                    if (SalNo.Succeeded)
                    {
                        var filteredItems = SalNo.Data;
                        codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        No = codeAut;
                    }

                    if (InvnumberingYearly == true)
                    {

                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.BranchId == obj.SalTransactionCopiesDto.BranchId && x.FacilityId == session.FacilityId && x.Date1.Substring(1, 4) == obj.SalTransactionCopiesDto.Date1.Substring(1, 4));

                        if (SalNoy.Succeeded)
                        {
                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        }
                        No = codeAut;

                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
                        if (TransactionsType.Succeeded)
                        {
                            Code = TransactionsType.Data.Code + BranchCode + '-' + FinYearGregorian2 + '-' + No.ToString();
                        }
                    }
                    else
                    {
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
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
                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2 && x.Date1.Substring(1, 4) == obj.SalTransactionCopiesDto.Date1.Substring(1, 4));
                        if (SalNoy.Succeeded)
                        {
                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        }
                        No = codeAut;
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
                        if (TransactionsType.Succeeded)
                        {
                            Code = TransactionsType.Data.Code + '-' + FinYearGregorian2 + '-' + No.ToString();
                        }
                    }
                    else
                    {
                        var SalNoy = await salServiceManager.SalTransactionService.GetAll(x => x.TransTypeId == 7 && x.FacilityId == session.FacilityId && x.SysAppTypeId != 2); //--استبعاد الترقيم الجالي من نقاط البيع
                        if (SalNoy.Succeeded)
                        {
                            var filteredItems = SalNoy.Data;
                            codeAut = filteredItems.Select(t => Convert.ToInt64(t.No)).DefaultIfEmpty(0).Max() + 1;
                        }
                        No = codeAut;
                        var TransactionsType = await salServiceManager.SalTransactionsTypeService.GetOne(x => x.Id == 7);
                        if (TransactionsType.Succeeded)
                        {
                            Code = TransactionsType.Data.Code + '-' + No.ToString();
                        }
                    }
                }


                //======/*==*/=============
                obj.SalTransactionCopiesDto.Code = Code;
                obj.SalTransactionCopiesDto.No = No;
                obj.SalTransactionCopiesDto.Id = 0;


                var quts = "";
                if (obj.QuotationList != null)
                {
                    foreach (var qt in obj.QuotationList)
                    {
                        if (qt != null && qt.Selected)
                        {
                            if (!string.IsNullOrEmpty(quts))
                            {
                                quts += $",{qt.Code}";
                            }
                            else
                            {
                                quts += $"{qt.Code}";
                            }
                        }
                    }
                }
                obj.SalTransactionCopiesDto.QuotationIncludes = quts;
                var SalVw = new SalTransactionVM { SalTransactionDto = obj.SalTransactionCopiesDto };

                if (!string.IsNullOrEmpty(obj.SalTransactionCopiesDto.CustomerCode))
                {
                    var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == SalVw.SalTransactionDto.CustomerCode && s.CusTypeId == 2 && s.IsDeleted == false);
                    if (cudid.Succeeded)
                    {
                        SalVw.SalTransactionDto.CustomerId = cudid.Data;
                    }
                }

                SalVw.SalTransactionDto.RecipientName = obj.SalTransactionCopiesDto.CustomerName;

                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == SalVw.SalTransactionDto.EmpCode);
                if (Eid.Succeeded)
                {
                    SalVw.SalTransactionDto.EmpId = Eid.Data;
                }

                SalVw.Items.AddRange(session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems));
                SalVw.Locations.AddRange(session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.CopiesSalTransactionLocation));
                //var getEmp = await hrServiceManager.HrEmployeeService.GetAll();

                SalVw.SalTransactionDto.TransTypeId = 7;
                SalVw.SalTransactionDto.StatusId = 1;
                SalVw.SalTransactionDto.Subtotal = Convert.ToDecimal(SalVw.SalTransactionDto.Total) - Convert.ToDecimal(SalVw.SalTransactionDto.DiscountAmount);

                var AddRes = await salServiceManager.SalTransactionService.AddDel(SalVw);
                if (AddRes.Succeeded)
                {
                    ViewData["Code"] = AddRes.Data.Code;
                    var Items = new List<OpmTransactionsItemDto>();
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems, Items);

                    var Location = new List<OpmTransactionsLocationDto>();
                    session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.CopiesSalTransactionLocation, Location);

                    var addFile = await filesHelper.SaveFiles(AddRes.Data.Id ?? 0, 132);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }

                    TempData.AddSuccessMessage("success");
                    obj.SalTransactionCopiesDto.Id = AddRes.Data.Id;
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

        public async Task<ActionResult> PrintCopiesQuotation(string encId, int Report)
        {
            long InvoiceId = 0;
            try
            {
                var chk = await permission.HasPermission(1961, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("AddCopies");
                }
                InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("AddCopies");
                }
                //-----------------------------
                var url = await configurationHelper.GetValue(266);
                //-----------------------------مقدمة عرض السعر
                var intro = await configurationHelper.GetValue(317);
                //-----------------------------مقدمة  تفاصيل العرض

                var introductionDetails = await configurationHelper.GetValue(319);

                //get invoice data
                var invoice = await salServiceManager.SalTransactionService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmTransactionsItemService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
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

                                foreach (var item in invoiceDetails.Data)
                                {
                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    //TotalWithVat += item.Net;

                                    var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    item.JobCatagoriesName = jobName.Data;

                                    var nationalityName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.NationalityId && c.CatagoriesId == 40 && c.Isdel == false);
                                    item.NationalityName = nationalityName.Data;
                                }
                                string EmpCode = "";
                                var userdata = await mainServiceManager.SysUserService.GetOneVW(c => c.UserId == session.UserId);
                                if (userdata.Succeeded)
                                {
                                    EmpCode = userdata.Data.EmpCode;
                                }
                                string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);

                                string fileStamp = facilityt.Data.Stamp;
                           
                                string facilitytStamp = "";
                                if (!string.IsNullOrEmpty(fileStamp))
                                {
                                    facilitytStamp = fileStamp.Replace("~", "");
                                }
                                string EmpCodePrint = "";
                                string EmpName = "";
                                string EmpTitle = "";

                                EmpCodePrint = await configurationHelper.GetValue(318, session.FacilityId);
                                if (!string.IsNullOrEmpty(EmpCodePrint))
                                {

                                    var Empdata = await hrServiceManager.HrEmployeeService.GetOneVW(c => c.EmpId == EmpCodePrint);
                                    if (Empdata.Succeeded)
                                    {
                                        if (session.Language == 1)
                                        {
                                            EmpName = Empdata.Data.EmpName;
                                            var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                            if (Title.Succeeded)
                                            {
                                                EmpTitle = Title.Data.Name;
                                            }

                                        }
                                        else
                                        {
                                            EmpName = Empdata.Data.EmpName2;
                                            var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                            if (Title.Succeeded)
                                            {
                                                if (session.Language == 1)
                                                {
                                                    EmpTitle = Title.Data.Name;
                                                }
                                                else
                                                {
                                                    EmpTitle = Title.Data.Name2;
                                                }

                                            }

                                        }

                                    }
                                }
                                else
                                {
                                    var Empdata = await hrServiceManager.HrEmployeeService.GetOneVW(c => c.Id == session.GetData<SysUser>("user").EmpId);

                                    var Title = await mainServiceManager.SysLookupDataService.GetOne(x => x.CatagoriesId == 5 && x.Code == Empdata.Data.CatagoriesId);
                                    if (Title.Succeeded)
                                    {
                                        EmpTitle = Title.Data.Name;
                                    }

                                    EmpName = session.GetData<SysUser>("user").UserFullname;

                                }
                                //----------------------------------------بيانات اتصال في العميل
                                //var CustomerContactdata = await mainServiceManager.SysCustomerContactService.GetAll(c => c.CusId == invoice.Data.CustomerId && c.IsDeleted == false);
                                //string CusContactName = "";
                                //string CusContactMobile = "";
                                //string CusContactPhone = "";
                                //string CusContactAddress = "";
                                //string CusContactJobName = "";
                                //string CusContactJobAddress = "";
                                //string CusContactEmail = "";

                                //if (CustomerContactdata.Succeeded && CustomerContactdata.Data.Count() > 0)
                                //{
                                //    var CustomerContact = CustomerContactdata.Data.FirstOrDefault();

                                //    CusContactName = CustomerContact.Name;
                                //    CusContactMobile = CustomerContact.Mobile;
                                //    CusContactPhone = CustomerContact.Phone;
                                //    CusContactJobName = CustomerContact.JobName;
                                //    CusContactJobAddress = CustomerContact.JobAddress;
                                //    CusContactEmail = CustomerContact.Email;
                                //}

                                PrintQuotationVM obj = new PrintQuotationVM()
                                {
                                    FacilityName = facilityt.Data.FacilityName ?? "",
                                    FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                                    FacilityAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName,
                                    FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                                    FacilityLogoPrint = facilityt.Data.LogoPrint ?? "",
                                    introduction = intro ?? "",
                                    introductionDetails = introductionDetails,
                                    FacilityLogo = url + "/images/" + facilityt.Data.LogoPrint,
                                    FacilityStamp = Facilityurl + facilitytStamp,

                                    QrCode = Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),
                                    PrintFooter = url + "/images/" + facilityt.Data.ImgFooter,
                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DueDate = invoice.Data.DueDate,
                                    UserNameTitle = EmpTitle,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    // CustomerAddress = customer.Data.Address ?? customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    CustomerAddress = customer.Data.Address,
                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = EmpCode,
                                    UserName = EmpName,
                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = TotalWithVat,
                                    InvoiceDetails = invoiceDetails.Data.ToList(),
                                    DeliveryTerm = invoice.Data.DeliveryTerm,
                                    Notes = invoice.Data.Notes,
                                    AdditionalCondition = invoice.Data.ConditionsAddition,
                                    DocumentNote = invoice.Data.DocumentNote,
                                    PaymentTerms = invoice.Data.PaymentTerms,
                                    DeliveryDate = invoice.Data.DeliveryDate,
                                    //-------------بيانات اتصال بالعميل
                                    CusContactName = customer.Data.CustomerName,
                                    CusContactMobile = customer.Data.CustomerMobile,
                                    CusContactPhone = customer.Data.Phone,
                                    CusContactAddress = customer.Data.Address,
                                    CusContactJobName = customer.Data.JobName,
                                    CusContactJobAddress = customer.Data.JobAddress,
                                    CusContactEmail = customer.Data.Email,
                                };

                                string quotIncludes = invoice.Data.QuotationIncludes ?? "";
                                if (!string.IsNullOrEmpty(quotIncludes))
                                {
                                    var quotIncludesArr = quotIncludes.Split(',');
                                    var quotIncludesEN = quotIncludes.Split(',');
                                    var getQuts = await mainServiceManager.SysLookupDataService.GetAll(x => x.CatagoriesId == 558);
                                    if (getQuts.Succeeded)
                                    {
                                        foreach (var item in getQuts.Data)
                                        {
                                            if (quotIncludesArr.Contains(item.Code.ToString()))
                                                obj.QuotIncludes.Add(item.Name ?? "");

                                            if (quotIncludesEN.Contains(item.Code.ToString()))
                                                obj.QuotIncludesEN.Add(item.Name2 ?? "");
                                        }
                                    }
                                }

                                //var projectId = await mainServiceManager.SysDepartmentService.GetOne(d => d.ProjectId, d => d.CustomerID != null && d.CustomerID == customer.Data.Id && d.IsDeleted == false);
                                //if (projectId.Data > 0)
                                //{
                                //    var projectName = await pmServiceManager.PMProjectsService.GetOne(p => p.Name, p => p.Id == projectId.Data && p.IsDeleted == false);
                                //    if (!string.IsNullOrEmpty(projectName.Data))
                                //    {
                                //        obj.CustomerProject = projectName.Data;
                                //    }
                                //}

                                var qoutLocations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(l => l.IsDeleted == false && l.TransactionId == invoice.Data.Id);
                                if (qoutLocations.Succeeded)
                                {
                                    foreach (var location in qoutLocations.Data)
                                    {
                                        var locationName = await mainServiceManager.SysDepartmentService.GetOne(d => d.Name, d => d.Id == location.LocationId);
                                        if (locationName.Succeeded && locationName.Data != null)
                                        {
                                            if (!string.IsNullOrEmpty(obj.CustomerProject))
                                                obj.CustomerProject += " - " + locationName.Data;
                                            else
                                                obj.CustomerProject += locationName.Data;
                                        }
                                    }
                                }
                                if (Report == 1 || Report == 0)
                                    return View(obj);
                                else
                                    return View("PrintEditQuotationReport2", obj);
                            }
                            else
                            {
                                TempData.AddErrorMessage($"{customer.Status.message}");
                                return RedirectToAction("AddCopies");
                            }
                        }
                        else
                        {
                            TempData.AddErrorMessage($"{facilityt.Status.message}");
                            return RedirectToAction("AddCopies");
                        }
                    }
                    else
                    {
                        TempData.AddErrorMessage($"{invoiceDetails.Status.message}");
                        return RedirectToAction("AddCopies");
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{invoice.Status.message}");
                    return RedirectToAction("AddCopies");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("AddCopies");
            }
        }

        #endregion "transactions_Copies"

        #region "Items_Copies"



        [HttpPost]
        public async Task<IActionResult> CopiesItemsAddInEdit(OpmTransactionsItemDto obj)
        {
            setErrors();
            var ddl = await GetDDlWithDefault(obj);
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_CopiesItems", obj);
                    }
                    var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems);
                    if (Items == null)
                    {
                        Items = new List<OpmTransactionsItemDto>();
                    }
                    obj.IncreasId = Items.Count + 1;
                    obj.IsDeleted = false;
                    obj.GenderName = "";
                    obj.Total = (((obj.Salary ?? 0) * (obj.Qty ?? 0)) - (obj.DiscountAmount ?? 0));
                    Items.Add(obj);
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems, Items);
                }
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_CopiesItems", obj);
            }

            return PartialView("_CopiesItems");
        }


        [HttpPost]
        public async Task<IActionResult> CopiesDeleteItemInEdit(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            items.Remove(itemToRemove);

                            //make it isdeleted and save it again
                            //in partial view if isdeleted => not show, in service if isdeletes => update it in DB
                            if (itemToRemove.Id > 0)
                            {
                                var deletedItem = new OpmTransactionsItemDto() { Id = itemToRemove.Id, IsDeleted = true };
                                items.Add(deletedItem);
                            }
                            session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems, items);
                            return PartialView("_CopiesItems");
                        }
                    }
                }

                TempData["itemsError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_CopiesItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_CopiesItems");
            }

        }
        [HttpGet]
        public async Task<IActionResult> CopiesGetTotalViewInEdit()
        {
            setErrors();
            //await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                return PartialView("_CopiesTotalView", new OpmTransactionEditVM());
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_CopiesTotalView", new OpmTransactionEditVM());
            }
        }

        [HttpPost]
        public async Task<IActionResult> CopiesItemsUpdate(long Id, int JobCatagoriesId, int NationalityId, int GenderId, decimal Qty, decimal WorkHours, decimal Salary, int OverTime, int Absence, int Delay, string Description)
        {
            //setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems);
                    if (Items != null)
                    {
                        var itemToRemove = Items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {


                            foreach (var item in Items)
                            {
                                if (item.IncreasId == Id)
                                {
                                    item.JobCatagoriesId = JobCatagoriesId;
                                    item.NationalityId = NationalityId;
                                    item.GenderId = GenderId;
                                    item.Qty = Qty;
                                    item.WorkHours = WorkHours;
                                    item.Salary = Salary;
                                    item.Total = (Salary) * (Qty);
                                    item.OverTimePolicy = OverTime;
                                    item.AbsencePolicy = Absence;
                                    item.LatePolicy = Delay;
                                    item.Description = Description;
                                }

                            }

                            session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems, Items);


                        }
                    }
                }
                else
                {
                    TempData["itemsError"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_CopiesItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_CopiesItems");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CopiesItemsUpdatesession()
        {
            //setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems);
                if (Items != null)
                {
                    session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems, Items);

                }

                return PartialView("_CopiesItems");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_CopiesItems");
            }
        }
        #endregion "Items_Copies"


        #region "transactions_CopiesLocation"

        [HttpPost]
        public async Task<IActionResult> CopiesLocationAddInEdit(OpmTransactionsLocationDto obj)
        {
            setErrors();
            var ddl = await GetDDlWithLocation(obj);

            decimal? Qty = 0;
            decimal? LocationQty = 0;
            var Items = session.GetData<List<OpmTransactionsItemDto>>(SessionKeys.CopiesSalTransactionItems);
            if (Items != null)
            {
                foreach (var itmes in Items.Where(X => X.IsDeleted == false))
                {
                    Qty += itmes.Qty;
                }
            }
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_CopiesProject_Location", obj);
                    }
                    var Location = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.CopiesSalTransactionLocation);
                    if (Location == null)
                    {
                        Location = new List<OpmTransactionsLocationDto>();
                    }
                    else
                    {
                        foreach (var Locationitme in Location.Where(X => X.IsDeleted == false))
                        {
                            LocationQty += Locationitme.Qty;
                        }
                    }
                    if ((LocationQty + obj.Qty) > Qty)
                    {
                        TempData["locationError"] = " لايمكن الاضافة  لان العدد في المواقع اكبر من الكمية في البنود ";
                        return PartialView("_CopiesProject_Location", obj);
                    }

                    var chkExist = Location.Find(l => l.LocationId == obj.LocationId && l.IsDeleted == false);
                    if (chkExist != null)
                    {
                        obj.Qty += chkExist.Qty;
                        Location.Remove(chkExist);
                    }
                    obj.IncreasId = Location.Count + 1;
                    obj.IsDeleted = false;
                    Location.Add(obj);
                    session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.CopiesSalTransactionLocation, Location);
                }
            }
            catch (Exception ex)
            {
                TempData["testError"] = $"Exp: {ex.Message}";
                return PartialView("_CopiesProject_Location", obj);
            }

            return PartialView("_CopiesProject_Location");
        }

        [HttpPost]
        public async Task<IActionResult> CopiesDeleteLocationInEdit(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var locations = session.GetData<List<OpmTransactionsLocationDto>>(SessionKeys.CopiesSalTransactionLocation);
                    if (locations != null)
                    {
                        var locationToRemove = locations.FirstOrDefault(x => x.IncreasId == Id);
                        if (locationToRemove != null)
                        {
                            locations.Remove(locationToRemove);

                            if (locationToRemove.Id > 0)
                            {
                                var deletedItem = new OpmTransactionsLocationDto() { Id = locationToRemove.Id, IsDeleted = true };
                                locations.Add(deletedItem);
                            }
                            session.AddData<List<OpmTransactionsLocationDto>>(SessionKeys.CopiesSalTransactionLocation, locations);
                            return PartialView("_CopiesProject_Location");
                        }

                    }
                }

                TempData["locationError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_CopiesProject_Location");
            }
            catch (Exception ex)
            {
                TempData["locationError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_CopiesProject_Location");
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetLocationsViewInCopies(long Id)
        {
            setErrors();
            await GetDDlForLocation(hasDefault: true, defaultText: "choose", locationId: Id);
            try
            {
                if (Id != 0)
                {
                    var getDept = await mainServiceManager.SysDepartmentService.GetById(Id);
                    if (getDept.Succeeded && getDept.Data != null)
                    {
                        var dept = getDept.Data;
                        var cityName = "";
                        var getCity = await mainServiceManager.SysCitesService.GetOne(c => c.CityID == Convert.ToInt64(dept.CityId));
                        if (getCity.Succeeded && getCity.Data != null)
                        {
                            cityName = getCity.Data.CityName ?? "";
                        }
                        var locationDto = new OpmTransactionsLocationDto
                        {
                            Id = dept.Id,
                            Address = dept.Address,
                            CityId = dept.CityId,
                            ContactPerson = dept.ContactPerson,
                            Latitude = dept.Latitude,
                            Longitude = dept.Longitude,
                            CityName = cityName,
                            LocationName = dept.Name

                        };
                        return PartialView("_CopiesProject_Location", locationDto);
                    }
                }
                TempData["locationError"] = localization.GetMessagesResource("NoLocationFound");
                return PartialView("_CopiesProject_Location", new OpmTransactionsLocationDto());
            }
            catch (Exception ex)
            {
                TempData["locationError"] = $"Exp: {ex.Message}";
                return PartialView("_CopiesProject_Location", new OpmTransactionsLocationDto());
            }
        }

        #endregion "transactions_CopiesLocation"


        
        public async Task<IActionResult> PrepareEmail(string encId)
        {

            //await emailService.SendEmailAsync("maleriani2013@gmail.com", "الموضوع", "النص");
            //var chk = await permission.HasPermission(1955, PermissionType.Print);
            //if (!chk)
            //{
            //    return View("AccessDenied");
            //}
            //var model = new SearchVM<SalTransactionDto, SalTransactionsVw>(filter, new List<SalTransactionsVw>());
            long InvoiceId = 0;
            try
            {
                var chk = await permission.HasPermission(1955, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("Index");
                }
                InvoiceId = EncryptionHelper.Decrypt<long>(encId);

                if (!(InvoiceId > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                    return RedirectToAction("Index");
                }

                //get invoice data
                var invoice = await salServiceManager.SalTransactionService.GetOne(i => i.Id == InvoiceId && i.IsDeleted == false);
                if (invoice.Succeeded && invoice.Data != null)
                {
                    var invoiceDetails = await oPMServiceManager.OpmTransactionsItemService.GetAll(d => d.TransactionId == invoice.Data.Id && d.IsDeleted == false);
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

                                foreach (var item in invoiceDetails.Data)
                                {
                                    TotalWithoutVat += item.Total;
                                    TotalVat += item.VatAmount;
                                    //TotalWithVat += item.Net;

                                    var jobName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.JobCatagoriesId && c.CatagoriesId == 5 && c.Isdel == false);
                                    item.JobCatagoriesName = jobName.Data;

                                    var nationalityName = await mainServiceManager.SysLookupDataService.GetOne(c => c.Name, c => c.Code == item.NationalityId && c.CatagoriesId == 40 && c.Isdel == false);
                                    item.NationalityName = nationalityName.Data;
                                }
                                string EmpCode = "";
                                var userdata = await mainServiceManager.SysUserService.GetOneVW(c => c.UserId == session.UserId);
                                if (userdata.Succeeded)
                                {
                                    EmpCode = userdata.Data.EmpCode;
                                }
                                PrintQuotationVM obj = new PrintQuotationVM()
                                {
                                    FacilityName = facilityt.Data.FacilityName ?? "",
                                    FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                                    FacilityAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName,
                                    FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                                    FacilityLogoPrint = facilityt.Data.LogoPrint ?? "",

                                    FacilityLogo = facilityt.Data.LogoPrint,

                                    QrCode = Path.Combine(FilesPath.InvoiceQrPath, $"{invoice.Data.Id}.jpg"),

                                    RefNumber = invoice.Data.RefranceId.ToString() ?? "None",
                                    InvoiceNumber = invoice.Data.Code,
                                    ReleaseDate = invoice.Data.Date1,
                                    DueDate = invoice.Data.DueDate,

                                    CustomerName = customer.Data.Name,
                                    CustomerVat = customer.Data.VatNumber,
                                    // CustomerAddress = customer.Data.Address ?? customer.Data.RegionName + "-" + customer.Data.DistrictName + "-" + customer.Data.StreetName,
                                    CustomerAddress = customer.Data.Address,
                                    SellerName = facilityt.Data.FacilityName,
                                    SellerAddress = facilityt.Data.FacilityAddress ?? facilityt.Data.RegionName + "-" + facilityt.Data.DistrictName + "-" + facilityt.Data.StreetName,
                                    SellerVat = facilityt.Data.VatNumber,
                                    UserCreator = EmpCode,

                                    TotalWithoutVat = TotalWithoutVat,
                                    TotalVat = TotalVat,
                                    TotalWithVat = TotalWithVat,
                                    InvoiceDetails = invoiceDetails.Data.ToList(),
                                    DeliveryTerm = invoice.Data.DeliveryTerm,
                                    Notes = invoice.Data.Notes,
                                    AdditionalCondition = invoice.Data.ConditionsAddition,
                                    DocumentNote = invoice.Data.DocumentNote,
                                    PaymentTerms = invoice.Data.PaymentTerms,
                                    DeliveryDate = invoice.Data.DeliveryDate
                                };

                                string quotIncludes = invoice.Data.QuotationIncludes ?? "";
                                if (!string.IsNullOrEmpty(quotIncludes))
                                {
                                    var quotIncludesArr = quotIncludes.Split(',');
                                    var quotIncludesEN = quotIncludes.Split(',');
                                    var getQuts = await mainServiceManager.SysLookupDataService.GetAll(x => x.CatagoriesId == 558);
                                    if (getQuts.Succeeded)
                                    {
                                        foreach (var item in getQuts.Data)
                                        {
                                            if (quotIncludesArr.Contains(item.Code.ToString()))
                                                obj.QuotIncludes.Add(item.Name ?? "");

                                            if (quotIncludesEN.Contains(item.Code.ToString()))
                                                obj.QuotIncludesEN.Add(item.Name2 ?? "");
                                        }
                                    }
                                }

                                //var projectId = await mainServiceManager.SysDepartmentService.GetOne(d => d.ProjectId, d => d.CustomerID != null && d.CustomerID == customer.Data.Id && d.IsDeleted == false);
                                //if (projectId.Data > 0)
                                //{
                                //    var projectName = await pmServiceManager.PMProjectsService.GetOne(p => p.Name, p => p.Id == projectId.Data && p.IsDeleted == false);
                                //    if (!string.IsNullOrEmpty(projectName.Data))
                                //    {
                                //        obj.CustomerProject = projectName.Data;
                                //    }
                                //}

                                var qoutLocations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(l => l.IsDeleted == false && l.TransactionId == invoice.Data.Id);
                                if (qoutLocations.Succeeded)
                                {
                                    foreach (var location in qoutLocations.Data)
                                    {
                                        var locationName = await mainServiceManager.SysDepartmentService.GetOne(d => d.Name, d => d.Id == location.LocationId);
                                        if (locationName.Succeeded && locationName.Data != null)
                                        {
                                            if (!string.IsNullOrEmpty(obj.CustomerProject))
                                                obj.CustomerProject += " - " + locationName.Data;
                                            else
                                                obj.CustomerProject += locationName.Data;
                                        }
                                    }
                                }
                                //byte[] FacilityLogo = File.ReadAllBytes(@"wwwroot/AllFiles/" + obj.FacilityLogo);
                                // Org.BouncyCastle.Utilities.Platform.Initialize();
                                var c = 0;
                                //FontManager.RegisterFont(Stream fontDataStream);
                                //FileStream stream = new FileStream("wwwroot/fonts/NotoNaskhArabic-Bold.ttf", FileMode.Open);
                                // perform similar invocation only once, when the application starts or during its initialization step
                                
                                QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;
                                var document = Document.Create(container => container.Page(page =>
                                {

                                    var textStyleWithFallback = TextStyle
                                        .Default
                                        .FontFamily(Fonts.Calibri)
                                        .FontSize(18)

                                        .Fallback(x => x
                                            .FontFamily("Segoe UI Emoji")
                                            .NormalWeight()
                                            .Underline()

                                            .Fallback(y => y
                                                .FontFamily("Microsoft YaHei")
                                                .SemiBold()
                                                .Underline(false)
                                                .BackgroundColor(Colors.Red.Lighten4)));
                                    page.Size(PageSizes.A4);
                                    page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
                                    page.DefaultTextStyle(x => x.FontSize(12));
                                    page.Header().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn();
                                            columns.RelativeColumn();
                                            columns.RelativeColumn();
                                        });
                                        TextStyle
                                        .Default
                                        .FontFamily("Noto Naskh Arabic")
                                        .Fallback(TextStyle.Default.FontFamily(Fonts.Calibri));
                                        table.Cell().Row(1).Column(3).ContentFromRightToLeft().DefaultTextStyle(textStyleWithFallback).Text(obj.FacilityName);
                                        table.Cell().Row(2).Column(3).ContentFromRightToLeft().Text(obj.FacilityMobile);
                                        table.Cell().Row(3).Column(3).ContentFromRightToLeft().DefaultTextStyle(textStyleWithFallback).Text(obj.FacilityAddress);
                                        table.Cell().Row(2).RowSpan(3).Column(2).AlignCenter().DefaultTextStyle(textStyleWithFallback).Text("عرض سعر").Bold().Underline().BackgroundColor("#d5dde5");
                                        table.Cell().Row(2).RowSpan(2).Column(1).Image(@"wwwroot/AllFiles/" + obj.FacilityLogo);
                                    });


                                        //page.Content()
                                        //    .Column(x => x.Item().Text(Placeholders.Paragraph()));
                                    }));

                                document.GeneratePdf("simple.pdf");
                                //using var document = new PdfDocument();
                                //using (FileStream stream = new FileStream("18_2Test.pdf", FileMode.Create))
                                //{
                                //    PdfWriter writer = new PdfWriter(stream);
                                //    PdfDocument pdf = new PdfDocument(writer);
                                //    Document document = new Document(pdf);
                                //    Table table = new Table(3);
                                //    PdfFont boldArabicFont = PdfFontFactory.CreateFont("wwwroot/fonts/NotoNaskhArabic-Bold.ttf", PdfEncodings.IDENTITY_H);
                                //    table.SetWidth(UnitValue.CreatePercentValue(100));

                                //    Cell cell1 = new Cell().Add(new Paragraph(obj.FacilityName).SetFont(boldArabicFont).SetFontSize(12));
                                //    cell1.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell1.SetTextAlignment(TextAlignment.RIGHT);
                                //    cell1.SetBaseDirection(BaseDirection.RIGHT_TO_LEFT);
                                //    table.AddCell(cell1);

                                //    Cell cell2 = new Cell().Add(new Paragraph(obj.FacilityMobile).SetFont(boldArabicFont).SetFontSize(12));
                                //    cell2.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell2.SetTextAlignment(TextAlignment.RIGHT);
                                //    table.AddCell(cell2);

                                //    Cell cell3 = new Cell().Add(new Paragraph(obj.FacilityAddress).SetFont(boldArabicFont).SetFontSize(12));
                                //    cell3.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell3.SetTextAlignment(TextAlignment.RIGHT);
                                //    table.AddCell(cell3);

                                //    Cell cell4 = new Cell().Add(new Paragraph("عرض سعر").SetFont(boldArabicFont).SetFontSize(12));
                                //    cell4.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell4.SetTextAlignment(TextAlignment.CENTER);
                                //    cell4.SetBackgroundColor(iText.Kernel.Colors.Color.ConvertRgbToCmyk(new iText.Kernel.Colors.DeviceRgb(213, 221, 229)));
                                //    table.AddCell(cell4);

                                //    Cell cell5 = new Cell().Add(new iText.Layout.Element.Image(ImageDataFactory.Create(@"wwwroot/AllFiles/" + obj.FacilityLogo)).SetWidth(200).SetHeight(120));
                                //    cell5.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell5.SetTextAlignment(TextAlignment.LEFT);
                                //    table.AddCell(cell5);

                                //    document.Add(table);

                                //    // New Table
                                //    Table table2 = new Table(3);
                                //    table2.SetWidth(UnitValue.CreatePercentValue(100));

                                //    Cell cell6 = new Cell().Add(new Paragraph("رقم العرض:").SetFontSize(12));
                                //    cell6.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell6.SetTextAlignment(TextAlignment.RIGHT);
                                //    table2.AddCell(cell6);

                                //    Cell cell7 = new Cell().Add(new Paragraph("تاريخ الاصدار:").SetFontSize(12));
                                //    cell7.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell7.SetTextAlignment(TextAlignment.RIGHT);
                                //    table2.AddCell(cell7);

                                //    Cell cell8 = new Cell().Add(new Paragraph("تاريخ الطباعة:").SetFontSize(12));
                                //    cell8.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell8.SetTextAlignment(TextAlignment.RIGHT);
                                //    table2.AddCell(cell8);

                                //    Cell cell9 = new Cell().Add(new Paragraph(obj.InvoiceNumber).SetFontSize(12));
                                //    cell9.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell9.SetTextAlignment(TextAlignment.CENTER);
                                //    table2.AddCell(cell9);

                                //    Cell cell10 = new Cell().Add(new Paragraph(obj.ReleaseDate).SetFontSize(12));
                                //    cell10.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell10.SetTextAlignment(TextAlignment.CENTER);
                                //    table2.AddCell(cell10);

                                //    Cell cell11 = new Cell().Add(new Paragraph(obj.PrintDate).SetFontSize(12));
                                //    cell11.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                                //    cell11.SetTextAlignment(TextAlignment.CENTER);
                                //    table2.AddCell(cell11);

                                //    document.Add(table2);
                                //    document.Close();
                                //}
                                return View("EmailReportData",obj);
                                //var htmlContent = await RenderViewToStringAsync("EmailReportData", obj,"_PrintLayout"); // Replace "ReportView" with your view name and pass your model if needed
                                var htmlContent = @"";

                                            //var test = new ViewAsPdf("PrintReportData", model)
                                            //{
                                            //    FileName = "MyPdfFile.pdf"
                                            //};
                                            // Convert HTML to PDF
                                            var doc = new HtmlToPdfDocument()
                                            {
                                                GlobalSettings = {
                                                ColorMode = ColorMode.Color,
                                                Orientation = Orientation.Portrait,
                                                //PaperSize = PaperKind.A4,
                                                //Out = @"../report.pdf"
                                            },
                                                            Objects = {
                                                new ObjectSettings() {
                                                    HtmlContent = htmlContent,
                                                    PagesCount = true,
                                                    WebSettings = { DefaultEncoding = "utf-8" },
                                                }
                                            }
                                            };
                                            var pdfBytes = _pdfConverter.Convert(doc);

                                            // Save PDF file temporarily
                                            var pdfFilePath = Path.Combine("", "report.pdf");
                                            System.IO.File.WriteAllBytes(pdfFilePath, pdfBytes);

                                            // Attach PDF file to email
                                            List<string> attachments = new List<string>();
                                            attachments.Add(pdfFilePath);
                                            //attachments.Add("../search.jpg");

                                            // Send email with attached PDF
                                            await emailService.SendEmailAsync("maleriani2013@gmail.com", "الموضوع 2 ", "2 النص", attachments);

                                            // Delete the temporary PDF file after sending email
                                            System.IO.File.Delete(pdfFilePath);

                                            return RedirectToAction(nameof(Index));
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
            //try
            //{
            //    //get facility data
            //    var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
            //    if (facility.Succeeded && facility.Data != null)
            //    {
            //        var facilityData = facility.Data;

            //        model.FacilityName = facilityData.FacilityName ?? "";
            //        model.FacilityName2 = facilityData.FacilityName2 ?? "";
            //        string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
            //        model.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
            //        model.FacilityMobile = facilityData.FacilityMobile ?? "";
            //        model.FacilityLogoPrint = facilityData.LogoPrint ?? "";
            //        model.UserName = session.GetData<SysUser>("user").UserFullname ?? "";

            //        var res = await Filter(filter, 7);
            //        if (res != null && res.Count() > 0)
            //        {
            //            model.ListModel = res.ToList();
            //            var htmlContent = await RenderViewToString("PrintReportData", model); // Replace "ReportView" with your view name and pass your model if needed

            //            //var test = new ViewAsPdf("PrintReportData", model)
            //            //{
            //            //    FileName = "MyPdfFile.pdf"
            //            //};
            //            // Convert HTML to PDF
            //            var doc = new HtmlToPdfDocument()
            //            {
            //                GlobalSettings = {
            //                ColorMode = ColorMode.Color,
            //                Orientation = Orientation.Portrait,
            //                //PaperSize = PaperKind.A4,
            //                //Out = @"../report.pdf"
            //            },
            //                            Objects = {
            //                new ObjectSettings() {
            //                    HtmlContent = htmlContent,
            //                    PagesCount = true,
            //                    WebSettings = { DefaultEncoding = "utf-8" },
            //                }
            //            }
            //            };
            //            var pdfBytes = _pdfConverter.Convert(doc);

            //            // Save PDF file temporarily
            //            var pdfFilePath = Path.Combine("", "report.pdf");
            //            System.IO.File.WriteAllBytes(pdfFilePath, pdfBytes);

            //            // Attach PDF file to email
            //            List<string> attachments = new List<string>();
            //            attachments.Add(pdfFilePath);
            //            //attachments.Add("../search.jpg");

            //            // Send email with attached PDF
            //            await emailService.SendEmailAsync("maleriani2013@gmail.com", "الموضوع 2 ", "2 النص", attachments);

            //            // Delete the temporary PDF file after sending email
            //            System.IO.File.Delete(pdfFilePath);

            //            return RedirectToAction(nameof(Index));
            //        }
            //    }
            //    else
            //    {
            //        TempData.AddErrorMessage($"{facility.Status.message}");
            //    }

            //    return View("PrintReportData", model);
            //}
            //catch (Exception exp)
            //{
            //    TempData.AddErrorMessage($"{exp.Message}");
            //    return View("PrintReportData", model);
            //}

            //return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Sendemail(string htmlContent) 
        {
            if (string.IsNullOrEmpty(htmlContent))
            {
                TempData.AddErrorMessage("يرجى اضافة العرض أولا");
                return RedirectToAction("Add");
            }
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                     //Margins = new MarginSettings() { Left = 10 },
                    //Orientation = Orientation.Portrait,
                     PaperSize = PaperKind.A4Plus,
                     //Out = @"../report.pdf"
                                 },
                Objects = {
                  new ObjectSettings() {
                  HtmlContent = htmlContent,
                  //PagesCount = true,
                  //WebSettings = { EnableIntelligentShrinking  = true },
                             }
                  }
            };
            var pdfBytes = _pdfConverter.Convert(doc);

            // Save PDF file temporarily
            var pdfFilePath = Path.Combine("", "report.pdf");
            System.IO.File.WriteAllBytes(pdfFilePath, pdfBytes);

            // Attach PDF file to email
            List<string> attachments = new List<string>();
            attachments.Add(pdfFilePath);
            //attachments.Add("../search.jpg");

            // Send email with attached PDF
            //await emailService.SendEmailAsync("maleriani2013@gmail.com", "الموضوع 2 ", "2 النص", attachments);

            // Delete the temporary PDF file after sending email
            //System.IO.File.Delete(pdfFilePath);

            return RedirectToAction(nameof(Index));
        }
        // Method to render view to string
        private async Task<string> RenderViewToStringAsync(string viewName, object model, string layout)
        {
            var actionContext = new ActionContext(_httpContextAccessor.HttpContext, _httpContextAccessor.HttpContext.GetRouteData(), ControllerContext.ActionDescriptor);

            using (var sw = new StringWriter())
            {
                var viewResult = _viewEngine.FindView(actionContext, viewName, false);

                if (viewResult.View == null)
                {
                    throw new ArgumentNullException($"{viewName} does not match any available view");
                }

                var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary())
                {
                    Model = model
                };

                var viewContext = new ViewContext(
                    actionContext,
                    viewResult.View,
                    viewDictionary,
                    new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                    sw,
                    new HtmlHelperOptions()
                );
                viewContext.ViewData["Layout"] = layout;
                await viewResult.View.RenderAsync(viewContext);
                return sw.ToString();
            }
        }
        private async Task<string> RenderViewToString(string viewName, object model)
        {
            var actionContext = new ActionContext(_httpContextAccessor.HttpContext, _httpContextAccessor.HttpContext.GetRouteData(), ControllerContext.ActionDescriptor);

            using (var sw = new StringWriter())
            {
                var viewResult = _viewEngine.FindView(actionContext, viewName, false);

                if (viewResult.View == null)
                {
                    throw new ArgumentNullException($"{viewName} does not match any available view");
                }

                var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = model
                };

                var viewContext = new ViewContext(actionContext, 
                    viewResult.View, viewDictionary,
                    new TempDataDictionary(_httpContextAccessor.HttpContext, _tempDataProvider),
                    sw, new HtmlHelperOptions());

                await viewResult.View.RenderAsync(viewContext);
                return sw.ToString();
            }
        }

        // Method to convert HTML to PDF
        private async Task<byte[]> ConvertHtmlToPdf(string htmlContent)
        {

            var pdf = new ViewAsPdf("PrintReportData", htmlContent)
            {
                FileName = "MyPdfFile.pdf"
            }; // This assumes you have a Razor view named "PdfView" to render the HTML content
            return await pdf.BuildFile(ControllerContext);
        }
    }

    
}
