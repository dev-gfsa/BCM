using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Logix.Application.Extensions;

using Logix.Application.Common;
using System.Globalization;
using Logix.Application.DTOs.GB;
using System.Security.Principal;
using Microsoft.CodeAnalysis.Differencing;
using Microsoft.IdentityModel.Tokens;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using OfficeOpenXml;
using System.Collections.Generic;
using Logix.Application.DTOs.Main;
using Logix.Application.Services.PM;
using Logix.Infrastructure.Resources;
using AutoMapper.Execution;
using System.Configuration;
using System.Numerics;
using WhatsappBusiness.CloudApi.Response;
using Logix.Domain.GB;
using Microsoft.CodeAnalysis;
using System;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using AutoMapper;
using Autofac.Core;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.SAL;
using NuGet.Packaging;
using Castle.MicroKernel;

namespace Logix.MVC.Areas.GB.Controllers
{
    [Area("GB")]
    public class SubitemsController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IGbServiceManager gbServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IPMServiceManager pMServiceManager;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly ILocalizationService localization;
        private readonly IDDListHelper listHelper;
        private readonly IExportService exportService;
        private readonly IMapper mapper;
        private readonly ISessionHelper _session;
        public SubitemsController(IMainServiceManager mainServiceManager
            , IAccServiceManager accServiceManager, IGbServiceManager gbServiceManager, IPermissionHelper permission, ISessionHelper session
            ,IPMServiceManager pMServiceManager
            , ISysConfigurationHelper configurationHelper,
            ILocalizationService localization
            , IDDListHelper listHelper
            , IExportService exportService
            , IMapper mapper

            )
        {
            this.mainServiceManager = mainServiceManager;
            this.accServiceManager = accServiceManager;
            this.gbServiceManager = gbServiceManager;
            this.permission = permission;
            this.pMServiceManager = pMServiceManager;
            this.configurationHelper = configurationHelper;
            this.localization = localization;
            this.listHelper = listHelper;
            this.exportService = exportService;
            this.mapper = mapper;
            this._session = session;
        }

        //=================transactions_load================================

        #region "transactions_load"
        public async Task<DDLViewModel> GetDDl(string defaultText)
        {
            int lang = _session.Language;
            var ddlvm = new DDLViewModel();
            

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 &&d.FacilityId==_session.FacilityId);
            var depts = allDepts.Data;
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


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
            var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deParent = allParent.Data;
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-"  +"ح/" +(s.AccAccountName)): (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW(d => d.IsDeleted == false);
            var deCurrency = allCurrency.Data;

