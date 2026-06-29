using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.GB;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.ACC;
using Logix.Domain.GB;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Drawing;
using System.Globalization;
using Logix.Domain.Main;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class AccRequestController : Controller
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


        public AccRequestController(IMainServiceManager mainServiceManager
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
            var ddTypeList = await listHelper.GetList(304, hasDefault: false, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddTypeList), ddTypeList);

            var ddStatusIdist = await listHelper.GetList(305, hasDefault: false, defaultText: defaultText); // Status
            ddlvm.AddList(nameof(ddStatusIdist), ddStatusIdist);




            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(BudgExpensesLinksDto model, string defaultText)
        {

            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();
            int lang = session.Language;
            var allBranch = await mainServiceManager.InvestBranchService.GetAll();

            var deBranch = allBranch.Data.Where(d => d.Isdel == false && d.FacilityId == _session.FacilityId);
            var ddBranchIdist = listHelper.GetFromList<long>(deBranch.Select(s => new DDListItem<long> { Name = lang == 1 ? s.BraName : s.BraName2 ?? s.BraName, Value = s.BranchId }), selectedValue: (long)(model.BranchId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddBranchIdist), ddBranchIdist);
            ViewData["DDL"] = ddlvm;



            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(BudgExpensesLinksDto model)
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
        public async Task<IActionResult> Index(AccRequestDto filter)
        {
            var chk = await permission.HasPermission(1971, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<AccRequestDto, AccRequestVw>(filter, new List<AccRequestVw>());
            var ddl = await GetDDl(localization.GetResource1("All"));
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
        public async Task<IActionResult> IndexFilter(AccRequestDto filter)
        {
            var chk = await permission.HasPermission(1971, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<AccRequestDto, AccRequestVw>(filter, new List<AccRequestVw>());
            var ddl = await GetDDl(localization.GetResource1("All"));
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
        public async Task<IQueryable<AccRequestVw>?> Filter(AccRequestDto filter)
        {
            try

            {
                var items = await accServiceManager.AccRequestService.GetAllVW(
                    
                    
                    a => a.IsDeleted == false &&a.FacilityId==session.FacilityId

                  && (filter.AppCodeS == null || (a.AppCode != null && a.AppCode.Equals(filter.AppCodeS)))
                    && (filter.TypeId > 0 ? a.TypeId == filter.TypeId : true)
                  && (filter.StatusId > 0 ? a.StatusId == filter.StatusId : true)
                    );





                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return res;
                    }

                   
                    if (filter.StartDate != null)
                    {
                        DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.AppDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                    }

                    if (filter.EndDate != null)
                    {
                        DateTime endDate = DateTime.ParseExact(filter.EndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.AppDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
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

        




        [HttpGet]
        public async Task<IActionResult> Add(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(1970, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var res = await accServiceManager.AccRequestService.GetOneVW(x => x.Id == Id &&x.IsDeleted==false);
            if (res.Succeeded)
            {
                var result = await gbServiceManager.BudgExpensesLinksService.GetAll(x => x.FinancialNo == Id&&x.IsDeleted==false);
                var sumExRequestAmount = result.Data.Sum(x => x.Amount);
                var obj = new BudgExpensesLinksDto
                {
                    AppCode = res.Data.AppCode,
                    AppDate = res.Data.AppDate,
                    AccountCode = res.Data.AccountCode,
                    AccountName = res.Data.AccountName,
                    RequestAmount = res.Data.Amount,
                    ExRequestAmount = sumExRequestAmount,
                    ExRemainingِِAmount = res.Data.Amount - sumExRequestAmount,
                    BranchId = res.Data.BranchId,



                };
                await GetDDlWithDefaultAdd(obj, localization.GetResource1("All"));
                return PartialView("_PartialForm", obj);
            }
            return PartialView("_PartialForm");

        }
        [HttpPost]
        public async Task<IActionResult> Add(BudgExpensesLinksDto obj)
        {
            setErrors();
            if (!ModelState.IsValid)
            {
                await GetDDlWithDefaultAdd(obj, localization.GetResource1("All"));
                return PartialView("_PartialForm",obj);
            }
            try
            {
                var LinkID = await gbServiceManager.BudgTransactionsService.GetOne(x => x.Id, s => s.Code == obj.LinkCode && s.DocTypeId == 8 && s.FinYear == session.FinYear && s.FacilityId == session.FacilityId && s.IsDeleted == false);
                obj.LinkID = LinkID.Data;
                var FinancialNo = await accServiceManager.AccRequestService.GetOne(x => x.Id, s => s.AppCode == obj.AppCode);
                obj.FinancialNo = FinancialNo.Data;
                var addRes = await gbServiceManager.BudgExpensesLinksService.Add(obj);
                if (addRes.Succeeded)
                {
                    await GetDDlWithDefaultAdd(obj, localization.GetResource1("All"));

                    TempData["msg"] = localization.GetMessagesResource("success");
                    return PartialView("_PartialForm", obj);
                }

                else
                {
                    await GetDDlWithDefaultAdd(obj, localization.GetResource1("All"));
                    TempData["testError"] = addRes.Status.message;
                    return PartialView("_PartialForm", obj);
                }
            }

            catch (Exception ex)
            {
                await GetDDlWithDefaultAdd(obj, localization.GetResource1("All"));
              
                TempData["testError"] = string.Format("{0}", ex.Message);

                return PartialView("_PartialForm", obj);
            }
        }


        #endregion "transactions"
        #region "transactions_Excel"
        public async Task<IActionResult> PrintIndex(AccRequestDto filter)
        {
            var chk = await permission.HasPermission(1971, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<AccRequestDto, AccRequestVw>(filter, new List<AccRequestVw>());
            var ddl = await GetDDl(localization.GetResource1("All"));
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
        public async Task<IActionResult> ExportExcel(AccRequestDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<AccRequestDto, AccRequestVw>(filter, new List<AccRequestVw>());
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
                        localization.GetAccResource("RequestDept"),
                        localization.GetCommonResource("branch"),
                        localization.GetAccResource("SubAccNo"),
                         localization.GetAccResource("SubAccName"),
                        localization.GetAccResource("Acc_No"),
                        localization.GetAccResource("Acc_Name"),
                        localization.GetAccResource("Amount")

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
                                worksheet.Cells[row, 3].Value = item.DepName;
                                worksheet.Cells[row, 4].Value = item.BraName;
                                worksheet.Cells[row, 5].Value = item.Code;
                                worksheet.Cells[row, 6].Value = item.Name;
                                worksheet.Cells[row, 7].Value = item.AccountCode;
                                worksheet.Cells[row, 8].Value = item.AccountName;
                                worksheet.Cells[row, 9].Value = item.Amount;
                                row++;
                            }

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;


                            var fileName = $"ReportAccRequest-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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
    }
}
