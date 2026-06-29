using AutoMapper;
using Humanizer;
using Logix.Application.Common;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Domain.ACC;
using Logix.Domain.GB;
using Logix.Domain.Main;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Differencing;
using Microsoft.Data.SqlClient.Server;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NuGet.Packaging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Polly;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class TransfersController : Controller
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


        public TransfersController(IMainServiceManager mainServiceManager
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
            var ddTypeList = await listHelper.GetList(557,hasDefault:false, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddTypeList), ddTypeList);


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
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }),hasDefault:false, defaultText: defaultText);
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
            int lang = session.Language;
            var ddlvm = new DDLViewModel();
            var ddTypeList = await listHelper.GetList(557, selectedValue: model.TransfersTypeId, hasDefault: false ,defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddTypeList), ddTypeList);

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
      
        public async Task<DDLViewModel> GetDDlWithDefault(BudgTransactionEditDto model)
        {

            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var ddTypeList = await listHelper.GetList(557, selectedValue: model.TransfersTypeId, hasDefault: false, defaultText: localization.GetResource1("Choose")); // types
            ddlvm.AddList(nameof(ddTypeList), ddTypeList);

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
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), hasDefault: false,defaultText: localization.GetResource1("Choose"));
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        #endregion "transactions_load"


        #region==========Print==

        public async Task<ActionResult> PrintAdd(string encId)
        {
            var lang = session.Language;

            try
            {
                var chk = await permission.HasPermission(1931, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة المناقلات أولا";
                    return RedirectToAction("Add");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة المناقلات أولا";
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

                            if (item.Credit == 0)
                            {
                                item.ReferenceTypeId = 1;
                            }
                            if (item.Debit == 0)
                            {
                                item.ReferenceTypeId= 2;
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

            TempData["ErrorMessage"] = "يرجى اضافة المناقلات أولا";
            return RedirectToAction("Add");
        }


        public async Task<ActionResult> PrintEdit(string encId)
        {
            var lang = session.Language;

            try
            {
                var chk = await permission.HasPermission(1931, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة االمناقلات أولا";
                    return RedirectToAction("Index");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData["ErrorMessage"] = "يرجى اضافة المناقلات أولا";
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

            TempData["ErrorMessage"] = "يرجى اضافة المناقلات أولا";
            return RedirectToAction("Edit", new { encId = encId });
        }

        #endregion


        #region "transactions"

        //=================transactions_Search================================
        #region "transactions_Search"
        //[HttpGet]
        public async Task<IActionResult> Index(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1931, PermissionType.Show);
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
            var chk = await permission.HasPermission(1931, PermissionType.Show);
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
                                   a.DocTypeId == 2 &&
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
            var chk = await permission.HasPermission(1931, PermissionType.Add);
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
                var ddl = await GetDDlWithDefaultAdd(obj.BudgTransactionDto, localization.GetResource1("All"));

                return View(obj);

            }
            await GetDDl(localization.GetResource1("Choose"));
            try
            {
               
                var AccAccountIdFrom = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileDto.AccAccountCode && x.IsDeleted == false );
                var AccAccountIdTo= await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileDto2.AccAccountCode && x.IsDeleted == false);

                obj.BudgTransactionDetaileDto.AccAccountId = AccAccountIdFrom.Data;
                obj.BudgTransactionDetaileDto2.AccAccountId = AccAccountIdTo.Data;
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
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x=>x.IsDeleted==false && x.FacilityId == _session.FacilityId);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.BudgTransactionDto.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    var ddl = await GetDDlWithDefaultAdd(obj.BudgTransactionDto, localization.GetResource1("All"));

                    return View(obj);
                }
                var items = await gbServiceManager.BudgTransactionsService.GetAll(a=> a.FacilityId == _session.FacilityId);
                long codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data.Where(x => x.FinYear == _session.FinYear && x.DocTypeId == 2 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionDto.DateGregorian.Substring(0, 4));
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.Code) ? Convert.ToInt64(t.Code) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                var AccGroupId = await accServiceManager.AccAccountService.GetOne(x => x.AccGroupId, s => s.AccAccountId == obj.BudgTransactionDetaileDto2.AccAccountId);
                obj.BudgTransactionDetaileDto.AccGroupId = AccGroupId.Data;
                obj.BudgTransactionDetaileDto.CostCenterCode = null;
                obj.BudgTransactionDetaileDto.CostCenterName = null;
                obj.BudgTransactionDetaileDto.TypeID = 1;
                obj.BudgTransactionDetaileDto.CcId = 0;

                 var AccGroupId2 = await accServiceManager.AccAccountService.GetOne(x=>x.AccGroupId,s=>s.AccAccountId == obj.BudgTransactionDetaileDto2.AccAccountId);
                obj.BudgTransactionDetaileDto2.AccGroupId = AccGroupId2.Data;
                obj.BudgTransactionDetaileDto2.CostCenterCode = null;
                obj.BudgTransactionDetaileDto2.CostCenterName = null;
                obj.BudgTransactionDetaileDto2.TypeID = 1;
                obj.BudgTransactionDetaileDto2.CcId = 0;
                vm.Children.Add(obj.BudgTransactionDetaileDto);
                vm.Children.Add(obj.BudgTransactionDetaileDto2);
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
                vm.BudgTransactionDto.DocTypeId = 2;
                vm.BudgTransactionDto.StatusId = 2;
                vm.BudgTransactionDto.IsDeleted = false;
                vm.BudgTransactionDto.CreatedOn = DateTime.UtcNow;
                vm.BudgTransactionDto.Code = code;
                vm.BudgTransactionDto.CreatedBy = (int)_session.UserId;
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
                    //return RedirectToAction(nameof(Index));
                    obj.BudgTransactionDto.Id = addRes.Data.Id;
                    return View(obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefaultAdd(obj.BudgTransactionDto, localization.GetResource1("All"));


                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                var ddl = await GetDDlWithDefaultAdd(obj.BudgTransactionDto, localization.GetResource1("All"));


                return View(obj);
            }
        }


        #endregion "transactions_Add"
        //=================transactions_Update================================
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {
            
            var chk = await permission.HasPermission(1931, PermissionType.Edit);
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

                long mainId = EncryptionHelper.Decrypt<long>(encId);
                var getItem = await gbServiceManager.BudgTransactionsService.GetForUpdate<BudgTransactionEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
              
                    var ddl = await GetDDlWithDefault(getItem.Data);
                    await filesHelper.HandleFilesEdit(mainId, 125);
                    var model = await gbServiceManager.BudgTransactionDetaileService.GetAllM(x => x.TId == mainId && x.IsDeleted == false);
                 //if (model.Data.Count() > 0) { 
                    //--------------------------------------------------------------
                    var model2 = model.Data.OrderBy(x => x.Id).FirstOrDefault();
                    var AccData = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountId == model2.AccAccountId);
                    model2.AccAccountCode = AccData.Data.AccAccountCode;
                    model2.AccAccountName = AccData.Data.AccAccountName;
                    //--------------------------------------------------------------
                    var model4 = model.Data.OrderBy(x => x.Id).LastOrDefault();
                    var AccData2 = await gbServiceManager.SubitemsService.GetOne( x => x.AccAccountId == model4.AccAccountId);
                    model4.AccAccountCode = AccData2.Data.AccAccountCode;
                    model4.AccAccountName = AccData2.Data.AccAccountName;
                    //}
                    //--------------------------------------------------------------
                    // تحويل البيانات إلى العرض
                    var viewModel = new BudgTransactionEditVM
                    {
                        BudgTransactionEditDto = getItem.Data,
                        BudgTransactionDetaileEditDto = model2,
                        BudgTransactionDetaileEditDto2 = model4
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
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto);
                return View(obj);
            }
         await GetDDlWithDefault(obj.BudgTransactionEditDto);
            try
            {
              


                if (obj.BudgTransactionDetaileEditDto.AccAccountId == 0|| obj.BudgTransactionDetaileEditDto.AccAccountId == null)
                {
                    var AccAccountIdFrom = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileEditDto.AccAccountCode && x.IsDeleted == false);
                    obj.BudgTransactionDetaileEditDto.AccAccountId = AccAccountIdFrom.Data;

                }
                if (obj.BudgTransactionDetaileEditDto2.AccAccountId == 0 || obj.BudgTransactionDetaileEditDto2.AccAccountId == null)
                {
                    var AccAccountIdTo = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileEditDto2.AccAccountCode && x.IsDeleted == false);
                    obj.BudgTransactionDetaileEditDto2.AccAccountId = AccAccountIdTo.Data;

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
                    return View(obj);
                }


                obj.BudgTransactionDetaileEditDto.CostCenterCode = null;
                obj.BudgTransactionDetaileEditDto.CostCenterName = null;
                obj.BudgTransactionDetaileEditDto.TypeID = 1;
                obj.BudgTransactionDetaileEditDto.CcId = 0;
                obj.BudgTransactionDetaileEditDto2.CostCenterCode = null;
                obj.BudgTransactionDetaileEditDto2.CostCenterName = null;
                obj.BudgTransactionDetaileEditDto2.TypeID = 1;
                obj.BudgTransactionDetaileEditDto2.CcId = 0;
                vm.Children.Add(obj.BudgTransactionDetaileEditDto);
                vm.Children.Add(obj.BudgTransactionDetaileEditDto2);

                vm.BudgTransactionEditDto.DocTypeId = 2;
                vm.BudgTransactionEditDto.StatusId = 2;
                vm.BudgTransactionEditDto.IsDeleted = false;
                vm.BudgTransactionEditDto.FinYear = _session.FinYear;
                var addRes = await gbServiceManager.BudgTransactionsService.UpdateDetaile2(vm);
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
                    await GetDDlWithDefault(obj.BudgTransactionEditDto);
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                var ddl = await GetDDlWithDefault(obj.BudgTransactionEditDto);
                return View(obj);
            }
        }

        #endregion "transactions_Update"
        //=================transactions_Delete================================

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1931, PermissionType.Delete);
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





        #region "transactions_Excel"
        public async Task<IActionResult> PrintIndex(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1931, PermissionType.Print);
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
                    string Facilityurl = await configurationHelper.GetValue(266, _session.FacilityId);

                    var facility = await accServiceManager.AccFacilityService.GetById(_session.FacilityId);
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

                        model.UserName = _session.GetData<SysUser>("user").UserFullname ?? "";
                    }
                    return View("PrintIndex", model);
                    }
                
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Index", model);

                }

                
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
                                worksheet.Cells["A1"].Value = localization.GetAccResource("Transfers");
                                worksheet.Cells["A1:I1"].Merge = true; // Merge cells for the title
                                worksheet.Cells["A1:I1"].Style.Font.Size = 16;
                                worksheet.Cells["A1:I1"].Style.Font.Bold = true;
                                worksheet.Cells["A1:I1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                int row = 2; // Starting row for data

                                // Insert table headers
                                var headers = new List<string>
                    {
                         localization.GetCoreResource("TransfersNo"),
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
                                var fileName = $"Transfers-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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

        



        #region "transactions_ Screen_Report"
        //[HttpGet]
        public async Task<IActionResult> Reportitems(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1952, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());
            await GetDDlWithDefaultAddReportitems(filter, localization.GetResource1("All"));

            try
            {

                var res = await ReportFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    var filteredRes = res.ToList();
                    var filteredModel = filteredRes.Select(item => new BudgTransactionVM2
                    {
                        BudgTransactionDto = item.BudgTransactionDto,
                        Children2 = item.Children2,
                    }).ToList();
                    model.ListModel = filteredModel;
                }
                else
                {
                    model.ListModel = new List<BudgTransactionVM2>(); // قائمة فارغة في حالة عدم وجود نتائج
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Reportitems", model);
                }
                return View("Reportitems", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("Reportitems", model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ReportitemsFilter(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1942, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());
            await GetDDlWithDefaultAddReportitems(filter, localization.GetResource1("All"));

            try
            {
                var res = await ReportFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    var filteredRes = res.ToList();
                    var filteredModel = filteredRes.Select(item => new BudgTransactionVM2
                    {
                        BudgTransactionDto = item.BudgTransactionDto,
                        Children2 = item.Children2,
                    }).ToList();
                    model.ListModel = filteredModel;
                }
                else
                {
                    model.ListModel = new List<BudgTransactionVM2>(); // قائمة فارغة في حالة عدم وجود نتائج
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Reportitems", model);
                }

                return View("Reportitems", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("Reportitems", model);
            }
        }
        [NonAction]
        public async Task<List<BudgTransactionVM2>> ReportFilter(BudgTransactionDto filter)
        {
            try
            {
                List<BudgTransactionVM2> BudgVMs = new List<BudgTransactionVM2>();

               var items = await gbServiceManager.BudgTransactionsService.GetAll(a =>
                                   a.IsDeleted == false &&
                                   a.DocTypeId == 2 &&
                                   a.FinYear == session.FinYear &&
                                   a.FacilityId == _session.FacilityId &&
                                   (filter.Code == null || (a.Code != null && a.Code.CompareTo(filter.Code) >= 0 && a.Code != null && a.Code.CompareTo(filter.Code2) <= 0)) &&
                                   (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                               );
                if (items.Succeeded)
                {

                    var res = items.Data.AsQueryable();
                    if (filter != null)
                    {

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
                            res = res.Where(s =>
                                DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                        }

                        if (filter.EndDate != null)
                        {
                            DateTime endDate = DateTime.ParseExact(filter.EndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res = res.Where(s =>
                                DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
                        }
                    }

                    foreach (var item in res)
                    {
                        var children = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a => a.IsDeleted == false && a.Finyear == _session.FinYear && a.TId == item.Id);
                        if (children.Succeeded && children.Data != null && children.Data.Count() > 0)
                        {
                            var DocTypeName = await gbServiceManager.BudgTransactionsService.GetOneVW(r => r.Id == item.Id);
                            if (DocTypeName.Succeeded)
                            {
                                item.DocTypeName = DocTypeName.Data.DocTypeName;
                            }

                            var BudgTransaction = new BudgTransactionVM2
                            {
                                BudgTransactionDto = item,
                                Children2 = children.Data.ToList(),
                            };

                            BudgVMs.Add(BudgTransaction);
                        }
                    }

                    // ============ filter by children code and name
                    if (filter != null)
                    {
                        if (!string.IsNullOrEmpty(filter.AccAccountCode))
                        {
                            BudgVMs = BudgVMs.Where(s => s.Children2.Any(d => d.AccAccountCode == filter.AccAccountCode)).ToList();
                        }

                        if (!string.IsNullOrEmpty(filter.AccAccountName))
                        {
                            BudgVMs = BudgVMs.Where(s =>
                                                    s.Children2.Any(d => d.AccAccountName != null && d.AccAccountName.Contains(filter.AccAccountName))).ToList();
                        }

                    }

                    return BudgVMs;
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

        public async Task<DDLViewModel> GetDDlWithDefaultAddReportitems(BudgTransactionDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("All"));
            }

            var ddlvm = new DDLViewModel();


            var ddTypeList = await listHelper.GetList(557, selectedValue: model.TransfersTypeId, hasDefault: false, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddTypeList), ddTypeList);


            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = "";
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


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        public async Task<ActionResult> ReportExportExcel(BudgTransactionDto filter)
        {
            try
            {
                var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());
                var res = await ReportFilter(filter);
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                    // Add title to the worksheet
                    worksheet.Cells["A1"].Value = localization.GetCoreResource("ReportTransfers");
                    worksheet.Cells["A1:I1"].Merge = true; // Merge cells for the title
                    worksheet.Cells["A1:I1"].Style.Font.Size = 16;
                    worksheet.Cells["A1:I1"].Style.Font.Bold = true;
                    worksheet.Cells["A1:I1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    int row = 2; // Starting row for data

                    // Insert table headers
                    var headers = new List<string>
                    {  localization.GetCoreResource("TransfersNo"),
                        localization.GetCoreResource("itemsNofromhim"),
                        localization.GetCoreResource("itemsNamefromhim"),
                        localization.GetCoreResource("Transferredfromhim"),
                        localization.GetCoreResource("itemsNotohim"),
                        localization.GetCoreResource("itemsNametohim"),
                         localization.GetCoreResource("Transferredtohim"),
                        localization.GetAccResource("DocDate"),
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
                        worksheet.Cells[row, 1].Value = item.BudgTransactionDto.Code;
                        foreach(var item2 in item.Children2)
                            {
                            if (item2.Debit == 0)
                            {
                                worksheet.Cells[row, 2].Value = item2.AccAccountCode;
                                if(session.Language == 1)
                                {
                                    worksheet.Cells[row, 3].Value = item2.AccAccountName;
                                }
                                else
                                {
                                    worksheet.Cells[row, 3].Value = item2.AccAccountName2;
                                }
                                worksheet.Cells[row, 4].Value = string.Format("{0:N2}", item2.Credit);
                            }
                              if (@item2.Credit == 0)
                            {
                                  worksheet.Cells[row, 5].Value = item2.AccAccountName;
                                if(session.Language == 1)
                                    {
                                    worksheet.Cells[row, 6].Value = item2.AccAccountName;

                                }
                                else
                                {
                                    worksheet.Cells[row, 6].Value = item2.AccAccountName2;
                                }
                                worksheet.Cells[row, 7].Value = string.Format("{0:N2}", item2.Debit);
                            }
                        }
                        
                        worksheet.Cells[row, 8].Value = item.BudgTransactionDto.DateGregorian;
                     
                        worksheet.Cells[row, 9].Value = item.BudgTransactionDto.Description;
                        row++;
                    }

                    // Auto-fit column widths
                    worksheet.Cells.AutoFitColumns();

                    // Save the file
                    var stream = new MemoryStream(package.GetAsByteArray());
                    stream.Position = 0;
                    var fileName = $"ReportTransfers-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                    var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    return File(stream, contentType, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return null;
            }
        }

        public async Task<IActionResult> PrintReportIndex(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1952, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());
            await GetDDlWithDefaultAddReportitems(filter, localization.GetResource1("All"));


            try
            {
                
                    var res = await ReportFilter(filter);
                    if (res != null && res.Count() > 0)
                    {
                        var filteredRes = res.ToList();
                        var filteredModel = filteredRes.Select(item => new BudgTransactionVM2
                        {
                            BudgTransactionDto = item.BudgTransactionDto,
                            Children2 = item.Children2,
                        }).ToList();
                        model.ListModel = filteredModel;
                    string Facilityurl = await configurationHelper.GetValue(266, _session.FacilityId);

                    var facility = await accServiceManager.AccFacilityService.GetById(_session.FacilityId);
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

                        model.UserName = _session.GetData<SysUser>("user").UserFullname ?? "";
                    }
                }
                    else
                    {
                        model.ListModel = new List<BudgTransactionVM2>(); // قائمة فارغة في حالة عدم وجود نتائج
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                        return View("Reportitems", model);
                    }
               
                
                return View("PrintReportIndex", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("Reportitems", model);
            }

        }


        #endregion "transactions_ Screen_Report"


        //===============================================================
        #region "transactions_ ScreenReport_ItemTransactions"
        // [HttpGet]

        public async Task<DDLViewModel> GetDDlItemTransactions(String defaultText)
        {
            var ddlvm = new DDLViewModel();

            int lang = session.Language;
            var ddTypeList = await listHelper.GetList(557, hasDefault: false, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddTypeList), ddTypeList);


            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
            var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);

            string GetGroupId = "";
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




            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<IActionResult> ItemTransactions(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1972, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetaileDto>(filter, new List<BudgTransactionDetaileDto>());
            await GetDDlItemTransactions(localization.GetResource1("All"));

            try
            {
                var res = await TransactionsFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("ItemTransactions", model);
                }
                TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                return View("ItemTransactions", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("ItemTransactions", model);
            }
        }



        [HttpPost]
        public async Task<IActionResult> ItemTransactionsFilter(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1972, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetaileDto>(filter, new List<BudgTransactionDetaileDto>());
            try
            {
                var res = await TransactionsFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("ItemTransactions", model);
                }
                TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                return View("ItemTransactions", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("ItemTransactions", model);
            }
        }

        [NonAction]
        public async Task<List<BudgTransactionDetaileDto>> TransactionsFilter(BudgTransactionDetaileDto filter)
        {
            try
            {
             

                List<BudgTransactionDetaileDto> balanceSheet = new List<BudgTransactionDetaileDto>();
                if(filter.AllYear == true)
                {
                    var items = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a =>
                            a.IsDeleted == false &&
                             a.DocTypeId != 8 &&
                            a.FacilityId == _session.FacilityId &&
                            (filter.AccAccountCodeS == null || (a.AccAccountCode != null && a.AccAccountCode.Contains(filter.AccAccountCodeS)))&&
                            (filter.AccAccountNameS == null || (a.AccAccountName != null && a.AccAccountName.Contains(filter.AccAccountNameS))) &&

                            (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                        );
                    if (items.Succeeded)
                    {

                        var res = items.Data.AsQueryable();
                        var res2 = items.Data.AsQueryable();
                        var res3 = items.Data.AsQueryable();
                        if (filter == null)
                        {
                            return balanceSheet;
                        }
                     
                        //------------رصيد إفتتاحي أول المدة--------------------------
                        var openingBalance = new BudgTransactionDetaileDto
                        {
                            DateGregorian = null,
                            AccAccountId = 0,
                            AccAccountCode = null,
                            DocTypeName = null,
                            DocTypeName2 = null,
                            Description = "رصيد إفتتاحي أول المدة",
                            Debit = 0,
                            Credit = 0,
                            Balance = res.Sum(s => s.Credit - s.Debit)
                        };

                        balanceSheet.Add(openingBalance);
                        decimal Balance = openingBalance.Balance;
                       
                       
                        if (filter.StartDate != null)
                        {
                            DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res2 = res2.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) < startDate);
                        }
                        if (filter.StartDate != null)
                        {
                            DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res2 = res2.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                        }
                        if (filter.EndDate != null)
                        {
                            DateTime endDate = DateTime.ParseExact(filter.EndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res2 = res2.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
                        }
                       
                        var balanceSheetItems = res2;
                        //------------------------رصيد مدور----------------------
                        var closingBalanceItems = new BudgTransactionDetaileDto
                        {
                            DateGregorian = null,
                            AccAccountId = 0,
                            AccAccountCode = null,
                            DocTypeName = null,
                            DocTypeName2 = null,
                            Description = "رصيد مدور",
                            Debit = balanceSheetItems.Sum(s => s.Debit),
                            Credit = balanceSheetItems.Sum(s => s.Credit),
                            Balance = Balance + balanceSheetItems.Sum(s => s.Credit - s.Debit)
                        };
                        //decimal Balance = closingBalanceItems.Balance ?? 0;
                        balanceSheet.Add(closingBalanceItems);

                       
                       
                       
                        if (filter.StartDate != null)
                        {
                            DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res3 = res3.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                        }
                        if (filter.EndDate != null)
                        {
                            DateTime endDate = DateTime.ParseExact(filter.EndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res3 = res3.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
                        }
                        if (!string.IsNullOrEmpty(filter.Description))
                        {
                            res3 = res3.Where(s => s.Description != null && s.Description.Contains(filter.Description));
                        }
                        foreach (var item in res3)
                        {


                            var openingBalanceItem = new BudgTransactionDetaileDto

                            {
                                DateGregorian = item.DateGregorian,
                                AccAccountId = item.AccAccountId,
                                AccAccountCode = item.AccAccountCode,
                                DocTypeName = item.DocTypeName,
                                DocTypeName2 = item.DocTypeName2,
                                Description = item.DocTypeName,
                                Debit = item.Debit,
                                Credit = item.Credit,
                                Balance = Balance + item.Credit - item.Debit
                            };

                            balanceSheet.Add(openingBalanceItem);
                            Balance = openingBalanceItem.Balance ;
                        }

                       
                    }


                }
                else
                {

                    var items = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a =>
                            a.IsDeleted == false &&
                            a.Finyear == session.FinYear &&
                              a.DocTypeId != 8 &&
                            a.FacilityId == _session.FacilityId &&
                            (filter.AccAccountCodeS == null || (a.AccAccountCode != null && a.AccAccountCode.Contains(filter.AccAccountCodeS))) &&
                            (filter.AccAccountNameS == null || (a.AccAccountName != null && a.AccAccountName.Contains(filter.AccAccountNameS))) &&

                            (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                        );

                    if (items.Succeeded)
                    {

                      
                       var res = items.Data.AsQueryable();
                       var res2 = items.Data.AsQueryable();
                        if (filter == null)
                        {
                            return balanceSheet;
                        }
                       
                        
                        if (filter.StartDate != null)
                        {
                            DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res = res.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) < startDate);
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
                       

                        //-----------------رصيد إفتتاحي أول المدة------------------------

                        var openingBalance = new BudgTransactionDetaileDto
                        {
                            DateGregorian = null,
                            AccAccountId = 0,
                            AccAccountCode = null,
                            DocTypeName = null,
                            DocTypeName2 = null,
                            Description = "رصيد إفتتاحي أول المدة",
                            Debit = 0,
                            Credit = 0,
                            Balance = res.Sum(s => s.Credit - s.Debit)
                        };

                        balanceSheet.Add(openingBalance);
                        decimal Balance = openingBalance.Balance ;


                      
                      
                        if (filter.StartDate != null)
                        {
                            DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res2 = res2.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                        }
                        if (filter.EndDate != null)
                        {
                            DateTime endDate = DateTime.ParseExact(filter.EndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                            res2 = res2.Where(s => DateTime.ParseExact(s.DateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
                        }
                      


                        foreach (var item in res2)
                        {


                            var openingBalanceItem = new BudgTransactionDetaileDto

                            {
                                DateGregorian = item.DateGregorian,
                                AccAccountId = item.AccAccountId,
                                AccAccountCode = item.AccAccountCode,
                                DocTypeName = item.DocTypeName,
                                DocTypeName2 = item.DocTypeName2,
                                Description = item.DocTypeName,
                                Debit = item.Debit,
                                Credit = item.Credit,
                                Balance = Balance + item.Credit - item.Debit
                            };

                            balanceSheet.Add(openingBalanceItem);
                            Balance = openingBalanceItem.Balance;
                        }

          
                    }

                }
                return balanceSheet;
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion "transactions_ Screen_Report"
        #region "transactions_Report_Excel"

        public async Task<IActionResult> PrintItemIndex(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1972, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetaileDto>(filter, new List<BudgTransactionDetaileDto>());

            await GetDDlItemTransactions(localization.GetResource1("All"));

            try
            {
                
                    var res = await TransactionsFilter(filter);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                    string Facilityurl = await configurationHelper.GetValue(266, _session.FacilityId);

                    var facility = await accServiceManager.AccFacilityService.GetById(_session.FacilityId);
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

                        model.UserName = _session.GetData<SysUser>("user").UserFullname ?? "";
                    }

                    return View("PrintItemIndex", model);
                }
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("ItemTransactions", model);
                }
            
                  
             

            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("ItemTransactions", model);
            }

        }

        [HttpPost]
        public async Task<IActionResult> ItemExportExcel(BudgTransactionDetaileDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetaileDto>(filter, new List<BudgTransactionDetaileDto>());
            await GetDDlItemTransactions(localization.GetResource1("All"));

            try
            {
                var res = await TransactionsFilter(filter);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // Starting row for data

                            // Add title to the file
                            string title = localization.GetCoreResource("Itemaccountstatement");
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 6].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetCommonResource("Tdate"),
                        localization.GetAccResource("Description"),
                        localization.GetAccResource("TransactionType"),
                        localization.GetAccResource("Debit"),
                        localization.GetAccResource("Credit"),
                        localization.GetAccResource("Balance")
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
                             
                               decimal SumCredit = 0;
                            decimal SumDebit = 0;
                            decimal SumBalance = 0;

                            // Loop through data and insert rows
                            foreach (var item in res)
                            {
                                worksheet.Cells[row, 1].Value = item.DateGregorian;
                                worksheet.Cells[row, 2].Value = item.Description;
                                worksheet.Cells[row, 3].Value = item.DocTypeName;
                                worksheet.Cells[row, 4].Value = string.Format("{0:N2}",item.Credit);
                                worksheet.Cells[row, 5].Value = string.Format("{0:N2}", item.Debit);
                                worksheet.Cells[row, 6].Value = string.Format("{0:N2}", item.Balance);

                                row++;

                                // Calculate totals
                                SumCredit += item.Credit;
                                SumDebit += item.Debit;
                            }

                            // Calculate balance
                            SumBalance = SumCredit - SumDebit;

                            // Insert the totals row
                            worksheet.Cells[row, 1].Value = "Total";
                            worksheet.Cells[row, 4].Value = string.Format("{0:N2}", SumCredit);
                            worksheet.Cells[row, 5].Value = string.Format("{0:N2}", SumDebit);
                            worksheet.Cells[row, 6].Value = string.Format("{0:N2}", SumBalance);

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

                            var fileName = $"ReportitemsTransactions-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);
                        }
                }

                return View("ItemTransactions", model);
            }
            catch (Exception exp)
            {
                TempData["error"] = $"EXP: {exp.Message}";
                return View("ItemTransactions", model);
            }
        }



        #endregion "transactions_Report_Excel"
        
    }

}