            var ddCurrencysList = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCurrencysList), ddCurrencysList);
            ///////////////////
                     var FinYear = await accServiceManager.AccFinancialYearService.GetAll(d => d.IsDeleted == false && d.FinState==1 && d.FacilityId==_session.FacilityId);
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }),selectedValue: _session.FinYear, hasDefault: true, defaultText: defaultText);
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false && d.FacilityId == _session.FacilityId);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }),  defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            var dddurationList = await listHelper.GetList(571, hasDefault: true, defaultText: defaultText); // types
            ddlvm.AddList(nameof(dddurationList), dddurationList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(SubitemsDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && d.FacilityId == _session.FacilityId);
            var depts = allDepts.Data;
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(model.DeptID ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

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

            
            var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deParent = allParent.Data;
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), selectedValue: (long)(model.AccAccountParentId ?? 0), defaultText: localization.GetResource1("Choose"));
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW(d=>d.IsDeleted==false);
            var deCurrency = allCurrency.Data;

            var ddCurrencysList = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: localization.GetResource1("Choose"));
            ddlvm.AddList(nameof(ddCurrencysList), ddCurrencysList);

            var FinYear = await accServiceManager.AccFinancialYearService.GetAll(d => d.IsDeleted == false && d.FinState == 1 && d.FacilityId == _session.FacilityId);
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), selectedValue: model.FinYear??0, hasDefault: true, defaultText: localization.GetResource1("Choose"));
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            //----------------------
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), selectedValue: model.AccGroupId ?? 0, defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false && d.FacilityId == _session.FacilityId);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            var dddurationList = await listHelper.GetList(571, selectedValue: model.duration ??0, hasDefault: true, defaultText: defaultText); // types
            ddlvm.AddList(nameof(dddurationList), dddurationList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(SubitemsEditDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && d.FacilityId == _session.FacilityId);
            var depts = allDepts.Data;
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(model.DeptID ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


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
             
            var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);

            var deParent = allParent.Data;
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccAccountName : s.AccAccountName2 ?? s.AccAccountName, Value = s.AccAccountId }), selectedValue: (long)(model.AccAccountParentId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW(d => d.IsDeleted == false);
            var deCurrency = allCurrency.Data;
            var ddCurrencysList = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(model.CurrencyId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCurrencysList), ddCurrencysList);
            var FinYear = await accServiceManager.AccFinancialYearService.GetAll(d => d.IsDeleted == false && d.FinState == 1 && d.FacilityId == _session.FacilityId);
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), selectedValue: model.FinYear ?? 0, hasDefault: true, defaultText: localization.GetResource1("Choose"));
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            //----------------------
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), selectedValue: model.AccGroupId ?? 0, defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false && d.FacilityId == _session.FacilityId);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            var dddurationList = await listHelper.GetList(571, selectedValue: model.duration ?? 0, hasDefault: true, defaultText: defaultText); // types
            ddlvm.AddList(nameof(dddurationList), dddurationList);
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

                var Parents = listHelper.GetFromList<long>(allParent.Data.OrderBy(d => d.AccAccountName).Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), hasDefault: true, defaultText: localization.GetResource1("Choose"));

                return Json(new { Parents });
            }
            else
            {

                var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted == false && d.AccGroupId == AccGroupId && d.FacilityId == _session.FacilityId);

                var Parents = listHelper.GetFromList<long>(allParent.Data.OrderBy(d => d.AccAccountName).Select(s => new DDListItem<long> { Name = lang == 1 ? (s.AccAccountCode + "-" + "ح/" + (s.AccAccountName)) : (s.AccAccountCode + "-" + "ِAcc/" + (s.AccAccountName2)) ?? s.AccAccountName, Value = s.AccAccountId }), hasDefault: true, defaultText: localization.GetResource1("Choose"));

                return Json(new { Parents });
            }
        }

        #endregion "transactions_load"



        //=================transactions================================

        #region "transactions"

        //=================transactions_Search================================
        #region "transactions_Search"
        //[HttpGet]
        public async Task<IActionResult> Index(SubitemsDto filter)
        {
            var chk = await permission.HasPermission(1928, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SubitemsDto, AccAccountsVw>(filter, new List<AccAccountsVw>());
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
        public async Task<IActionResult> IndexFilter(SubitemsDto filter)
        {
            var chk = await permission.HasPermission(1928, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SubitemsDto, AccAccountsVw>(filter, new List<AccAccountsVw>());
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
        

        public async Task<IQueryable<AccAccountsVw>?> Filter(SubitemsDto filter)
        {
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



                var items = await gbServiceManager.SubitemsService.GetAllVW(a =>
                                   a.FlagDelete == false &&
                                    AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString())
                                   &&a.FacilityId == _session.FacilityId &&
                                   (filter.Code == null || (a.AccAccountCode != null && a.AccAccountCode.CompareTo(filter.Code) >= 0 && a.AccAccountCode != null && a.AccAccountCode.CompareTo(filter.Code2) <= 0)) &&
                                   (filter.AccAccountCodeS == null || (a.AccAccountCode != null && a.AccAccountCode.Contains(filter.AccAccountCodeS)))
                                 && (filter.AccAccountNameS == null || (a.AccAccountName != null && a.AccAccountName.Contains(filter.AccAccountNameS)))
                                   && (filter.AccAccountParentId > 0 ? a.AccAccountParentId == filter.AccAccountParentId : true)
                                   && (filter.DeptID > 0 ? a.DeptID == filter.DeptID : true)
                                    && (filter.IsActive != null? a.IsActive == filter.IsActive : true)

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


        //=================transactions_ADD================================
        #region "transactions_ADD"
        public async Task<ActionResult> Add()
        {
            int lang = _session.Language;
            var chk = await permission.HasPermission(1928, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(localization.GetResource1("Choose"));
            var BranchList = new List<BranchListVM>();
            var getBranch = await mainServiceManager.InvestBranchService.GetAll(x=>x.Isdel== false && x.FacilityId == _session.FacilityId);
            if (getBranch.Succeeded && getBranch.Data != null)
            {
                foreach (var item in getBranch.Data)
                {
                    BranchList.Add(new BranchListVM { BranchId = item.BranchId, BraName = lang == 1 ? item.BraName : item.BraName2 ?? item.BraName, Selected = false });
                }
            }
           
            var obj = new SubitemsDto { BranchList = BranchList };
            return View(obj);
        }

        [HttpPost]
        public async Task<IActionResult> Add(SubitemsDto obj)
        {
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                return View(obj);

            }
            try
            {

                var AccountLevel = await gbServiceManager.SubitemsService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
             string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);
           
             
                if (obj.Numbring == false && string.IsNullOrEmpty(obj.AccAccountCode))
                {

                    TempData.AddWarningMessage("EnterItemsnumberfirst");
                  
                    var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                    return View(obj);
                }
               
                if (!string.IsNullOrEmpty(obj.AccAccountCode) && obj.Numbring == false)
                {
                    var AccAccountCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode== obj.AccAccountCode && s.FacilityId == _session.FacilityId);
                    if(AccAccountCode.Succeeded)
                    {
                        if (AccAccountCode.Data.Count()>0)
                        {
                            
                            TempData.AddWarningMessage("ItemsNumberAlready");
                           
                            var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                            return View(obj);
                        }

                    }
              
                }
                if (AccountLevel.Data!=null )
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        TempData.AddWarningMessage("levelItemsConfiguration");
                        var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                    if(AccountLevel.Data>= int.Parse(subAccountLevel)) {
                        
                        TempData.AddWarningMessage("Itemslargerlevel");
                  
                        var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {
                        TempData.AddWarningMessage("Itemslargerlevel");
                     
                        var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                 
                    if (obj.IsSub ==false)
                    {
                        if (int.Parse(subAccountLevel)!= AccountLevel.Data + 1)
                        {
                            TempData.AddWarningMessage("subItemsLevel");
                            var ddl = await GetDDlWithDefaultAdd(obj, localization.GetResource1("Choose"));
                            return View(obj);
                        }
                    }
                  
                    
                }

                var Branch = "";
                if (obj.BranchList != null)
                {
                    foreach (var Br in obj.BranchList)
                    {
                        if (Br != null && Br.Selected)
                        {
                            if (!string.IsNullOrEmpty(Branch))
                            {
                                Branch += $",{Br.BranchId}";
                            }
                            else
                            {
                                Branch += $"{Br.BranchId}";
                            }
                        }
                    }
                }
                obj.Branches = Branch;
                obj.CreatedBy = (int)_session.UserId;
                obj.FacilityId = _session.FacilityId;
                obj.CreatedOn = DateTime.UtcNow;
                obj.AccountLevel = AccountLevel.Data;

                var Subitems = await gbServiceManager.SubitemsService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
              
                long codeAut = 0; 
                if (Subitems.Succeeded)
                {
                    var filteredItems = Subitems.Data.Where(x=> x.IsDeleted==false&& x.FacilityId == _session.FacilityId );
                    codeAut = filteredItems.Select(t => !string.IsNullOrEmpty(t.AccAccountCode) ? Convert.ToInt64(t.AccAccountCode) : 0).DefaultIfEmpty().Max() + 1;
                }
                string code = codeAut.ToString().PadLeft(5, '0');
                obj.AccAccountCode = code;
                var addRes = await gbServiceManager.SubitemsService.Add(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    obj = new SubitemsDto();
                    return View(obj);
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
                TempData.AddErrorMessage($"{ex.Message}");


                 var ddl = await GetDDl(localization.GetResource1("Choose"));

                return View(obj);
            }
        }


        #endregion "transactions_Add"


        //=================transactions_Update================================
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {
            int lang = _session.Language;
            var chk = await permission.HasPermission(1928, PermissionType.Edit);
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
                var editItem = new SubitemsEditDto();
                var getItem = await gbServiceManager.SubitemsService.GetForUpdate<SubitemsEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    editItem = getItem.Data;


               
                   

                    var BranchList = new List<BranchListVM>();
                    var getBranch = await mainServiceManager.InvestBranchService.GetAll(x => x.Isdel == false && x.FacilityId == _session.FacilityId);
                    if (getBranch.Succeeded && getBranch.Data != null)
                    {
                        foreach (var item in getBranch.Data)
                        {
                            BranchList.Add(new BranchListVM { BranchId = item.BranchId, BraName = lang == 1 ? item.BraName : item.BraName2 ?? item.BraName, Selected = false });
                        }
                    }
                 
                    var currentBranch = editItem.Branches ?? "";
                    var currList = currentBranch.Split(",");
                    if (!string.IsNullOrEmpty(currentBranch))
                    {
                        foreach (var d in currList)
                        {
                            foreach (var day in BranchList)
                            {
                                if (day.BranchId == int.Parse(d))
                                {
                                    day.Selected = true;
                                    break;
                                }
                            }
                        }
                    }
                    
                      editItem .BranchList = BranchList;
                    var ddl = await GetDDlWithDefault(getItem.Data, localization.GetResource1("Choose"));
                    return View(editItem);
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
        public async Task<IActionResult> Edit(SubitemsEditDto obj)
        {

            if (!ModelState.IsValid)
            {
                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return View(obj);
            }
            try
            {

                 await GetDDlWithDefault(obj, localization.GetResource1("Choose"));

                var AccountLevel = await gbServiceManager.SubitemsService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId );

                if (AccountLevel.Data != null)
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        TempData.AddWarningMessage("levelItemsConfiguration");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {
                        TempData.AddWarningMessage("Itemslargerlevel");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return View(obj);
                    }
                   

                    if (obj.IsSub == false)
                    {
                        if (int.Parse(subAccountLevel) != AccountLevel.Data + 1)
                        {
                            TempData.AddWarningMessage("subItemsLevel");
                            var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                            return View(obj);
                        }
                    }


                }
                var Branch = "";
                if (obj.BranchList != null)
                {
                    foreach (var Br in obj.BranchList)
                    {
                        if (Br != null && Br.Selected)
                        {
                            if (!string.IsNullOrEmpty(Branch))
                            {
                                Branch += $",{Br.BranchId}";
                            }
                            else
                            {
                                Branch += $"{Br.BranchId}";
                            }
                        }
                    }
                }
                obj.Branches = Branch;
                obj.AccountLevel = AccountLevel.Data;
                var addRes = await gbServiceManager.SubitemsService.Update(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return View(obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                    return View(obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return View(obj);
            }
        }

      
        public async Task<IActionResult> EditPartial(string encId)
        {

            var chk = await permission.HasPermission(1928, PermissionType.Edit);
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
                var getItem = await gbServiceManager.SubitemsService.GetForUpdate<SubitemsEditDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                   
                    var ddl = await GetDDlWithDefault(getItem.Data, localization.GetResource1("Choose"));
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
       

        #endregion "transactions_Update"
        //=================transactions_Delete================================
        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1928, PermissionType.Delete);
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
                var del = await gbServiceManager.SubitemsService.Remove(Id);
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
     

        //=================AccountsTree================================
        #region "AccountsTree"
        public async Task<IActionResult> AccountsTree()
        {
            var chk = await permission.HasPermission(1929, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");   

            }
            int lang = _session.Language;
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
            List<AccountVM> accountVMs = new List<AccountVM>();

            var accounts = await gbServiceManager.SubitemsService.GetAll(X=> AccGroupId != null && AccGroupId.Contains(X.AccGroupId.ToString()) && X.FacilityId == _session.FacilityId && X.IsDeleted==false); 



            accountVMs = accounts.Data.Select( a =>   new AccountVM { AccAccountId = a.AccAccountId, AccAccountName = lang == 1 ? a.AccAccountName : a.AccAccountName2 ?? a.AccAccountName, AccAccountParentId = a.AccAccountParentId }).ToList();

            List<AccountVM> mainAccounts = accountVMs
                .Where(a => AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString())   || a.AccAccountParentId == a.AccAccountId || a.AccAccountParentId == null)
                .ToList();

            List<AccountNode> accountsWithChildren = new List<AccountNode>();
            foreach (var mainAccount in mainAccounts)
            {
                var accountData = new AccountNode
                {
                    Id = mainAccount.AccAccountId,
                    Text = mainAccount.AccAccountName,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                accountData.Children = await GetAccountsWithChildren(mainAccount.AccAccountId);

                accountsWithChildren.Add(accountData);
            }


            return View(accountsWithChildren);


        }

        private async Task<List<AccountNode>> GetAccountsWithChildren(long accountId)
        {
            int lang = _session.Language;
            List<AccountVM> accountVMs = new List<AccountVM>();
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

            var accounts = await gbServiceManager.SubitemsService.GetAll(X => AccGroupId != null && AccGroupId.Contains(X.AccGroupId.ToString()) && X.FacilityId == _session.FacilityId && X.IsDeleted == false); 
            accountVMs = accounts.Data.Select(a => new AccountVM { AccAccountId = a.AccAccountId, AccAccountName = lang == 1 ? a.AccAccountName : a.AccAccountName2 ?? a.AccAccountName, AccAccountParentId = a.AccAccountParentId }).ToList();
            List<AccountVM> childAccounts = accountVMs
                .Where(a => a.AccAccountParentId == accountId && a.AccAccountParentId != a.AccAccountId)
                .ToList();

            List<AccountNode> accountNodes = new List<AccountNode>();
            foreach (var childAccount in childAccounts)
            {
                var accountNode = new AccountNode
                {
                    Id = childAccount.AccAccountId,
                    Text = childAccount.AccAccountName,
                    Icon = "jstree-folder" // Replace with the CSS class for the desired icon
                };

                accountNode.Children = await GetAccountsWithChildren(childAccount.AccAccountId);

                accountNodes.Add(accountNode);
            }

            return accountNodes;
        }
        [HttpGet]

        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                if (id == 0)
                {
                   
                    return View("_Error", model: "Error, No id found");
                }
                int lang = _session.Language;
                var editItem = new SubitemsEditDto();
                var account = await gbServiceManager.SubitemsService.GetForUpdate<SubitemsEditDto>(id);
                if (account.Succeeded)
                {
                    editItem = account.Data;

                  
                    var BranchList = new List<BranchListVM>();
                    var getBranch = await mainServiceManager.InvestBranchService.GetAll(x => x.Isdel == false && x.FacilityId == _session.FacilityId);
                    if (getBranch.Succeeded && getBranch.Data != null)
                    {
                        foreach (var item in getBranch.Data)
                        {
                            BranchList.Add(new BranchListVM { BranchId = item.BranchId, BraName = lang == 1 ? item.BraName : item.BraName2 ?? item.BraName, Selected = false });
                        }
                    }

                    var currentBranch = editItem.Branches ?? "";
                    var currList = currentBranch.Split(",");
                    if (!string.IsNullOrEmpty(currentBranch))
                    {
                        foreach (var d in currList)
                        {
                            foreach (var day in BranchList)
                            {
                                if (day.BranchId == int.Parse(d))
                                {
                                    day.Selected = true;
                                    break;
                                }
                            }
                        }
                    }

                    editItem.BranchList = BranchList;

                    var ddl = await GetDDlWithDefault(account.Data, localization.GetResource1("Choose"));
                    return PartialView("_AccountView", editItem);
                }
               
                return View("_Error", model: $"Error, {account.Status.message}");
            }
            catch (Exception ex)
            {
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                return PartialView("_Error", model: $"EXP, {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetByload()
        {
            try
            {
                int lang = _session.Language;
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == _session.FacilityId);
                var editItem = new SubitemsEditDto();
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
                var SubitemsDto = await gbServiceManager.SubitemsService.GetAll(x => AccGroupId != null && AccGroupId.Contains(x.AccGroupId.ToString()) && x.IsDeleted==false);
                if (SubitemsDto.Succeeded)
                {

                    var account = mapper.Map<SubitemsEditDto>(SubitemsDto.Data.FirstOrDefault());
                    if (account!=null)
                    {
                        editItem = account;

                        var BranchList = new List<BranchListVM>();
                        var getBranch = await mainServiceManager.InvestBranchService.GetAll(x => x.Isdel == false && x.FacilityId == _session.FacilityId);
                        if (getBranch.Succeeded && getBranch.Data != null)
                        {
                            foreach (var item in getBranch.Data)
                            {
                                BranchList.Add(new BranchListVM { BranchId = item.BranchId, BraName = lang == 1 ? item.BraName : item.BraName2 ?? item.BraName, Selected = false });
                            }
                        }

                        var currentBranch = editItem.Branches ?? "";
                        var currList = currentBranch.Split(",");
                        if (!string.IsNullOrEmpty(currentBranch))
                        {
                            foreach (var d in currList)
                            {
                                foreach (var day in BranchList)
                                {
                                    if (day.BranchId == int.Parse(d))
                                    {
                                        day.Selected = true;
                                        break;
                                    }
                                }
                            }
                        }

                        editItem.BranchList = BranchList;

                        var ddl = await GetDDlWithDefault(account, localization.GetResource1("Choose"));
                        return PartialView("_AccountView", editItem);
                    }
                    else
                    {
                        return PartialView("_AccountView", editItem);
                    }


                }
                else
                {
                    return View("_Error", model: $"Error, {SubitemsDto.Status.message}");
                }

                return View("_Error", model: $"Error, {SubitemsDto.Status.message}");


            }
            catch (Exception ex)
            {
                var ddl = await GetDDl(localization.GetResource1("Choose"));
                return PartialView("_Error", model: $"EXP, {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditPartial(SubitemsEditDto obj)
        {
            var chk = await permission.HasPermission(1929, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");

            }
            if (!ModelState.IsValid)
            {
                TempData.AddErrorMessage("Test error message in _accountsview");
                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return PartialView("_AccountView", obj);
            }
            try
            {

                var AccGroupId = await gbServiceManager.SubitemsService.GetOne(s => s.AccGroupId, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                var AccountLevel = await gbServiceManager.SubitemsService.GetOne(s => s.AccountLevel, x => x.AccAccountId == obj.AccAccountParentId && x.FacilityId == _session.FacilityId && x.IsDeleted == false);
                string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId );

                if (AccountLevel.Data != null)
                {
                    if (string.IsNullOrEmpty(subAccountLevel))
                    {
                        TempData.AddWarningMessage("levelItemsConfiguration");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return PartialView("_AccountView", obj);
                    }
                    if (AccountLevel.Data >= int.Parse(subAccountLevel))
                    {
                        TempData.AddWarningMessage("Itemslargerlevel");
                        var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                        return PartialView("_AccountView", obj);
                    }


                    if (obj.IsSub == false)
                    {
                        if (int.Parse(subAccountLevel) != AccountLevel.Data + 1)
                        {
                            TempData.AddWarningMessage("subItemsLevel");
                            var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                            return PartialView("_AccountView", obj);
                        }
                    }


                }
                var Branch = "";
                if (obj.BranchList != null)
                {
                    foreach (var Br in obj.BranchList)
                    {
                        if (Br != null && Br.Selected)
                        {
                            if (!string.IsNullOrEmpty(Branch))
                            {
                                Branch += $",{Br.BranchId}";
                            }
                            else
                            {
                                Branch += $"{Br.BranchId}";
                            }
                        }
                    }
                }
                obj.Branches = Branch;
                //obj.AccGroupId = AccGroupId.Data;
                obj.AccountLevel = AccountLevel.Data;
                var addRes = await gbServiceManager.SubitemsService.Update(obj);
                if (addRes.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));

                    return PartialView("_AccountView", obj);
                }

                else
                {
                    TempData.AddErrorMessage($"{addRes.Status.message}");
                    var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                    return PartialView("_AccountView", obj);
                }
            }

            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                var ddl = await GetDDlWithDefault(obj, localization.GetResource1("Choose"));
                return PartialView("_AccountView", obj);
            }
        }



        #endregion "AccountsTree"




        //=================transactions_Excel================================
        #region "transactions_Excel"

        public async Task<IActionResult> ExportExcel(SubitemsDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<SubitemsDto, AccAccountsVw>(filter, new List<AccAccountsVw>());
            try
            {
                var res = await Filter(filter);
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
                                string title = localization.GetAccResource("Subitems");
                                worksheet.Cells[row, 1].Value = title;
                                worksheet.Cells[row, 1, row, 6].Merge = true; // Assuming there are 6 columns in total
                                worksheet.Cells[row, 1].Style.Font.Bold = true;
                                worksheet.Cells[row, 1].Style.Font.Size = 14;
                                worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                row++;

                                // Insert table headers
                                var headers = new List<string>
                    {
                        localization.GetAccResource("items_No"),
                        localization.GetAccResource("itemsNameAr"),
                        localization.GetAccResource("itemsNameEn"),
                            localization.GetCoreResource("ParentItemsNo"),
                        localization.GetCoreResource("ParentItemsName"),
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
                                    worksheet.Cells[row, 1].Value = item.AccAccountCode;
                                    worksheet.Cells[row, 2].Value = item.AccAccountName;
                                    worksheet.Cells[row, 3].Value = item.AccAccountName2;
                                    worksheet.Cells[row, 4].Value = item.AccAccountCodeParent;

                                    if (_session.Language == 1)
                                    {
                                        worksheet.Cells[row, 5].Value = item.AccAccountNameParent;
                                    }
                                    else
                                    {
                                        worksheet.Cells[row, 5].Value = item.AccAccountNameParent2;
                                    }

                                    row++;

                                }




                                row++;

                                // Auto-fit column widths
                                worksheet.Cells.AutoFitColumns();

                                // Save the file
                                var stream = new MemoryStream(package.GetAsByteArray());
                                stream.Position = 0;

                                var fileName = $"items-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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
            var chk = await permission.HasPermission(1928, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }


            return View();
        }

     
        [HttpPost]
        public async Task<IActionResult> ShowData(IFormFile ccFile)
        {
            string MsgErrorCount = null;
            string MsgErrorAccountLevel = null;
            string MsgErrorsubAccountLevel = null;
            string MsgErrors = null;
            string MsgErrorCustomerType = null;
            string MsgErrorsCurrency = null;
            string MsgErrorsDept = null;
            string MsgErrorsCustomer = null;
            string MsgErrorsProjects = null;
            string MsgErrorsubAccountLevellarger = null;
            int lang = _session.Language;
            try
            {
                List<SubitemsDto> items = new List<SubitemsDto>();

                using (var stream = new MemoryStream())
                {
                    ccFile.CopyTo(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        Dictionary<string, SubitemsDto> Subitems = new Dictionary<string, SubitemsDto>();

                        for (int row = 2; row <= rowCount; row++) // Assuming the first row contains headers
                        {
                            bool AddCount = true;
                            bool IsSub = false;
                            var accAccountCode = worksheet.Cells[row, 1].Value?.ToString();
                            var Currencytemp = int.Parse(worksheet.Cells[row, 7].Value?.ToString());
                            var DeptIDtemp = int.Parse(worksheet.Cells[row, 8].Value?.ToString());
                            var AccountLevel = int.Parse(worksheet.Cells[row, 6].Value?.ToString());
                            var IsSub2 = int.Parse(worksheet.Cells[row, 10].Value?.ToString());
                            var AccGroupCode= worksheet.Cells[row, 11].Value?.ToString();
                            if (IsSub2==1)
                            {
                                IsSub=true;
                            }
                            else 
                            {
                                IsSub = false;
                            }
                            var CurrencyNameTemp = await mainServiceManager.SysCurrencyService.GetOne(s => lang == 1 ? s.Name : s.Name2 ?? s.Name, x => x.Id == Currencytemp && x.IsDeleted == false);
                            var DeptNameTemp = await mainServiceManager.SysDepartmentService.GetOne(s => lang == 1 ? s.Name : s.Name2 ?? s.Name, x => x.Id == DeptIDtemp && x.IsDeleted == false);
                            var AccGroupName = await accServiceManager.AccGroupService.GetOne(x => lang == 1 ? x.AccGroupName : x.AccGroupName2 ?? x.AccGroupName,s => s.AccGroupCode == AccGroupCode);

                            if (Currencytemp != 0)
                            {
                                var CurrencyID = await mainServiceManager.SysCurrencyService.GetAll(s => s.Id == Currencytemp && s.IsDeleted == false);
                                if (CurrencyID == null)
                                {
                                    if (CurrencyID.Data.Count() == 0)
                                    {
                                        MsgErrorsCurrency += accAccountCode + ",";
                                        AddCount = false;

                                    }
                                }



                            }
                          






                            if (DeptIDtemp != 0)
                            {
                                var DeptID = await mainServiceManager.SysDepartmentService.GetAll(s => s.Id == DeptIDtemp && s.IsDeleted == false && s.FacilityId == _session.FacilityId);
                               
                                    if (DeptID.Data.Count() == 0|| DeptID == null)
                                    {
                                        MsgErrorsDept += accAccountCode + ",";
                                        AddCount = false;

                                    }
                                



                            }

                            if (!string.IsNullOrEmpty(accAccountCode))
                            {
                                var AccCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode == accAccountCode && s.IsDeleted == false && s.FacilityId == _session.FacilityId);
                               
                                    if (AccCode.Data.Count() > 0|| AccCode == null)
                                    {
                                        MsgErrorCount += accAccountCode + ",";
                                        AddCount = false;

                                    }
                                



                            }
                            
                           
                            string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId);
                            if (AccountLevel != null)
                            {
                                if (string.IsNullOrEmpty(subAccountLevel))
                                {
                                    MsgErrorsubAccountLevel += accAccountCode + ",";
                                    AddCount = false;
                                }

                                if (AccountLevel >= int.Parse(subAccountLevel))
                                {
                                    MsgErrors += accAccountCode + ",";
                                    AddCount = false;


                                }
                                if (IsSub == false)
                                {
                                    if (int.Parse(subAccountLevel) != AccountLevel + 1)
                                    {
                                        MsgErrorsubAccountLevellarger += accAccountCode + ",";
                                        AddCount = false;
                                    }
                                }


                            }
                            SubitemsDto item = new SubitemsDto
                            {
                                AccAccountCode = worksheet.Cells[row, 1].Value?.ToString(),

                                CurrencyName = CurrencyNameTemp.Data,
                                DeptName = DeptNameTemp.Data,
                                AccAccountName = worksheet.Cells[row, 2].Value?.ToString(),
                                AccAccountName2 = worksheet.Cells[row, 3].Value?.ToString(),
                                AccAccountParentCode = worksheet.Cells[row, 4].Value?.ToString(),
                                AccAccountnameParent = worksheet.Cells[row, 5].Value?.ToString(),
                                AccountLevel = int.Parse(worksheet.Cells[row, 6].Value?.ToString()),
                                CurrencyId = int.Parse(worksheet.Cells[row, 7].Value?.ToString()),
                                DeptID = int.Parse(worksheet.Cells[row, 8].Value?.ToString()),
                                RefranceNo = worksheet.Cells[row, 9].Value?.ToString(),
                                IsSub = IsSub,
                                AccGroupName = AccGroupName.Data

                            };

                            if (AddCount == true)
                            {
                                Subitems[accAccountCode] = item;
                            }
                        }

                        foreach (var subitem in Subitems.Values)
                        {
                            var accAccountParentCode = subitem.AccAccountParentCode;
                            if (accAccountParentCode != null && Subitems.ContainsKey(accAccountParentCode))
                            {
                                var parent = Subitems[accAccountParentCode];
                                if (subitem.AccountLevel < parent.AccountLevel)
                                {
                                    // التحقق من مستوى البند الابن والأب
                                    MsgErrorAccountLevel += subitem.AccAccountCode + ",";
                                    continue; // تخطي البند إذا كان مستوى الابن أصغر من مستوى الأب
                                }
                            }
                            items.Add(subitem);
                        }

                     
                        if (!string.IsNullOrEmpty(MsgErrorsCurrency))
                        {
                            MsgErrorsCurrency = MsgErrorsCurrency.Substring(0, MsgErrorsCurrency.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("DepartmentNumberIsNot") + "(" + MsgErrorsCurrency + ")";
                            return View("_ShowData", items);
                        }

                        if (!string.IsNullOrEmpty(MsgErrorsDept))
                        {
                            MsgErrorsDept = MsgErrorsDept.Substring(0, MsgErrorsDept.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("DepartmentNumberIsNot") + "(" + MsgErrorsDept + ")";
                            return View("_ShowData", items);
                        }
                     
                        if (!string.IsNullOrEmpty(MsgErrorCount))
                        {
                            MsgErrorCount = MsgErrorCount.Substring(0, MsgErrorCount.Length - 1);
                            
                            TempData["attention"] = localization.GetMessagesResource("ItemsNumberhasalready") + "(" + MsgErrorCount + ")";
                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevel))
                        {
                            MsgErrorsubAccountLevel = MsgErrorsubAccountLevel.Substring(0, MsgErrorsubAccountLevel.Length - 1);

                            TempData["attention"]= localization.GetMessagesResource("levelItemsConfiguration") + "(" + MsgErrorsubAccountLevel + ")";

                            return View("_ShowData", items);
                        }
                        if (!string.IsNullOrEmpty(MsgErrorAccountLevel))
                        {
                            MsgErrorAccountLevel = MsgErrorAccountLevel.Substring(0, MsgErrorAccountLevel.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Itemslargerlevel") + "(" + MsgErrorAccountLevel + ")";

                            return View("_ShowData", items);
                        }


                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevellarger))
                        {
                            MsgErrorsubAccountLevellarger = MsgErrorsubAccountLevellarger.Substring(0, MsgErrorsubAccountLevellarger.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("subItemsLevel") + "(" + MsgErrorsubAccountLevellarger + ")";

                            return View("_ShowData", items);
                        }

                        if (!string.IsNullOrEmpty(MsgErrors))
                        {
                            MsgErrors = MsgErrors.Substring(0, MsgErrors.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Itemslargerlevel") + "(" + MsgErrors + ")";

                            return View("_ShowData", items);
                        }


                    }
                }

                return View("_ShowData", items);
            }
            catch (Exception ex)
            {
                return View("_Error", model: $"EXP: {ex.Message}");
            }
        }
        [HttpPost]
        public async Task<IActionResult> ImportExcel(IFormFile ccFile)
        {
            bool Additems = true;
            bool AddCount = true;
            bool IsSub = false;
            string MsgErrorCount = null;
            string MsgErrorAccountLevel = null;
            string MsgErrorsubAccountLevel = null;
            string MsgErrors = null;
            string MsgErrorCustomerType = null;
            string MsgErrorsCurrency = null;
            string MsgErrorsDept = null;
            string MsgErrorsCustomer = null;
            string MsgErrorsProjects = null;
            string MsgErrorsubAccountLevellarger = null;

            try
            {
                List<SubitemsDto> items = new List<SubitemsDto>();

                using (var stream = new MemoryStream())
                {
                    ccFile.CopyTo(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                        int rowCount = worksheet.Dimension.Rows;

                        var HashItems = new HashSet<string>(); // مجموعة لتتبع العناصر التي تمت معالجتها
                       
                        for (int row = 2; row <= rowCount; row++) // يفترض أن الصف الأول يحتوي على العناوين
                        {
                            var items3 = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == _session.FacilityId);

                            var accAccountCode = worksheet.Cells[row, 1].Value?.ToString();
                            var Currencytemp = int.Parse(worksheet.Cells[row, 7].Value?.ToString());
                            var DeptIDtemp = int.Parse(worksheet.Cells[row, 8].Value?.ToString());
                            var AccountLevel = int.Parse(worksheet.Cells[row, 6].Value?.ToString());
                            var IsSub2 = int.Parse(worksheet.Cells[row, 10].Value?.ToString());
                            var AccGroupcode = worksheet.Cells[row, 11].Value?.ToString();
                            var AccGroupId = await accServiceManager.AccGroupService.GetOne(s => s.AccGroupId, x => x.AccGroupCode == AccGroupcode  && x.IsDeleted == false);

                            if (IsSub2 == 1)
                            {
                                IsSub = true;
                            }
                            else
                            {
                                IsSub = false;
                            }

                            var CurrencyNameTemp = await mainServiceManager.SysCurrencyService.GetOne(s => s.Name, x => x.Id == Currencytemp && x.IsDeleted == false);
                            var DeptNameTemp = await mainServiceManager.SysDepartmentService.GetOne(s => s.Name, x => x.Id == DeptIDtemp && x.IsDeleted == false);
                           
                            if (Currencytemp != 0)
                            {
                                var CurrencyID = await mainServiceManager.SysCurrencyService.GetAll(s => s.Id == Currencytemp && s.IsDeleted == false);
                               
                                    if (CurrencyID.Data.Count() == 0 || CurrencyID == null)
                                    {
                                        MsgErrorsCurrency += accAccountCode + ",";
                                        Additems = false;

                                    

                                }

                            }

                            if (DeptIDtemp != 0)
                            {
                                var DeptID = await mainServiceManager.SysDepartmentService.GetAll(s => s.Id == DeptIDtemp && s.IsDeleted == false && s.FacilityId == _session.FacilityId);
                               
                                    if (DeptID.Data.Count() == 0|| DeptID == null)
                                    {
                                        MsgErrorsDept += accAccountCode + ",";
                                        Additems = false;

                                    }
                                


                            }




                            if (!string.IsNullOrEmpty(accAccountCode))
                            {
                                var AccCode = await accServiceManager.AccAccountService.GetAll(s => s.AccAccountCode == accAccountCode && s.IsDeleted == false && s.FacilityId == _session.FacilityId);
                               
                                    if (AccCode.Data.Count() > 0|| AccCode == null)
                                    {
                                        MsgErrorCount += accAccountCode + ",";
                                        Additems = false;

                                    }

                                

                            }
                            string subAccountLevel = await configurationHelper.GetValue(99, _session.FacilityId );
                            if (AccountLevel != null)
                            {
                                if (string.IsNullOrEmpty(subAccountLevel))
                                {
                                    MsgErrorsubAccountLevel += accAccountCode + ",";
                                    Additems = false;
                                }

                                if (AccountLevel >= int.Parse(subAccountLevel))
                                {
                                    MsgErrors += accAccountCode + ",";
                                    Additems = false;


                                }

                                if (IsSub == false)
                                {
                                    if (int.Parse(subAccountLevel) != AccountLevel + 1)
                                    {
                                        MsgErrorsubAccountLevellarger += accAccountCode + ",";
                                        Additems = false;
                                    }
                                }


                            }
                       
                            SubitemsDto item = new SubitemsDto
                            {
                                AccAccountCode = worksheet.Cells[row, 1].Value?.ToString(),

                                AccAccountName = worksheet.Cells[row, 2].Value?.ToString(),
                                AccAccountName2 = worksheet.Cells[row, 3].Value?.ToString(),
                                AccAccountParentCode = worksheet.Cells[row, 4].Value?.ToString(),
                                AccAccountnameParent = worksheet.Cells[row, 5].Value?.ToString(),
                                AccountLevel = int.Parse(worksheet.Cells[row, 6].Value?.ToString()),
                                CurrencyId = int.Parse(worksheet.Cells[row, 7].Value?.ToString()),
                                DeptID = int.Parse(worksheet.Cells[row, 8].Value?.ToString()),
                                RefranceNo = worksheet.Cells[row, 9].Value?.ToString(),
                               
                                IsSub= IsSub,
                                AccGroupId= AccGroupId.Data,
                            };


                            if (Additems == true)
                            {
                                items.Add(item);
                            }
                        }

                        foreach (var item in items)
                        {
                            AddCount = true;

                            if (item.AccAccountCode == item.AccAccountParentCode)
                            {
                                continue; // تجاهل إضافة العنصر الأصلي
                            }

                            var parent = items.FirstOrDefault(x => x.AccAccountCode == item.AccAccountParentCode);

                            if (parent != null)
                            {
                                if (item.AccountLevel < parent.AccountLevel)
                                {
                                    // التحقق من مستوى المركز التكلفة الابن والأب
                                    MsgErrorAccountLevel += item.AccAccountCode + ",";
                                    AddCount = false;
                                }

                                parent.Children ??= new List<SubitemsDto>();
                                parent.Children.Add(item);
                            }
                        }

                        if (AddCount == true && Additems == true)
                        {


                            foreach (var item in items)
                            {
                                if (!string.IsNullOrEmpty(item.AccAccountParentCode) && !HashItems.Contains(item.AccAccountCode))
                                {
                                    await SaveItem(item, items, HashItems);
                                }
                            }


                            TempData.AddSuccessMessage("success");
                            return RedirectToAction(nameof(Index));

                        }
                        
                        //if (!string.IsNullOrEmpty(MsgErrorCustomerType))
                        //{
                           
                        //    MsgErrorCustomerType = MsgErrorCustomerType.Substring(0, MsgErrorCustomerType.Length - 1);
                        //    TempData["attention"] = localization.GetMessagesResource("EntityIsNot") + "(" + MsgErrorsCurrency + ")";

                        //    return RedirectToAction(nameof(Index));
                        //}
                        if (!string.IsNullOrEmpty(MsgErrorsCurrency))
                        {
                            MsgErrorsCurrency = MsgErrorsCurrency.Substring(0, MsgErrorsCurrency.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("CurrencyNumberIsNot") + "(" + MsgErrorsCurrency + ")";
                            return RedirectToAction(nameof(Index));
                        }

                        if (!string.IsNullOrEmpty(MsgErrorsDept))
                        {
                            MsgErrorsDept = MsgErrorsDept.Substring(0, MsgErrorsDept.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("DepartmentNumberIsNot") + "(" + MsgErrorsDept + ")";
                            return RedirectToAction(nameof(Index));
                        }
                        //if (!string.IsNullOrEmpty(MsgErrorsCustomer))
                        //{
                        //    MsgErrorsCustomer = MsgErrorsCustomer.Substring(0, MsgErrorsCustomer.Length - 1);

                        //    TempData["attention"] = localization.GetMessagesResource("EntityNumberIsNot") + "(" + MsgErrorsCustomer + ")";
                        //    return RedirectToAction(nameof(Index));
                        //}

                        if (!string.IsNullOrEmpty(MsgErrorsProjects))
                        {
                            MsgErrorsProjects = MsgErrorsProjects.Substring(0, MsgErrorsProjects.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("ProjectNumberIsNot") + "(" + MsgErrorsProjects + ")";
                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrorCount))
                        {
                            MsgErrorCount = MsgErrorCount.Substring(0, MsgErrorCount.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("ItemsNumberhasalready") + "(" + MsgErrorCount + ")";
                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevel))
                        {
                            MsgErrorsubAccountLevel = MsgErrorsubAccountLevel.Substring(0, MsgErrorsubAccountLevel.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("levelItemsConfiguration") + "(" + MsgErrorsubAccountLevel + ")";

                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrorAccountLevel))
                        {
                            MsgErrorAccountLevel = MsgErrorAccountLevel.Substring(0, MsgErrorAccountLevel.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Itemslargerlevel") + "(" + MsgErrorAccountLevel + ")";

                            return RedirectToAction(nameof(Index));
                        }

                        if (!string.IsNullOrEmpty(MsgErrorsubAccountLevellarger))
                        {
                            MsgErrorsubAccountLevellarger = MsgErrorsubAccountLevellarger.Substring(0, MsgErrorsubAccountLevellarger.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("subItemsLevel") + "(" + MsgErrorsubAccountLevellarger + ")";

                            return RedirectToAction(nameof(Index));
                        }
                        if (!string.IsNullOrEmpty(MsgErrors))
                        {
                            MsgErrors = MsgErrors.Substring(0, MsgErrors.Length - 1);

                            TempData["attention"] = localization.GetMessagesResource("Itemslargerlevel") + "(" + MsgErrors + ")";

                            return RedirectToAction(nameof(Index));
                        }
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }
        private async Task SaveItem(SubitemsDto item, List<SubitemsDto> items, HashSet<string> HashItems)
        {

            item.CreatedBy = (int)_session.UserId;
            item.FacilityId = _session.FacilityId;
            item.CreatedOn = DateTime.UtcNow;

            var addRes = await gbServiceManager.SubitemsService.Add(item);
            if (addRes.Succeeded)
            {
                if (item.AccAccountCode == item.AccAccountParentCode)
                {

                    var del = await gbServiceManager.SubitemsService.UpdateParentId(addRes.Data.AccAccountId, addRes.Data.AccGroupId??0);
                }


                var addedItem = addRes.Data;
                item.Children ??= new List<SubitemsDto>();
                item.Children.ForEach(childItem => childItem.AccAccountParentId = addedItem.AccAccountId ); // تعيين رقم الأب لكل ابن

                HashItems.Add(item.AccAccountCode);

                if (item.Children != null)
                {
                    foreach (var childItem in item.Children)
                    {
                        if (!HashItems.Contains(childItem.AccAccountCode))
                        {
                            var child = items.FirstOrDefault(x => x.AccAccountCode == childItem.AccAccountCode);
                            if (child != null)
                            {
                                await SaveItem(child, items, HashItems);
                            }
                        }
                    }
                }
            }
            else
            {
                TempData["ErrorMessage"] = addRes.Status.message;
            }
        }




        #endregion "transactions_Excel"


        //=================transactions_ Screen_Subitems_Report================================
        #region "transactions_ Screen_Report"
        //[HttpGet]
        public async Task<IActionResult> Reportitems(SubitemsReportVM filter)
        {
            var chk = await permission.HasPermission(1948, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            try
            {
                await GetDDlWithDefaultAddR(filter, localization.GetResource1("All"));

                var model = new SearchVM<SubitemsReportVM, SubitemsVM>(filter, new List<SubitemsVM>());
                var res = await ReportFilter(filter);

                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.Select(item => new SubitemsVM
                    {
                        AccAccountCode = item.AccAccountCode,
                        AccAccountName = item.AccAccountName,
                        AccAccountId = item.AccAccountId,
                        AmountInitial = item.AmountInitial,
                        AmountReinforcements = item.AmountReinforcements,
                        AmountTransfersFrom = item.AmountTransfersFrom,
                        AmountTransfersTo = item.AmountTransfersTo,
                        AmountLinks = item.AmountLinks,
                        AmountDiscounts = item.AmountDiscounts,
                        AmountTotal = (item.AmountInitial + item.AmountTransfersTo + item.AmountReinforcements) - (item.AmountDiscounts + item.AmountTransfersFrom + item.AmountLinks),
                    // تعبئة المزيد من الخصائص هنا حسب الحاجة
                }).ToList();
                }
                else
                {
                    model.ListModel = new List<SubitemsVM>(); // قائمة فارغة في حالة عدم وجود نتائج

                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Reportitems", model);

                }

                return View("Reportitems", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                await GetDDlWithDefaultAddR(filter, localization.GetResource1("All"));
                var model = new SearchVM<SubitemsReportVM, SubitemsVM>(filter, new List<SubitemsVM>());
                return View("Reportitems", model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ReportitemsFilter(SubitemsReportVM filter)
        {
            var chk = await permission.HasPermission(1948, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SubitemsReportVM, SubitemsVM>(filter, new List<SubitemsVM>());
            await GetDDlWithDefaultAddR(filter, localization.GetResource1("All"));
            try
            {
                var res = await ReportFilter(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.Select(item => new SubitemsVM
                    {
                        AccAccountCode = item.AccAccountCode,
                        AccAccountName = item.AccAccountName,
                        AccAccountId = item.AccAccountId,
                        AmountInitial = item.AmountInitial,
                        AmountReinforcements = item.AmountReinforcements,
                        AmountTransfersFrom = item.AmountTransfersFrom,
                        AmountTransfersTo = item.AmountTransfersTo,
                        AmountLinks = item.AmountLinks,
                        AmountDiscounts = item.AmountDiscounts,
                        AmountTotal = (item.AmountInitial + item.AmountTransfersTo + item.AmountReinforcements) - (item.AmountDiscounts + item.AmountTransfersFrom + item.AmountLinks),
                        // تعبئة المزيد من الخصائص هنا حسب الحاجة
                    }).ToList();
                }
                else
                {
                    model.ListModel = new List<SubitemsVM>(); // قائمة فارغة في حالة عدم وجود نتائج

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
        public async Task<List<SubitemsReportVM>> ReportFilter(SubitemsReportVM filter)
        {
            try
            {
                List<SubitemsReportVM> subitemsVMs = new List<SubitemsReportVM>();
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
                
                var items = await gbServiceManager.SubitemsService.GetAllVW(a =>
                                  a.FlagDelete == false &&
                                   AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString())
                                  && a.FacilityId == _session.FacilityId &&
                                  (filter.Code == null || (a.AccAccountCode != null && a.AccAccountCode.CompareTo(filter.Code) >= 0 && a.AccAccountCode != null && a.AccAccountCode.CompareTo(filter.Code2) <= 0)) &&
                                  (filter.AccAccountCodeS == null || (a.AccAccountCode != null && a.AccAccountCode.Contains(filter.AccAccountCodeS)))
                                && (filter.AccAccountNameS == null || (a.AccAccountName != null && a.AccAccountName.Contains(filter.AccAccountNameS)))
                                  && (filter.AccAccountParentId > 0 ? a.AccAccountParentId == filter.AccAccountParentId : true)
                                  && (filter.DeptID > 0 ? a.DeptID == filter.DeptID : true)
                                   && (filter.IsActive != null ? a.IsActive == filter.IsActive : true)

                                  );
                if (items.Succeeded)
                {
                    foreach (var item in items.Data)
                    {
                        decimal AmountInitial = 0;
                        decimal AmountTransfersFrom = 0;
                        decimal AmountTransfersTo = 0;
                        decimal AmountReinforcements = 0;
                        decimal LinksFinal = 0;

                        decimal InitialLinks = 0;
                        decimal AmountLinks = 0;
                        decimal AmountTotal = 0;
                        decimal AmountDiscounts = 0;

                        var items22 = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a => a.IsDeleted == false  && a.Finyear == _session.FinYear && a.AccAccountId == item.AccAccountId && a.FacilityId == _session.FacilityId);

                        foreach (var item3 in items22.Data)
                        {
                            var NatureAccount = await accServiceManager.AccGroupService.GetOne(x => x.NatureAccount, s => s.AccGroupId == item3.AccGroupId && s.FacilityId == _session.FacilityId);
                            if (NatureAccount != null)
                            {
                                if (NatureAccount.Data == 1)
                                {
                                    if (item3.DocTypeId == 1)
                                    {
                                        AmountInitial += item3.Credit;
                                    }
                                    else if (item3.DocTypeId == 2)
                                    {
                                        AmountTransfersFrom += item3.Debit;
                                        AmountTransfersTo += item3.Credit;
                                    }
                                    else if (item3.DocTypeId == 3)
                                    {
                                        AmountReinforcements += item3.Credit;
                                    }
                                    else if (item3.DocTypeId == 4)
                                    {
                                        AmountDiscounts += item3.Debit;
                                    }
                                    else if (item3.DocTypeId == 5)
                                    {
                                        LinksFinal += item3.Debit;
                                    }
                                    else if (item3.DocTypeId == 8 && item3.StatusId == 2)
                                    {
                                        InitialLinks += item3.Debit;
                                    }

                                }
                                else if (NatureAccount.Data == -1)

                                {
                               
                                    if (item3.DocTypeId == 1)
                                    {
                                        AmountInitial += item3.Debit;
                                    }
                                    else if (item3.DocTypeId == 2)
                                    {
                                        AmountTransfersFrom += item3.Debit;
                                        AmountTransfersTo += item3.Credit;
                                    }
                                    else if (item3.DocTypeId == 3)
                                    {
                                        AmountReinforcements += item3.Debit;
                                    }
                                    else if (item3.DocTypeId == 4)
                                    {
                                        AmountDiscounts += item3.Debit;
                                    }
                                    else if (item3.DocTypeId == 5)
                                    {
                                        LinksFinal += item3.Debit;
                                    }
                                    else if (item3.DocTypeId == 8 && item3.StatusId == 2)
                                    {
                                        InitialLinks += item3.Debit;
                                    }
                                }


                            }

                            
                          
                        
                          
                           
                           

                        }
                        AmountLinks = (LinksFinal + InitialLinks);
                        var SubitemsVM = new SubitemsReportVM
                        {
                            AccAccountId = item.AccAccountId,
                            AccAccountCode = item.AccAccountCode,
                            AccAccountName = item.AccAccountName,
                            AmountInitial = AmountInitial,
                            AmountReinforcements = AmountReinforcements,
                            AmountTransfersFrom = AmountTransfersFrom,
                            AmountTransfersTo = AmountTransfersTo,
                            AmountLinks = AmountLinks,
                            AmountDiscounts = AmountDiscounts,
                            AccAccountParentId = item.AccAccountParentId,
                      
                        DeptID = item.DeptID,
                            IsActive = item.IsActive,
                        };

                        subitemsVMs.Add(SubitemsVM);
                    }

                    if (filter == null)
                    {
                        return subitemsVMs;
                    }

                    //    if (filter.Code != null && filter.Code2 != null)
                    //    {
                    //        subitemsVMs = subitemsVMs.Where(s => s.AccAccountCode != null &&
                    //            s.AccAccountCode.CompareTo(filter.Code) >= 0 &&
                    //            s.AccAccountCode.CompareTo(filter.Code2) <= 0).ToList();
                    //    }
                     
                    //if (!string.IsNullOrEmpty(filter.AccAccountCodeS))
                    //{
                    //    subitemsVMs = subitemsVMs.Where(s => s.AccAccountCode != null && s.AccAccountCode.Equals(filter.AccAccountCodeS)).ToList();
                    //}
                    //if (!string.IsNullOrEmpty(filter.AccAccountNameS))
                    //{
                    //    subitemsVMs = subitemsVMs.Where(s => s.AccAccountName != null && s.AccAccountName.Contains(filter.AccAccountNameS)).ToList();
                    //}
                    //if (filter.AccAccountParentId != null && filter.AccAccountParentId > 0)
                    //{
                    //    subitemsVMs = subitemsVMs.Where(s => s.AccAccountParentId==(filter.AccAccountParentId)).ToList();
                    //}

                  
                   
                    //if (filter.DeptID != null && filter.DeptID > 0)
                    //{
                    //    subitemsVMs = subitemsVMs.Where(s => s.DeptID.Equals(filter.DeptID)).ToList();
                    //}
                    //if (filter.IsActive != null)
                    //{
                    //    subitemsVMs = subitemsVMs.Where(s => s.IsActive==filter.IsActive).ToList();
                    //}
                    return subitemsVMs;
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
            
            public async Task<DDLViewModel> GetDDlWithDefaultAddR(SubitemsReportVM model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();


            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && d.FacilityId == _session.FacilityId);
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(model.DeptID ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);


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
                
            var allParent = await gbServiceManager.SubitemsService.GetAll(d => d.IsSub == true && d.IsDeleted==false && d.FacilityId == _session.FacilityId);
            var deParent = allParent.Data.Where(d => d.IsSub == true && d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddParentList = listHelper.GetFromList<long>(deParent.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccAccountName : s.AccAccountName2 ?? s.AccAccountName, Value = s.AccAccountId }), selectedValue: (long)(model.AccAccountParentId ?? 0), defaultText: defaultText);
            ddlvm.AddList(nameof(ddParentList), ddParentList);

            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == _session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);

            var DefaultCurrencyID = await mainServiceManager.SysExchangeRateService.GetOne(s => s.Id, x => x.Id == 1);
            var allCurrency = await mainServiceManager.SysExchangeRateService.GetAllVW();
            var deCurrency = allCurrency.Data.Where(d => d.IsDeleted == false);

            var ddCurrencysList = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(ddCurrencysList), ddCurrencysList);


          

            var allCustomerType = await mainServiceManager.SysCustomerTypeService.GetAll();
            var deCustomerType = allCustomerType.Data.ToList();
            var ddCustomerTypesList = listHelper.GetFromList<long>(deCustomerType.Select(s => new DDListItem<long> { Name = s.CusTypeName, Value = s.TypeId }), selectedValue: 0, defaultText: defaultText);
            ddlvm.AddList(nameof(ddCustomerTypesList), ddCustomerTypesList);


            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [HttpPost]
        public async Task<IActionResult> ReportExportExcel(SubitemsReportVM filter, string format = ExportFormat.Excel)
        {
            try
            {
                var model = new SearchVM<SubitemsReportVM, SubitemsVM>(filter, new List<SubitemsVM>());

                var res = await ReportFilter(filter);

                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            // Add title to the worksheet
                            worksheet.Cells["A1"].Value = localization.GetCoreResource("Reportitems");
                            worksheet.Cells["A1:I1"].Merge = true; // Merge cells for the title
                            worksheet.Cells["A1:I1"].Style.Font.Size = 16;
                            worksheet.Cells["A1:I1"].Style.Font.Bold = true;
                            worksheet.Cells["A1:I1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            int row = 2; // Starting row for data

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetAccResource("items_No"),
                        localization.GetAccResource("itemsNameAr"),
                        localization.GetCoreResource("Approveditem"),
                        localization.GetCoreResource("Transferredfromhim"),
                        localization.GetCoreResource("Transferredtohim"),
                        localization.GetCoreResource("Reinforcementitem"),
                        localization.GetCoreResource("Discountitem"),
                        localization.GetCoreResource("Linksitem"),
                        localization.GetCoreResource("Available")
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
                                worksheet.Cells[row, 1].Value = item.AccAccountCode;
                                worksheet.Cells[row, 2].Value = item.AccAccountName;
                                worksheet.Cells[row, 3].Value = string.Format("{0:N2}", item.AmountInitial);
                                worksheet.Cells[row, 4].Value = string.Format("{0:N2}", item.AmountReinforcements);
                                worksheet.Cells[row, 5].Value = string.Format("{0:N2}", item.AmountTransfersFrom);
                                worksheet.Cells[row, 6].Value = string.Format("{0:N2}", item.AmountTransfersTo);
                                worksheet.Cells[row, 7].Value = string.Format("{0:N2}", item.AmountDiscounts);
                                worksheet.Cells[row, 8].Value = string.Format("{0:N2}", item.AmountLinks);
                                worksheet.Cells[row, 9].Value = string.Format("{0:N2}", item.AmountTotal = (item.AmountInitial + item.AmountTransfersTo + item.AmountReinforcements) - (item.AmountDiscounts + item.AmountTransfersFrom + item.AmountLinks));

                                row++;
                            }

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;

                            var fileName = $"SubitemsReport-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);
                        }

                    case ExportFormat.Csv:
                        var csvData = await exportService.ExportToCsv<SubitemsReportVM>(res);
                        return File(csvData, "application/csv", "data.csv");

                    case ExportFormat.Html:
                        var htmlData = await exportService.ExportToHtml<SubitemsReportVM>(res);
                        return File(htmlData, "application/csv", "data.html");

                    case ExportFormat.Json:
                        var jsonData = await exportService.ExportToJson<SubitemsReportVM>(res);
                        return File(jsonData, "application/json", "data.json");

                    case ExportFormat.Xml:
                        var xmlData = await exportService.ExportToXml<SubitemsReportVM>(res);
                        return File(xmlData, "application/xml", "data.xml");

                    case ExportFormat.Yaml:
                        var yamlData = await exportService.ExportToYaml<SubitemsReportVM>(res);
                        return File(yamlData, "application/yaml", "data.yaml");
                }

                TempData.AddErrorMessage("Invalid export format.");
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                TempData["error"] = $"EXP: {exp.Message}";
                return View("Reportitems", filter);
            }

            return null;
        }
        public async Task<IActionResult> PrintReportIndex(SubitemsReportVM filter)
        {
            var chk = await permission.HasPermission(1948, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SubitemsReportVM, SubitemsVM>(filter, new List<SubitemsVM>());


            await GetDDlWithDefaultAddR(filter, localization.GetResource1("All"));
            try
            {
                //get facility data
              
                    var res = await ReportFilter(filter);

                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.Select(item => new SubitemsVM
                        {
                            AccAccountCode = item.AccAccountCode,
                            AccAccountName = item.AccAccountName,
                            AccAccountId = item.AccAccountId,
                            AmountInitial = item.AmountInitial,
                            AmountReinforcements = item.AmountReinforcements,
                            AmountTransfersFrom = item.AmountTransfersFrom,
                            AmountTransfersTo = item.AmountTransfersTo,
                            AmountLinks = item.AmountLinks,
                            AmountDiscounts = item.AmountDiscounts,
                            AmountTotal = (item.AmountInitial + item.AmountTransfersTo + item.AmountReinforcements) - (item.AmountDiscounts + item.AmountTransfersFrom + item.AmountLinks),
                            // تعبئة المزيد من الخصائص هنا حسب الحاجة
                        }).ToList();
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
                    else
                    {
                        model.ListModel = new List<SubitemsVM>(); // قائمة فارغة في حالة عدم وجود نتائج

                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                        return View("Reportitems", model);



                    }
                 
                }
                else
                {
                    model.ListModel = new List<SubitemsVM>(); // قائمة فارغة في حالة عدم وجود نتائج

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

        #endregion "transactions_ Screen_Report"
        //=================transactions_ Screen_Subitems_Item_Movement_Report================================
        #region "transactions_ Screen_Subitems_Item_Movement_Report"
        //[HttpGet]
        public async Task<IActionResult> ItemsMovement(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1952, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());

            try
            {
                await GetDDlWithDefaultAddItemsMovement(filter, localization.GetResource1("All"));

                var res = await MovementFilter(filter);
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
                    return View("ItemsMovement", model);
                }
                return View("ItemsMovement", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("ItemsMovement", model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ItemsMovementFilter(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1942, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());
            await GetDDlWithDefaultAddItemsMovement(filter, localization.GetResource1("All"));

            try
            {
                var res = await MovementFilter(filter);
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
                    return View("ItemsMovement", model);
                }

                return View("ItemsMovement", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"EXP: {exp.Message}");
                return View("ItemsMovement", model);
            }
        }
        [NonAction]
        public async Task<List<BudgTransactionVM2>> MovementFilter(BudgTransactionDto filter)
        {
            try
            {
                List<BudgTransactionVM2> BudgVMs = new List<BudgTransactionVM2>();

                var items = await gbServiceManager.BudgTransactionsService.GetAll(a =>
                                 a.IsDeleted == false &&
                                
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
                        var children = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a => a.IsDeleted == false && a.Finyear == _session.FinYear && a.TId == item.Id && a.FacilityId == _session.FacilityId);
                        if(children.Succeeded && children.Data != null && children.Data.Count() > 0)
                        {
                            var DocTypeName = await gbServiceManager.BudgTransactionsService.GetOneVW(r => r.Id == item.Id && r.FacilityId == _session.FacilityId);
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
                    if(filter != null)
                    {
                        if (!string.IsNullOrEmpty(filter.AccAccountCode))
                        {
                            BudgVMs = BudgVMs.Where(s =>s.Children2.Any(d => d.AccAccountCode == filter.AccAccountCode)).ToList(); 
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
        
        public async Task<DDLViewModel> GetDDlWithDefaultAddItemsMovement(BudgTransactionDto model, string defaultText)
        {
            int lang = _session.Language;
            if (model == null)
            {
                return await GetDDl(localization.GetResource1("Choose"));
            }

            var ddlvm = new DDLViewModel();


            var ddTypeList = await listHelper.GetList(571, selectedValue: model.TransfersTypeId, hasDefault: false, defaultText: defaultText); // types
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
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<IActionResult> PrintItemsMoIndex(BudgTransactionDto filter)
        {
            var chk = await permission.HasPermission(1952, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());
            await GetDDlWithDefaultAddItemsMovement(filter, localization.GetResource1("All"));

            var res = await MovementFilter(filter);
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
                return View("ItemsMovement", model);
            }
            return View("PrintItemsMoIndex", model);

         
        }
        [HttpPost]
        public async Task<ActionResult> ReportMovementExportExcel(BudgTransactionDto filter)
        {
            var model = new SearchVM<BudgTransactionDto, BudgTransactionVM2>(filter, new List<BudgTransactionVM2>());

            try
            {
                var BudgVMs = await MovementFilter(filter);

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                    int row = 1; // Starting row for data

                    // Insert parent header
                    worksheet.Cells[row, 1].Value = localization.GetSALResource("MovementNo");
                    worksheet.Cells[row, 2].Value = ""; // Leave the second cell empty

                    // Format parent header row
                    var parentHeaderRange = worksheet.Cells[row, 1, row, 2];
                    parentHeaderRange.Style.Font.Bold = true;
                    parentHeaderRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    parentHeaderRange.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);

                    row++;

                    foreach (var item in BudgVMs)
                    {

                        // Insert row for parent data
                        worksheet.Cells[row, 1].Value = item.BudgTransactionDto.Code;
                        worksheet.Cells[row, 2].Value = item.BudgTransactionDto.DocTypeName;

                        // Format parent row
                        var parentRowRange = worksheet.Cells[row, 1, row, 2];
                        parentRowRange.Style.Font.Bold = true;
                        parentRowRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        parentRowRange.Style.Fill.BackgroundColor.SetColor(Color.GreenYellow);

                        row++;

                        // Insert empty row for mobile header
                        row++;

                        // Insert child table headers
                        var childHeaders = new List<string>
                {
                   localization.GetAccResource("items_No"),
                localization.GetAccResource("itemsNameAr"),
                localization.GetAccResource("Cc_No"),
                localization.GetAccResource("Cc_Name"),
                localization.GetAccResource("Description"),
                localization.GetAccResource("AccDebit"),
                localization.GetAccResource("AccCredit")
                };

                        for (int i = 0; i < childHeaders.Count; i++)
                        {
                            worksheet.Cells[row, i + 1].Value = childHeaders[i];
                        }

                        // Format child table headers
                        var childHeaderRange = worksheet.Cells[row, 1, row, childHeaders.Count];
                        childHeaderRange.Style.Font.Bold = true;
                        childHeaderRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        childHeaderRange.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);

                        row++;

                        foreach (var childItem in item.Children2)
                        {
                            worksheet.Cells[row, 1].Value = childItem.AccAccountCode;
                            worksheet.Cells[row, 2].Value = childItem.AccAccountName;
                            worksheet.Cells[row, 3].Value = childItem.CostCenterCode;
                            worksheet.Cells[row, 4].Value = childItem.CostCenterName;
                            worksheet.Cells[row, 5].Value = childItem.Description;
                            worksheet.Cells[row, 6].Value = string.Format("{0:N2}", childItem.Debit);
                            worksheet.Cells[row, 7].Value = string.Format("{0:N2}", childItem.Credit);

                            row++;
                        }

                        // Insert empty row between parent data
                        row++;
                    }

                    // Auto-fit column widths
                    worksheet.Cells.AutoFitColumns();

                    // Save the file
                    var stream = new MemoryStream(package.GetAsByteArray());
                    stream.Position = 0;

                    // Prepare the response for file download
                    var fileName = "ReportMovement.xlsx";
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
        #endregion "transactions_ Screen_Subitems_Item_Movement_Report"
        //=================================================================
        #region==========Print==

        public async Task<IActionResult> PrintIndex(SubitemsDto filter)
        {
            var chk = await permission.HasPermission(1928, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<SubitemsDto, AccAccountsVw>(filter, new List<AccAccountsVw>());
            await GetDDlWithDefaultAdd(filter, localization.GetResource1("All"));
            try
            {
                // get facility data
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
                        return View("PrintIndex", model);
                    }
                    else
                    {
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                        return View("Index", model);
                    }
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


        #endregion
    }
}
