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
using Microsoft.CodeAnalysis.Operations;
using YamlDotNet.Core.Tokens;
using Logix.Domain.ACC;
using OfficeOpenXml.Style;
using System.Drawing;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.SAL;
using Logix.Domain.SAL;
using Logix.Infrastructure.Resources;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class LinksController: Controller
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


        public LinksController(IMainServiceManager mainServiceManager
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
            var ddCustomerTypesList = listHelper.GetFromList<long>(deCustomerType.Select(s => new DDListItem<long> { Name = s.CusTypeName, Value = s.TypeId }), hasDefault:false, defaultText: defaultText);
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
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(BudgTransactionLinksDto model, string defaultText)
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

        public async Task<DDLViewModel> GetDDlWithDefault(BudgTransactionLinksEditDto model, String defaultText)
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
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: model.DeptID??0, defaultText: defaultText);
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
        #endregion "transactions_load"




        #region "transactions"

        //=================transactions_Search================================
        #region "transactions_Search"
     
        public async Task<IActionResult> Index(BudgTransactionLinksDto filter)
        {
            var chk = await permission.HasPermission(1935, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionLinksDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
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
        public async Task<IActionResult> IndexFilter(BudgTransactionLinksDto filter)
        {
            var chk = await permission.HasPermission(1935, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionLinksDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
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

        public async Task<IQueryable<BudgTransactionVw>?> Filter(BudgTransactionLinksDto filter)
        {
            try
            {

                var items = await gbServiceManager.BudgTransactionsService.GetAllVW(a =>
                                 a.FlagDelete == false &&
                                 a.DocTypeId == 5 &&
                                 a.FinYear == session.FinYear &&
                                 a.FacilityId == _session.FacilityId &&
                                 (filter.Code == null || (a.Code != null && a.Code.CompareTo(filter.Code) >= 0 && a.Code != null && a.Code.CompareTo(filter.Code2) <= 0)) &&
                                 (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                              && (filter.AccAccountTypeS > 0 ? a.AccAccountType == filter.AccAccountTypeS : true)

                               && (filter.CustomerCodeS == null || (a.CustomerCode != null && a.CustomerCode.Contains(filter.CustomerCodeS)))
                                 && (filter.CustomerNameS == null || (a.CustomerName != null && a.CustomerName.Contains(filter.CustomerNameS)))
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
                        var details = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x=>x.IsDeleted==false&& x.FacilityId==_session.FacilityId);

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
        //public async Task<ActionResult> Add()
        //{

        //    var chk = await permission.HasPermission(1935, PermissionType.Add);
        //    if (!chk)
        //    {
        //        return View("AccessDenied");
        //    }
        //    session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());
        //    await GetDDl(localization.GetResource1("Choose"));
        //    //return view with dto to take the default value of DateGregorian->(dateTime.Now)

        //    return View(new BudgTransactionVM());
        //}
        ///من عرض سعر
        public async Task<IActionResult> Add(string? LinksCode)
        {
            var chk = await permission.HasPermission(1935, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            var viewModel = new BudgTransactionLinksVM();
            session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());

            if (!string.IsNullOrEmpty(LinksCode))
            {
                var mainCode = EncryptionHelper.Decrypt<string>(LinksCode);
                if (!string.IsNullOrEmpty(mainCode))
                {

                    var getItem = await gbServiceManager.BudgTransactionsService.GetOneVW(a => a.Code == mainCode && a.DocTypeId == 8 && a.FlagDelete == false);
                    if (getItem.Succeeded && getItem.Data != null)
                    {
                        var isExist = await gbServiceManager.BudgTransactionsService.GetOne(c => c.ReferenceNo == getItem.Data.Id && c.IsDeleted == false);
                        if (isExist.Succeeded && isExist.Data != null)
                        {
                            TempData.AddErrorMessage("قد تم مسبقا تحويل الى  ارتباط نهائي");
                            return RedirectToAction("Index", "LinksInitial");
                        }
                        await filesHelper.HandleFilesAdd(getItem.Data.Id, 125);
                        var model = await gbServiceManager.BudgTransactionDetaileService.GetAll(x => x.TId == getItem.Data.Id && x.IsDeleted == false);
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
                        string CostCenterCode = "";
                        string CostCenterName = "";

                        var CostCenters = await accServiceManager.AccCostCenterService.GetById(getItem.Data.CcId ?? 0);
                        if (CostCenters.Succeeded)
                        {
                           CostCenterCode = CostCenters.Data.CostCenterCode;
                            if (lang == 1)
                            {
                                CostCenterName = CostCenters.Data.CostCenterName;
                            }
                            else
                            {
                                CostCenterName = CostCenters.Data.CostCenterName2;
                            }
                        }
                        var BudgDto = new BudgTransactionLinksDto
                        {
                            Id = getItem.Data.Id,
                            ProjectName = getItem.Data.ProjectNameLink,
                            CostCenterCode = CostCenterCode,
                            CostCenterName = CostCenterName,
                            CcId= getItem.Data.CcId,
                            DeptID= getItem.Data.DeptID,
                            ReferenceCode = getItem.Data.Code,
                            ReferenceNo = getItem.Data.Id,

                        };

                        viewModel.BudgTransactionLinksDto = BudgDto;
                        var ddl = await GetDDlWithDefaultAdd(viewModel.BudgTransactionLinksDto, localization.GetResource1("Choose"));

                        viewModel.BudgTransactionDetaileDto = model2;

                       

                    }
                    //--------------------------------------------------------------
                    // تحويل البيانات إلى العرض

                    return View(viewModel);
                    }
                }
            await GetDDl(defaultText: "choose");



            return View(viewModel);
        }


        public async Task<IActionResult> GetLinksInitialData(string code)
        {
            //await GetDDl(defaultText: "choose");

            try
            {
                var viewModel = new BudgTransactionLinksVM();
                session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());

                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code) || code == "0")
                {
                    return Ok(viewModel);
                }

                var getItem = await gbServiceManager.BudgTransactionsService.GetOneVW(a => a.Code == code && a.DocTypeId == 8 && a.FlagDelete == false);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var isExist = await gbServiceManager.BudgTransactionsService.GetOne(c => c.ReferenceNo == getItem.Data.Id && c.IsDeleted == false);
                    if (isExist.Succeeded && isExist.Data != null)
                    {
                        //TempData.AddErrorMessage("قد تم مسبقا تحويل الى  ارتباط نهائي");
                        //return RedirectToAction("Add", "Links");

                    }
                    await filesHelper.HandleFilesEdit(getItem.Data.Id, 125);
                    var model = await gbServiceManager.BudgTransactionDetaileService.GetOne(x => x.TId == getItem.Data.Id && x.IsDeleted == false);

                    //--------------------------------------------------------------
                    var model2 = model.Data;
                    var accData = await gbServiceManager.SubitemsService.GetOne(x => x.AccAccountId == model2.AccAccountId);

                    if (accData.Succeeded)
                    {
                        model2.AccAccountCode = accData.Data.AccAccountCode;
                        model2.AccAccountName = accData.Data.AccAccountName;
                    }
                    else
                    {
                        TempData.AddErrorMessage($"البند رقم {model2.AccAccountId} غير موجود");
                        return RedirectToAction(nameof(Index));
                    }

                    int lang = session.Language;
                    var sysCustomer = await mainServiceManager.SysCustomerService.GetById(getItem.Data.CustomerId ?? 0);

                    if (sysCustomer.Succeeded)
                    {
                        getItem.Data.CustomerCode = sysCustomer.Data.Code;

                        if (lang == 1)
                        {
                            getItem.Data.CustomerName = sysCustomer.Data.Name;
                        }
                        else
                        {
                            getItem.Data.CustomerName = sysCustomer.Data.Name2;
                        }
                    }

                    string costCenterCode = "";
                    string costCenterName = "";

                    var costCenters = await accServiceManager.AccCostCenterService.GetById(getItem.Data.CcId ?? 0);
                    if (costCenters.Succeeded)
                    {
                        costCenterCode = costCenters.Data.CostCenterCode;
                        if (lang == 1)
                        {
                            costCenterName = costCenters.Data.CostCenterName;
                        }
                        else
                        {
                            costCenterName = costCenters.Data.CostCenterName2;
                        }
                    }

                    var budgDto = new BudgTransactionLinksDto
                    {
                        Id = getItem.Data.Id,
                        ProjectName = getItem.Data.ProjectNameLink,
                        CostCenterCode = costCenterCode,
                        CostCenterName = costCenterName,
                        CcId = getItem.Data.CcId,
                        DeptID = getItem.Data.DeptID,
                        //DeptIDe = (int)getItem.Data.DeptID,
                        ReferenceCode = getItem.Data.Code,
                        ReferenceNo = getItem.Data.Id,
                        AccAccountCode = model2.AccAccountCode,
                        AccAccountName = model2.AccAccountName,

                        AccAccountId = model2.AccAccountId??0,
                        Amount = model2.Debit,
                        
                    };

                    viewModel.BudgTransactionLinksDto = budgDto;
                    await filesHelper.HandleFilesAdd(budgDto.Id, 125);

                    //var ddl = await GetDDlWithDefaultAdd(viewModel.BudgTransactionLinksDto, localization.GetResource1("Choose"));

                    //viewModel.BudgTransactionDetaileDto = model2;

                    return Ok(budgDto);
                }

                return Ok(new BudgTransactionLinksDto());
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetFiles()
        {
            return PartialView("_AddFiles", 125);
        }

        [HttpPost]
        public async Task<IActionResult> Add(BudgTransactionLinksVM obj, IFormFile? file)
        {
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                return View(obj);

            }
            await GetDDl(localization.GetResource1("Choose"));

            try
            {


                var isExist = await gbServiceManager.BudgTransactionsService.GetOne(c => c.ReferenceNo == obj.BudgTransactionLinksDto.ReferenceNo && c.IsDeleted == false);
                if (isExist.Succeeded && isExist.Data != null)
                {
                    var ddl = await GetDDlWithDefaultAdd(obj.BudgTransactionLinksDto, localization.GetResource1("Choose"));
                    TempData.AddErrorMessage("لا يمكنك  التحويل   قد تم مسبقا تحويل الى  ارتباط نهائي");

                    return View(obj);
                }

                var AccAccountIdFrom = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileDto.AccAccountCode && x.IsDeleted == false);

                obj.BudgTransactionDetaileDto.AccAccountId = AccAccountIdFrom.Data;
                if (file != null && file.Length > 0)
                {
                    var addFile = await filesHelper.SaveFile(file, "AllFiles");
                    if (!string.IsNullOrEmpty(addFile))
                    {
                        obj.BudgTransactionLinksDto.AttachFile = addFile;
                    }
                }
                var vm = new BudgTransactionLinksVM { BudgTransactionLinksDto = obj.BudgTransactionLinksDto };
                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.BudgTransactionLinksDto.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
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
                    var filteredItems = items.Data.Where(x => x.FinYear == _session.FinYear && x.DocTypeId ==5 && x.FacilityId == _session.FacilityId && x.DateGregorian.Substring(0, 4) == vm.BudgTransactionLinksDto.DateGregorian.Substring(0, 4));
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
                vm.BudgTransactionLinksDto.PeriodId = _session.PeriodId;
                vm.BudgTransactionLinksDto.CurrencyId = int.Parse(CurrencyId);
                vm.BudgTransactionLinksDto.ExchangeRate = Exchange.ExchangeRate;
                vm.BudgTransactionLinksDto.FacilityId = _session.FacilityId;
                vm.BudgTransactionLinksDto.FinYear = _session.FinYear;
                vm.BudgTransactionLinksDto.DocTypeId = 5;
                vm.BudgTransactionLinksDto.StatusId = 2;
                vm.BudgTransactionLinksDto.IsDeleted = false;
                vm.BudgTransactionLinksDto.CreatedOn = DateTime.UtcNow;
                vm.BudgTransactionLinksDto.Code = code;
                vm.BudgTransactionLinksDto.CreatedBy = (int)_session.UserId;

                var CustomerId = await mainServiceManager.SysCustomerService.GetOne(s => s.Id, x => x.Code == vm.BudgTransactionLinksDto.CustomerCode && x.IsDeleted == false && x.CusTypeId == vm.BudgTransactionLinksDto.AccAccountType);
                vm.BudgTransactionLinksDto.CustomerId =CustomerId.Data;
                var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == vm.BudgTransactionLinksDto.CostCenterCode && x.IsDeleted == false);
                vm.BudgTransactionLinksDto.CcId = CostCenterId.Data;




                var addRes = await gbServiceManager.BudgTransactionsService.AddLinks(vm);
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
                    obj.BudgTransactionLinksDto.Id = addRes.Data.Id;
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
           
            var chk = await permission.HasPermission(1935, PermissionType.Edit);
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
                var getItem = await gbServiceManager.BudgTransactionsService.GetForUpdate<BudgTransactionLinksEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var ddl = await GetDDlWithDefault(getItem.Data,localization.GetResource1("Choose"));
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
                    var viewModel = new BudgTransactionLinksEditVM
                    {
                        BudgTransactionLinksEditDto = getItem.Data,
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
        public async Task<IActionResult> Edit(BudgTransactionLinksEditVM obj)
        {
            

            if (!ModelState.IsValid)
            {
                var ddl = await GetDDlWithDefault(obj.BudgTransactionLinksEditDto, localization.GetResource1("Choose"));
                return View(obj);
            }

            try
            {

                var CustomerId = await mainServiceManager.SysCustomerService.GetOne(s => s.Id, x => x.Code == obj.BudgTransactionLinksEditDto.CustomerCode && x.IsDeleted == false && x.CusTypeId == obj.BudgTransactionLinksEditDto.AccAccountType);
                obj.BudgTransactionLinksEditDto.CustomerId = CustomerId.Data;
                var CostCenterId = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId, x => x.CostCenterCode == obj.BudgTransactionLinksEditDto.CostCenterCode && x.IsDeleted == false);
                obj.BudgTransactionLinksEditDto.CcId = CostCenterId.Data;


                if (obj.BudgTransactionDetaileEditDto.AccAccountId == 0 || obj.BudgTransactionDetaileEditDto.AccAccountId == null)
                {
                    var AccAccountIdFrom = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.BudgTransactionDetaileEditDto.AccAccountCode && x.IsDeleted == false);
                    obj.BudgTransactionDetaileEditDto.AccAccountId = AccAccountIdFrom.Data;

                }
              


                var vm = new BudgTransactionLinksEditVM { BudgTransactionLinksEditDto = obj.BudgTransactionLinksEditDto };

                var dateFormat = "yyyy/MM/dd";
                var PeriodData = await accServiceManager.AccPeriodsService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                var PeriodData2 = PeriodData.Data
                    .Where(p => p.FinYear == _session.FinYear &&
                                DateTime.TryParseExact(obj.BudgTransactionLinksEditDto.DateGregorian, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate) &&
                                parsedDate.Date >= DateTime.ParseExact(p.PeriodStartDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date &&
                                parsedDate.Date <= DateTime.ParseExact(p.PeriodEndDateGregorian, dateFormat, CultureInfo.InvariantCulture).Date)
                    .Count();
                if (PeriodData2 == 0)
                {
                    TempData.AddWarningMessage("DateOutOfPERIOD");
                    var ddl = await GetDDlWithDefault(obj.BudgTransactionLinksEditDto, localization.GetResource1("Choose"));

                    return View(obj);
                }
                obj.BudgTransactionDetaileEditDto.CostCenterCode = null;
                obj.BudgTransactionDetaileEditDto.CostCenterName2 = null;
                obj.BudgTransactionDetaileEditDto.TypeID = 1;
                obj.BudgTransactionDetaileEditDto.CcId = 0;
                vm.Children.Add(obj.BudgTransactionDetaileEditDto);
                vm.BudgTransactionLinksEditDto.DocTypeId = 5;
                vm.BudgTransactionLinksEditDto.StatusId = 2;
                vm.BudgTransactionLinksEditDto.IsDeleted = false;
                vm.BudgTransactionLinksEditDto.FinYear = _session.FinYear;
                var addRes = await gbServiceManager.BudgTransactionsService.UpdateLinks(vm);
                if (addRes.Succeeded)
                {
                    await filesHelper.UpdateFiles(addRes.Data.Id, 125);
                    var ddl = await GetDDlWithDefault(obj.BudgTransactionLinksEditDto, localization.GetResource1("Choose"));

                    TempData.AddSuccessMessage("success");
                    //return RedirectToAction(nameof(Index));
                    return View(obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj.BudgTransactionLinksEditDto, localization.GetResource1("Choose"));
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                var ddl = await GetDDlWithDefault(obj.BudgTransactionLinksEditDto, localization.GetResource1("Choose"));

                TempData.AddErrorMessage($"{ex.Message}");

                return View(obj);
            }
        }

        #endregion "transactions_Update"
        //=================transactions_Delete================================

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1935, PermissionType.Delete);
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
        public async Task<IActionResult> PrintIndex(BudgTransactionLinksDto filter)
        {
            var chk = await permission.HasPermission(1935, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionLinksDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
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
        public async Task<IActionResult> ExportExcel(BudgTransactionLinksDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<BudgTransactionLinksDto, BudgTransactionVw>(filter, new List<BudgTransactionVw>());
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
                                worksheet.Cells["A1"].Value = localization.GetCoreResource("Finalcorrelation");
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
                                var fileName = $"Links-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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
     
        public async Task<ActionResult> PrintLinKs(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1935, PermissionType.Print);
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

        public async Task<ActionResult> PrintLinKsEdit(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1935, PermissionType.Print);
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
                    var DeptName=  await mainServiceManager.SysDepartmentService.GetOne(S=>S.Name,x=>x.Id== Budg.Data.DeptID);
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
                            ProjectName= Budg.Data.ProjectNameLink,
                            DateGregorian= Budg.Data.DateGregorian,
                            DeptName= DeptName.Data,
                            AccAccountName= AccAccountName.Data,
                            ItemsName= ItemsName,
                            ItemsNo= ItemsNo,
                            Amount= Amount,
                            Code= Budg.Data.Code,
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
        //=================transactions_Report================================
        #region "transactions_ Screen_Report"
        #region "transactions_Search"
        //[HttpGet]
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

        public async Task<IActionResult> Reportitems(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1949, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetailesVw>(filter, new List<BudgTransactionDetailesVw>());
            await GetDDlWithDefaultREp(filter, localization.GetResource1("All"));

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
            var chk = await permission.HasPermission(1939, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetailesVw>(filter, new List<BudgTransactionDetailesVw>());
            await GetDDlWithDefaultREp(filter, localization.GetResource1("All"));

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
        public async Task<IQueryable<BudgTransactionDetailesVw>?> ReportFilter(BudgTransactionDetaileDto filter)
        {
            try
            {

                var items = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a =>
                               a.IsDeleted == false &&
                               a.DocTypeId == 5 &&
                               a.FacilityId == _session.FacilityId &&
                               (filter.Code == null || (a.Code != null && a.MCode.CompareTo(filter.Code) >= 0 && a.Code != null && a.MCode.CompareTo(filter.Code2) <= 0)) &&
                               (filter.Description == null || (a.Description != null && a.Description.Contains(filter.Description)))
                            && (filter.AccAccountType > 0 ? a.AccAccountType == filter.AccAccountType : true)
                            && (filter.AccAccountCodeS == null || (a.AccAccountCode != null && a.AccAccountCode.Contains(filter.AccAccountCodeS)))
                            && (filter.AccAccountNameS == null || (a.AccAccountName != null && a.AccAccountName.Contains(filter.AccAccountNameS)))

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
        #region "transactions_Report_Excel"
        public async Task<IActionResult> PrintReportIndex(BudgTransactionDetaileDto filter)
        {
            var chk = await permission.HasPermission(1949, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDetaileDto, BudgTransactionDetailesVw>(filter, new List<BudgTransactionDetailesVw>());
            await GetDDlWithDefaultREp(filter, localization.GetResource1("All"));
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
            try
            {
                var res = await ReportFilter(filter);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            // Add title to the worksheet
                            worksheet.Cells["A1"].Value = localization.GetCoreResource("Finallinkreport"); 
                            worksheet.Cells["A1:I1"].Merge = true; // Merge cells for the title
                            worksheet.Cells["A1:I1"].Style.Font.Size = 16;
                            worksheet.Cells["A1:I1"].Style.Font.Bold = true;
                            worksheet.Cells["A1:I1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            int row = 2; // Starting row for data

                            // Insert table headers
                            var headers = new List<string>
                    {
                         localization.GetCoreResource("linkNo"),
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
                                worksheet.Cells[row, 5].Value = string.Format("{0:N2}", item.Debit);
                                worksheet.Cells[row, 6].Value = item.Description;
                                row++;
                            }

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;
                            var fileName = $"ReportLinks-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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


        #endregion "transactions_Report_Excel"

        #endregion "transactions_ Screen_Report"
    }
}

