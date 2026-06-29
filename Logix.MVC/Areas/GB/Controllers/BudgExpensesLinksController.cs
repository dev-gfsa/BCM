using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.ACC;
using Logix.Domain.GB;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Drawing;
using System.Globalization;
using Logix.Domain.Main;
using Logix.Infrastructure.Resources;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class BudgExpensesLinksController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IGbServiceManager gbServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IFilesHelper filesHelper;
        private readonly IExportService exportService;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly IMapper mapper;
        private readonly ISessionHelper _session;


        public BudgExpensesLinksController(IMainServiceManager mainServiceManager
            , IAccServiceManager accServiceManager, IGbServiceManager gbServiceManager, IPermissionHelper permission, ISessionHelper session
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


        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }
        public async Task<DDLViewModel> GetDDl(String defaultText)
        {

            var ddlvm = new DDLViewModel();

            int lang = session.Language;


            var allCustomerType = await mainServiceManager.SysCustomerTypeService.GetAll();
            var deCustomerType = allCustomerType.Data.ToList();
            var ddCustomerTypesList = listHelper.GetFromList<long>(deCustomerType.Select(s => new DDListItem<long> { Name = s.CusTypeName, Value = s.TypeId }), selectedValue: 1, defaultText: defaultText);
            ddlvm.AddList(nameof(ddCustomerTypesList), ddCustomerTypesList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(BudgExpensesLinksDto model, string defaultText)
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
        [NonAction]

        public async Task<DDLViewModel> GetDDlWithDefault(BudgExpensesLinksEditDto model, String defaultText)
        {

            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }
            int lang = session.Language;

            var ddlvm = new DDLViewModel();
            var allBranch = await mainServiceManager.InvestBranchService.GetAll();

            var deBranch = allBranch.Data.Where(d => d.Isdel == false && d.FacilityId == _session.FacilityId);
            var ddBranchIdist = listHelper.GetFromList<long>(deBranch.Select(s => new DDListItem<long> { Name = lang == 1 ? s.BraName : s.BraName2 ?? s.BraName, Value = s.BranchId }), selectedValue: (long)(model.BranchId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddBranchIdist), ddBranchIdist);



            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        #endregion "transactions_load"


        #region "transactions"
        //=================transactions_Search================================

        //=================transactions_Search================================
        #region "transactions_Search"
        //[HttpGet]
        public async Task<IActionResult> Index(BudgExpensesLinksDto filter)
        {
            var chk = await permission.HasPermission(1970, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgExpensesLinksDto, BudgExpensesLinksVW>(filter, new List<BudgExpensesLinksVW>());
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
        public async Task<IActionResult> IndexFilter(BudgExpensesLinksDto filter)
        {
            var chk = await permission.HasPermission(1970, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgExpensesLinksDto, BudgExpensesLinksVW>(filter, new List<BudgExpensesLinksVW>());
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
        public async Task<IQueryable<BudgExpensesLinksVW>?> Filter(BudgExpensesLinksDto filter)
        {
            try
            {

                var items = await gbServiceManager.BudgExpensesLinksService.GetAllVW(


                    a => a.IsDeleted == false && a.FacilityId == session.FacilityId
                     && a.Finyear == session.FinYear
                  && (filter.AppCode == null || (a.AppCode != null && a.AppCode.Equals(filter.AppCode)))
                  && (filter.LinkCode == null || (a.LinkCode != null && a.LinkCode.Contains(filter.LinkCode)))

                    && (filter.AccAccountType > 0 ? a.AccAccountType == filter.AccAccountType : true)
                   && (filter.CustomerCode == null || (a.CustomerCode != null && a.CustomerCode.Contains(filter.CustomerCode)))
                     && (filter.CustomerName == null || (a.CustomerName != null && a.CustomerName.Contains(filter.CustomerName)))
                    );


                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return res;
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


        //=================transactions_Update================================
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {
            setErrors();
            var chk = await permission.HasPermission(1970, PermissionType.Edit);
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
                var getItem = await gbServiceManager.BudgExpensesLinksService.GetOneVW(x=>x.Id==mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                   
                        var Link = await gbServiceManager.BudgExpensesLinksService.GetOneVW(x => x.LinkID == getItem.Data.LinkID && x.IsDeleted == false && x.Id== getItem.Data.Id && x.Finyear== session.FinYear && x.FacilityId == session.FacilityId);

                        var result = await gbServiceManager.BudgExpensesLinksService.GetAll(x => x.FinancialNo == getItem.Data.FinancialNo && x.IsDeleted == false);
                        var sumExRequestAmount = result.Data.Sum(x => x.Amount);
                        var obj = new BudgExpensesLinksEditDto
                        {
                            Id= mainId,
                            AppCode = getItem.Data.AppCode,
                            AppDate = getItem.Data.AppDate,
                            AccountCode = getItem.Data.AccountCode,
                            AccountName = getItem.Data.AccountName,
                            RequestAmount = getItem.Data.RequestAmount,
                            ExRequestAmount = sumExRequestAmount,
                            ExRemainingِِAmount = getItem.Data.RequestAmount - sumExRequestAmount,
                            BranchId = getItem.Data.BranchId,
                            LinkCode = getItem.Data.LinkCode,
                            LinkAmount= getItem.Data.Debit,
                            Amount = getItem.Data.Amount,



                        };
                        await GetDDlWithDefault(obj, localization.GetResource1("All"));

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
        public async Task<IActionResult> Edit(BudgExpensesLinksEditDto obj)
        {
            setErrors();
            if (!ModelState.IsValid)
            {
                await GetDDlWithDefault(obj, localization.GetResource1("All"));

                return View(obj);
            }
            try
            {
                var LinkID = await gbServiceManager.BudgTransactionsService.GetOne(x => x.Id, s => s.Code == obj.LinkCode && s.DocTypeId == 8 && s.FinYear == session.FinYear && s.FacilityId == session.FacilityId && s.IsDeleted == false);
                obj.LinkID = LinkID.Data;
                var FinancialNo = await accServiceManager.AccRequestService.GetOne(x => x.Id, s => s.AppCode == obj.AppCode &&  s.FacilityId == session.FacilityId && s.IsDeleted == false);
                obj.FinancialNo = FinancialNo.Data;
                var update = await gbServiceManager.BudgExpensesLinksService.Update(obj);
                if (update.Succeeded)
                {

                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }

                else
                {
                    TempData.AddErrorMessage($"{update.Status.message}");
                    await GetDDlWithDefault(obj, localization.GetResource1("All"));


                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                await GetDDlWithDefault(obj, localization.GetResource1("All"));


                return View(obj);
            }
        }

        #endregion "transactions_Update"
        //=================transactions_Delete================================

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1970, PermissionType.Delete);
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
                var del = await gbServiceManager.BudgExpensesLinksService.Remove(Id);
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
        #region "transactions_Excel"
        public async Task<IActionResult> PrintIndex(BudgExpensesLinksDto filter)
        {
            var chk = await permission.HasPermission(1970, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgExpensesLinksDto, BudgExpensesLinksVW>(filter, new List<BudgExpensesLinksVW>());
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
        public async Task<IActionResult> ExportExcel(BudgExpensesLinksDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<BudgExpensesLinksDto, BudgExpensesLinksVW>(filter, new List<BudgExpensesLinksVW>());
            try
            {
                var res = await Filter(filter);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // Starting row for data

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetAccResource("RequestNo"),
                        localization.GetAccResource("RequestDate"),
                        localization.GetCoreResource("linkNo"),
                        localization.GetCoreResource("LinkAmount"),
                        localization.GetAccResource("Amount"),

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
                                worksheet.Cells[row, 1].Value = item.AppCode;
                                worksheet.Cells[row, 2].Value = item.AppDate;
                                worksheet.Cells[row, 3].Value = item.LinkCode;
                                worksheet.Cells[row, 4].Value = item.Debit;
                                worksheet.Cells[row, 5].Value = item.Amount;



                                row++;
                            }

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;


                            var fileName = $"ReportExpenses-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);


                        }

                }

                return View("index", model);
            }
            catch (Exception exp)
            {
                TempData["error"] = $"EXP: {exp.Message}";
                return View("index", model);
            }
        }
        #endregion "transactions_Excel"

    
        #region==========Print==
        public async Task<ActionResult> PrintEdit(string encId)
        {
            try
            {
                var lang = session.Language;
                var chk = await permission.HasPermission(1970, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة المصروف أولا";
                    return RedirectToAction("Index");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة المصروف أولا";
                    return RedirectToAction("Index");
                }

                var getItem = await gbServiceManager.BudgExpensesLinksService.GetOneVW(x => x.Id ==Id);
                if (getItem.Succeeded && getItem.Data != null)
                {

                    var Link = await gbServiceManager.BudgExpensesLinksService.GetOneVW(x => x.LinkID == getItem.Data.LinkID && x.IsDeleted == false && x.Id == getItem.Data.Id && x.Finyear == session.FinYear && x.FacilityId == session.FacilityId);

                    var result = await gbServiceManager.BudgExpensesLinksService.GetAll(x => x.FinancialNo == getItem.Data.FinancialNo && x.IsDeleted == false);
                    var sumExRequestAmount = result.Data.Sum(x => x.Amount);
                    var obj = new BudgExpensesLinksEditDto
                    {
                        Id = Id,
                        AppCode = getItem.Data.AppCode,
                        AppDate = getItem.Data.AppDate,
                        AccountCode = getItem.Data.AccountCode,
                        AccountName = getItem.Data.AccountName,
                        RequestAmount = getItem.Data.RequestAmount,
                        ExRequestAmount = sumExRequestAmount,
                        ExRemainingِِAmount = getItem.Data.RequestAmount - sumExRequestAmount,
                        BranchId = getItem.Data.BranchId,
                        LinkCode = getItem.Data.LinkCode,
                        LinkAmount = getItem.Data.Debit,
                        Amount = getItem.Data.Amount,



                    };

                    var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facilityt.Succeeded && facilityt.Data != null)
                    {
                        string Facilityurl = await configurationHelper.GetValue(266, session.FacilityId);
                        string secondAddress = facilityt.Data.RegionName + " " + facilityt.Data.DistrictName + " " + facilityt.Data.StreetName;

                        PrintBudgExpensesLinksVM obj2 = new PrintBudgExpensesLinksVM
                        {
                            FacilityName = facilityt.Data.FacilityName ?? "",
                            FacilityName2 = facilityt.Data.FacilityName2 ?? "",
                            FacilityAddress = facilityt.Data.FacilityAddress ?? secondAddress,
                            FacilityMobile = facilityt.Data.FacilityMobile ?? "",
                            FacilityLogoPrint = Facilityurl + "/images/" + facilityt.Data.LogoPrint,
                            FacilityLogoFooter = Facilityurl + "/images/" + facilityt.Data.ImgFooter,
                            UserName = session.GetData<SysUser>("user").UserFullname ?? "",

                            BudgExpensesLinksEditDto = obj,
                        };

                        return View(obj);
                    }
                    await GetDDlWithDefault(obj, localization.GetResource1("All"));

                    return View(obj);
                }


                TempData["ErrorMessage"] = $"{getItem.Status.message}";
                return RedirectToAction("Edit", new { encId = encId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
                return RedirectToAction("Edit", new { encId = encId });
            }

            TempData["ErrorMessage"] = "يرجى اضافة المصروف أولا";
            return RedirectToAction("Edit", new { encId = encId });
        }
       
        
        #endregion

    }
}
 
