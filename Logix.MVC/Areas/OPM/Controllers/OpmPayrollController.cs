using Castle.Core.Resource;
using Logix.Application.Common;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.SAL;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.GB;
using Logix.Domain.Main;
using Logix.Domain.OPM;
using Logix.Domain.SAL;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Globalization;
using System.Drawing;
using NuGet.Packaging;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class OpmPayrollController : Controller
    {
        private readonly IOPMServiceManager opmServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IAccServiceManager accServiceManager;
        private readonly IFilesHelper filesHelper;

        public OpmPayrollController(IOPMServiceManager opmServiceManager,
            IHrServiceManager hrServiceManager,
            IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ISessionHelper session,
            IDDListHelper listHelper,
            ILocalizationService localization
             , ISysConfigurationHelper configurationHelper,
            IAccServiceManager accServiceManager,
              IFilesHelper filesHelper
            )
        {
            this.opmServiceManager = opmServiceManager;
            this.hrServiceManager = hrServiceManager;
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.listHelper = listHelper;
            this.localization = localization;
            this.configurationHelper = configurationHelper;
            this.accServiceManager = accServiceManager;
            this.filesHelper = filesHelper;
        }
        #region "transactions_load"
        [HttpGet]
        public async Task<IActionResult> FillLocations(string contractCode)
        {
            var locations = new SelectList(new List<DDListItem<OpmContractLocationDto>>());

            var contractId = await opmServiceManager.OpmContractService.GetOne(c => c.Id, c => c.Code != null && c.Code.Equals(contractCode));
            if (contractId.Succeeded && contractId.Data > 0)
            {
                var contractLocations = await opmServiceManager.OpmContractLocationService.GetAllVW(l => l.ContractId == contractId.Data && l.IsDeleted == false);
                if (contractLocations.Succeeded && contractLocations.Data.Any())
                {
                    locations = listHelper.GetFromList<long>(contractLocations.Data.DistinctBy(l => l.LocationId).Select(l => new DDListItem<long> { Name = l.LocationName, Value = (long)l.LocationId }), hasDefault: true);
                    return Json(new { locations });
                }
            }
            return Json(new { locations });
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDl(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<long>(branches.Select(s => new DDListItem<long> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //------------------------------------------------------------------
            var FinYear = await accServiceManager.AccFinancialYearService.GetAll(x => x.IsDeleted == false);
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), selectedValue: (int)(session.FinYear), hasDefault: false);
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var alldeFacility = await accServiceManager.AccFacilityService.GetAll();
            var deFacility = alldeFacility.Data.Where(d => d.IsDeleted == false);
            var ddFacilityList = listHelper.GetFromList<long>(deFacility.Select(s => new DDListItem<long> { Name = lang == 1 ? s.FacilityName : s.FacilityName2 ?? s.FacilityName, Value = s.FacilityId }), selectedValue: (long)(session.FacilityId), defaultText: defaultText);
            ddlvm.AddList(nameof(ddFacilityList), ddFacilityList);
            //------------------------------------------

            var DDLWagesProtection = await listHelper.GetList(320, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLWagesProtection), DDLWagesProtection);
            //--------------------------------------------------------
            var allPayrollType = await hrServiceManager.HrPayrollTypeService.GetAll();
            var dePayrollType = allPayrollType.Data.Where(d => d.IsDeleted == false);
            var ddPayrollTypeList = listHelper.GetFromList<long>(dePayrollType.Select(s => new DDListItem<long> { Name = lang == 1 ? s.TypeName : s.TypeName2 ?? s.TypeName, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddPayrollTypeList), ddPayrollTypeList);

            var contractLocations = new List<SysDepartmentDto>();
            var contractLocationsDDl = listHelper.GetFromList<long>(contractLocations.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(contractLocationsDDl), contractLocationsDDl);
            //------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefaultAdd(OPMPayrollDto model, bool hasDefault = true, string defaultText = "all")
        {

            if (model == null)
            {
                return await GetDDl();
            }
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLjobCat = await listHelper.GetList(5, hasDefault: true, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), selectedValue: (long)(model.LocationId ?? 0), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), selectedValue: (long)(model.DeptId ?? 0), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<long>(branches.Select(s => new DDListItem<long> { Name = s.BraName, Value = s.BranchId }), selectedValue: model.BranchId ?? 0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //------------------------------------------------------------------
            var FinYear = await accServiceManager.AccFinancialYearService.GetAll(x => x.IsDeleted == false);
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), selectedValue: (int)(session.FinYear), hasDefault: false);
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), selectedValue: Convert.ToInt64((model.MsMonth)), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var alldeFacility = await accServiceManager.AccFacilityService.GetAll();
            var deFacility = alldeFacility.Data.Where(d => d.IsDeleted == false);
            var ddFacilityList = listHelper.GetFromList<long>(deFacility.Select(s => new DDListItem<long> { Name = lang == 1 ? s.FacilityName : s.FacilityName2 ?? s.FacilityName, Value = s.FacilityId }), selectedValue: (long)(session.FacilityId), defaultText: defaultText);
            ddlvm.AddList(nameof(ddFacilityList), ddFacilityList);
            //------------------------------------------

            var DDLWagesProtection = await listHelper.GetList(320, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLWagesProtection), DDLWagesProtection);
            //--------------------------------------------------------
            var allPayrollType = await hrServiceManager.HrPayrollTypeService.GetAll();
            var dePayrollType = allPayrollType.Data.Where(d => d.IsDeleted == false);
            var ddPayrollTypeList = listHelper.GetFromList<long>(dePayrollType.Select(s => new DDListItem<long> { Name = lang == 1 ? s.TypeName : s.TypeName2 ?? s.TypeName, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddPayrollTypeList), ddPayrollTypeList);
            //----------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            if (!string.IsNullOrEmpty(model.ContractCode))
            {
                var locations = new SelectList(new List<DDListItem<OpmContractLocationDto>>());

                var contractId = await opmServiceManager.OpmContractService.GetOne(c => c.Id, c => c.Code != null && c.Code.Equals(model.ContractCode));
                if (contractId.Succeeded && contractId.Data > 0)
                {
                    var contractLocations = await opmServiceManager.OpmContractLocationService.GetAllVW(l => l.ContractId == contractId.Data && l.IsDeleted == false);
                    if (contractLocations.Succeeded && contractLocations.Data.Any())
                    {
                        var contractLocationsDDl = listHelper.GetFromList<long>(contractLocations.Data.DistinctBy(l => l.LocationId).Select(l => new DDListItem<long> { Name = l.LocationName, Value = (long)l.LocationId }), hasDefault: true, defaultText: "all", selectedValue: Convert.ToInt64(model.LocationId));
                        ddlvm.AddList(nameof(contractLocationsDDl), contractLocationsDDl);
                    }
                }
            }
            else
            {
                var contractLocations = new List<SysDepartmentDto>();
                var contractLocationsDDl = listHelper.GetFromList<long>(contractLocations.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
                ddlvm.AddList(nameof(contractLocationsDDl), contractLocationsDDl);
            }
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }


        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(OPMPayrollDto model, bool hasDefault = true, string defaultText = null)
        {

            if (model == null)
            {
                return await GetDDl();
            }
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<long>(branches.Select(s => new DDListItem<long> { Name = s.BraName, Value = s.BranchId }), selectedValue: model.BranchId ?? 0, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //------------------------------------------------------------------
            var FinYear = await accServiceManager.AccFinancialYearService.GetAll(x => x.IsDeleted == false);
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), selectedValue: (int)(session.FinYear), hasDefault: false);
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), selectedValue: int.Parse((model.MsMonth)), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var alldeFacility = await accServiceManager.AccFacilityService.GetAll();
            var deFacility = alldeFacility.Data.Where(d => d.IsDeleted == false);
            var ddFacilityList = listHelper.GetFromList<long>(deFacility.Select(s => new DDListItem<long> { Name = lang == 1 ? s.FacilityName : s.FacilityName2 ?? s.FacilityName, Value = s.FacilityId }), selectedValue: (long)(model.FacilityId), defaultText: defaultText);
            ddlvm.AddList(nameof(ddFacilityList), ddFacilityList);
            //------------------------------------------

            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        private void SetErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }


        #endregion "transactions_load"
        #region "transactions_Search"

        public async Task<IActionResult> Index(OPMPayrollDto filter)
        {
            var chk = await permission.HasPermission(1989, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OPMPayrollDto, OpmPayrollVw>(filter, new List<OpmPayrollVw>());
            await GetDDl();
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



        [NonAction]
        public async Task<IQueryable<OpmPayrollVw>?> Filter(OPMPayrollDto filter)
        {
            try
            {
                var items = await opmServiceManager.OpmPayrollService.GetAllVW(a => a.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return res;
                    }

                    if (filter.FinancelYear > 0)
                    {
                        var FinYear = await accServiceManager.AccFinancialYearService.GetOne(x => x.FinYear == filter.FinancelYear);
                        res = res.Where(r => r.FinancelYear > 0 && r.FinancelYear.Equals(FinYear.Data.FinYearGregorian));
                    }
                    if (!string.IsNullOrEmpty(filter.MsMonth))
                    {
                        res = res.Where(r => !string.IsNullOrEmpty(r.MsMonth) && r.MsMonth.Contains(filter.MsMonth));
                    }
                    if (filter.PayrollTypeId > 0)
                        res = res.Where(r => r.PayrollTypeId > 0 && r.PayrollTypeId.Equals(filter.PayrollTypeId));

                    if (filter.MsCode > 0)
                        res = res.Where(r => r.MsCode > 0 && r.MsCode.Equals(filter.MsCode));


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

        #region "transactions_PayrollAdd"
        public async Task<IActionResult> PayrollAdd(OPMPayrollVm filter)
        {

            var chk = await permission.HasPermission(1989, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            SetErrors();
            await GetDDl();

            var model = new OPMPayrollVm();
            try
            {
                session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());

                return View("PayrollAdd", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("PayrollAdd", model);
            }
        }

        public async Task<IActionResult> PayrollAddFilter(OPMPayrollVm filter)
        {
            SetErrors();

            if (!ModelState.IsValid)
            {
                await GetDDlWithDefaultAdd(filter.OPMPayrollDto);
                return View("PayrollAdd", filter);

            }

            var model = new OPMPayrollVm();
            try
            {
                var searchResult = await PayrollFilter(filter);


                if (searchResult != null && searchResult.Children != null && searchResult.Children.Count() > 0)
                {
                    model = searchResult;
                    await GetDDlWithDefaultAdd(filter.OPMPayrollDto);
                    return View("PayrollAdd", model);
                }
                else
                {
                    await GetDDlWithDefaultAdd(filter.OPMPayrollDto);


                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                    return View("PayrollAdd", model);
                }

            }
            catch (Exception exp)
            {
                await GetDDlWithDefaultAdd(filter.OPMPayrollDto);
                TempData.AddErrorMessage($"{exp.Message}");
                return View("PayrollAdd", model);
            }
        }
        [NonAction]
        public async Task<OPMPayrollVm?> PayrollFilter(OPMPayrollVm obj)
        {

            string MsgErrors = "";


            try
            {
                var OPMPayroll = new OPMPayrollVm();

                var employees = await opmServiceManager.OpmContarctEmpService.GetAllVW(e => e.IsDeleted == false);

                if (employees.Succeeded)
                {
                    var res = employees.Data.AsQueryable();
                    if (!string.IsNullOrEmpty(obj.OPMPayrollDto.ContractCode))
                    {
                        res = res.Where(r => r.ContractCode != null && r.ContractCode.Equals(obj.OPMPayrollDto.ContractCode));
                    }

                    //if (obj.OPMPayrollDto.LocationId > 0)
                    //    res = res.Where(r => r.LocationId > 0 && r.LocationId.Equals(obj.OPMPayrollDto.LocationId));

                    if (obj.OPMPayrollDto.BranchId > 0)
                        res = res.Where(r => r.BranchId > 0 && r.BranchId.Equals(obj.OPMPayrollDto.BranchId));
                    if (obj.OPMPayrollDto.FacilityId > 0)
                        res = res.Where(r => r.FacilityId > 0 && r.FacilityId.Equals(obj.OPMPayrollDto.FacilityId));

                    if (obj.OPMPayrollDto.DeptId > 0)
                        res = res.Where(r => r.DeptId > 0 && r.DeptId.Equals(obj.OPMPayrollDto.DeptId));

                    if (obj.OPMPayrollDto.LocationId > 0)
                        res = res.Where(e => e.SysDepLocationId != null && e.SysDepLocationId.Equals(obj.OPMPayrollDto.LocationId));

                    if (obj.OPMPayrollDto.JobCatagoriesId > 0)
                        res = res.Where(e => e.JobCatagoriesId != null && e.JobCatagoriesId.Equals(obj.OPMPayrollDto.JobCatagoriesId));


                    if (!string.IsNullOrEmpty(obj.OPMPayrollDto.EmpCode))
                        res = res.Where(r => r.EmpCode != null && r.EmpCode.Contains(obj.OPMPayrollDto.EmpCode));

                    //if (!string.IsNullOrEmpty(obj.OPMPayrollDto.ContractCode))
                    //    res = res.Where(r => r.ContractCode != null && r.ContractCode.Contains(obj.OPMPayrollDto.ContractCode));


                    foreach (var item in res)
                    {
                        bool ISEXIT = true;
                        //-------------------------------------------------------------------
                        if (!string.IsNullOrEmpty(obj.OPMPayrollDto.EmpCode))
                        {
                            var FinYear = await accServiceManager.AccFinancialYearService.GetOne(s => s.FinYearGregorian, x => x.FinYear == obj.OPMPayrollDto.FinancelYear);

                            var Emp = await opmServiceManager.OpmPayrollDService.GetAllVW(x => x.EmpCode == obj.OPMPayrollDto.EmpCode && x.MsMonth == obj.OPMPayrollDto.MsMonth && x.FinancelYear == FinYear.Data && x.IsDeleted == false);
                            //var Emp = await opmServiceManager.OpmPayrollDService.GetAllVW(x => x.EmpCode == obj.OPMPayrollDto.EmpCode && x.MsMonth == obj.OPMPayrollDto.MsMonth && x.FinancelYear == FinYear.Data && x.IsDeleted == false && x.ItemsId==item.ItemsId);

                            if (Emp.Data.Count() > 0)
                            {
                                MsgErrors += item.EmpCode + ",";

                                ISEXIT = false;

                            }
                        }
                        else
                        {
                            var FinYear = await accServiceManager.AccFinancialYearService.GetOne(s => s.FinYearGregorian, x => x.FinYear == obj.OPMPayrollDto.FinancelYear);

                            var Emp = await opmServiceManager.OpmPayrollDService.GetAllVW(x => x.EmpId == item.EmpId && x.MsMonth == obj.OPMPayrollDto.MsMonth && x.FinancelYear == FinYear.Data && x.IsDeleted == false);
                            //var Emp = await opmServiceManager.OpmPayrollDService.GetAllVW(x => x.MsMonth == obj.OPMPayrollDto.MsMonth && x.FinancelYear == FinYear.Data && x.IsDeleted == false && x.ItemsId==item.ItemsId);

                            if (Emp.Data.Count() > 0)
                            {


                             


                                ISEXIT = false;
                                MsgErrors += item.EmpCode + ",";



                               

                            }
                        }

                        decimal? HOverPrice = 0;
                        if (item.AccordingTo == 1)
                        {
                            //HOverPrice = Math.Round((decimal)((item.Salary / 30) / item.WorkHours), 4);
                            HOverPrice = Math.Round((decimal)(((item.Salary ?? 1) / 30) / item.WorkHours), 4);
                        }
                        else if (item.AccordingTo == 2)
                        {
                            //HOverPrice = Math.Round((decimal)((item.HSalary / 30) / item.WorkHours), 4);
                            HOverPrice = Math.Round((decimal)(((item.HSalary ?? 1) / 30) / item.WorkHours), 4);
                        }
                        else
                        {
                            var PolicyValue = await opmServiceManager.OpmPolicyService.GetOne(s => s.Value, e => e.IsDeleted == false && e.AccordingTo == item.AccordingTo && e.TypeId == item.TypeId);
                            HOverPrice = PolicyValue.Data;
                        }
                        //----------------------------------- سياسة الغياب 
                        decimal? Absenceprice = 0;
                        if (item.AbsenceAccordingTo == 1)
                        {
                            //Absenceprice = Math.Round((decimal)((item.Salary / 30) ), 4);
                            Absenceprice = Math.Round((decimal)((item.Salary ?? 1) / 30), 4);
                        }
                        else if (item.AbsenceAccordingTo == 2)
                        {
                            //Absenceprice = Math.Round((decimal)((item.HSalary / 30)), 4);
                            Absenceprice = Math.Round((decimal)((item.HSalary ?? 1) / 30), 4);
                        }
                        else
                        {
                            var AbsencePolicyValue1 = await opmServiceManager.OpmPolicyService.GetOne(s => s.Value, e => e.IsDeleted == false && e.AccordingTo == item.AbsenceAccordingTo && e.TypeId == item.AbsenceTypeID);
                            Absenceprice = AbsencePolicyValue1.Data;
                        }


                        //--------------------------------------------------------   التقريب في مسيرات الرواتب الى عدد خانات
                        string Digit = "2";
                        Digit = await configurationHelper.GetValue(71, session.FacilityId);
                        if (string.IsNullOrEmpty(Digit))
                        {
                            Digit = "2";
                        }
                        //--------------------------------------------------------   الحضور
                        string CheckContractexpiry_Date = "0"; //--------التشييك على تاريخ انتهاء العقد في مسير الرواتب	
                        CheckContractexpiry_Date = await configurationHelper.GetValue(69, session.FacilityId);
                        if (string.IsNullOrEmpty(CheckContractexpiry_Date))
                        {
                            CheckContractexpiry_Date = "0";
                        }
                        int Attendance = AttendanceValue(CheckContractexpiry_Date, item.Doappointment, item.ContractExpiryDate, obj.OPMPayrollDto.StartDate, obj.OPMPayrollDto.EndDate);

                        //-------------------------------------------------------- عدد الايام 

                        int CntDay = await GetEmployeeVacationCntDay((int)item.EmpId, obj.OPMPayrollDto.StartDate, obj.OPMPayrollDto.EndDate);

                        //--------------------------------------------------------   التقريب في مسيرات الرواتب الى عدد خانات

                        #region "OverTimePolicy"
                        decimal OverTime = 0;
                        decimal HOverTime = 0;
                        decimal HOverPrice2 = 0;
                        var OverTimePolicy = await opmServiceManager.OpmPolicyService.GetOne(s => s.Id == item.OverTimePolicy);
                        if (OverTimePolicy.Succeeded)
                        {
                            if (OverTimePolicy.Data.AccordingTo == 3)
                            {
                                var resultOverTime = await GetEmployeeOverTime((int)item.EmpId, obj.OPMPayrollDto.StartDate, obj.OPMPayrollDto.EndDate);
                                HOverTime = resultOverTime.Item2;
                                HOverPrice2 = Math.Round((decimal)(OverTimePolicy.Data.Value), 4);
                                OverTime = Math.Round((decimal)HOverTime * HOverPrice2, int.Parse(Digit)); // قيمة الإجمالي للوقت الإضافي


                            }
                            else if (OverTimePolicy.Data.AccordingTo == 1)
                            {

                                var resultOverTime = await GetEmployeeOverTime((int)item.EmpId, obj.OPMPayrollDto.StartDate, obj.OPMPayrollDto.EndDate);
                                HOverTime = resultOverTime.Item2; // قيمة الساعات للوقت الإضافي
                                HOverPrice2 = Math.Round((decimal)((item.Salary / 30) / item.WorkHours), 4);
                                var OverTimevalue = Math.Round((decimal)(OverTimePolicy.Data.Value), 4);
                                OverTime = Math.Round((decimal)(OverTimevalue != 0 ? OverTimevalue : 1) * HOverTime * HOverPrice2, int.Parse(Digit)); // قيمة الإجمالي للوقت الإضافي



                            }
                            else if (OverTimePolicy.Data.AccordingTo == 2)
                            {

                                var resultOverTime = await GetEmployeeOverTime((int)item.EmpId, obj.OPMPayrollDto.StartDate, obj.OPMPayrollDto.EndDate);
                                HOverTime = resultOverTime.Item2; // قيمة الساعات للوقت الإضافي
                                //HOverPrice2 = Math.Round((decimal)((item.HSalary / 30) / item.WorkHours), 4);
                                HOverPrice2 = resultOverTime.Item1;
                                /*     HOverPrice2 = Math.Round((decimal)(((item.HSalary ?? 1) / 30) / item.WorkHours), 4);*/
                                //OverTime = Math.Round((decimal)HOverTime * HOverPrice2, int.Parse(Digit)); // قيمة الإجمالي للوقت الإضافي
                                OverTime = Math.Round((decimal)HOverPrice2, int.Parse(Digit)); // قيمة الإجمالي للوقت الإضافي



                            }


                        }
                        #endregion "OverTimePolicy"
                        //-------------------------------------------------------- الغياب 
                        #region "AbsencePolicy"
                        int AbsenceCount = await GetEmployeeAbsenceCount((int)item.EmpId, obj.OPMPayrollDto.StartDate, obj.OPMPayrollDto.EndDate);

                        var AbsencePolicyValue = await opmServiceManager.OpmPolicyService.GetOne(s => s.Id == item.AbsencePolicy);
                        decimal AbsenceFn = 0;
                        decimal Absence = 0;
                        if (AbsencePolicyValue.Succeeded)
                        {
                            if (AbsencePolicyValue.Data.AccordingTo == 3)
                            {
                                AbsenceFn = await HRApplyPoliciesFn(session.FacilityId, item.AbsencePolicy ?? 0, item.EmpId);
                                Absence = Math.Round(AbsenceCount * 1 * (AbsencePolicyValue.Data.Value), int.Parse(Digit));
                            }
                            else
                            {
                                AbsenceFn = await HRApplyPoliciesFn(session.FacilityId, item.AbsencePolicy ?? 0, item.EmpId);
                                Absence = Math.Round(AbsenceCount * 1 * (AbsenceFn / 30), int.Parse(Digit));


                            }

                        }
                        #endregion "AbsencePolicy"
                        ///--------------------التاخير-------
                        #region "DelayPolicy"
                        int DelayPolicy = 1;

                        //DelayPolicy = await configurationHelper.GetValue(12, session.FacilityId);
                        //if (string.IsNullOrEmpty(DelayPolicy))
                        //{
                        //    DelayPolicy = "0";
                        //}
                        int DelayCount = await GetDelayCount((int)item.EmpId, obj.OPMPayrollDto.StartDate, obj.OPMPayrollDto.EndDate);

                        decimal DelayFn = 0;
                        decimal Delayvalue = 0;
                        decimal Delay = 0;
                        var LatePolicyValue = await opmServiceManager.OpmPolicyService.GetOne(s => s.Id == item.LatePolicy);
                        if (LatePolicyValue.Succeeded)
                        {
                            if (LatePolicyValue.Data.AccordingTo == 3)
                            {
                                Delayvalue = LatePolicyValue.Data.Value;
                                Delay = Math.Round((DelayCount * DelayPolicy * (Delayvalue != 0 ? Delayvalue : 1) ), int.Parse(Digit));
                            }
                            else
                            {
                                DelayFn = await HRApplyPoliciesFn(session.FacilityId, item.LatePolicy ?? 0, item.EmpId);
                                Delayvalue = (DelayFn / 30 / (item.DailyWorkingHours != 0 ? item.DailyWorkingHours ?? 1 : 1)) / 60;
                                Delay = Math.Round((DelayCount * DelayPolicy * Delayvalue), int.Parse(Digit));

                            }

                        }

                        #endregion "DelayPolicy"
                        var Catagories = await mainServiceManager.SysLookupDataService.GetOne(x => x.Isdel == false && x.CatagoriesId == 5 && x.Code == item.JobCatagoriesId);
                        List<OPMPayrollDDto> childs = new List<OPMPayrollDDto>();
                        var contractEmp = new OPMPayrollDDto()
                        {
                            ContractId = item.ContractId,
                            ContractCode = item.ContractCode,
                            EmpId = item.EmpId,
                            EmpCode = item.EmpCode,
                            EmpName = item.EmpName,
                            EmpName2 = item.EmpName2,
                            LocationName = item.LocationName,
                            LocationName2 = item.LocationName2,
                            Salary = item.Salary,
                            CountDayWork = Attendance - CntDay,
                            CntAbsence = AbsenceCount,
                            Absence = Absence,
                            Delay = Delay,
                            IsSelected = false,
                            Net = (item.Salary + OverTime - Absence - Delay),
                            EmpAccountNo = item.AccountNo,
                            BankId = item.BankId,
                            HOverTime = HOverTime,
                            OverTime = OverTime,
                            LocationId = item.LocationId,
                            JobId = item.JobCatagoriesId.ToString(),
                            ItemsId = item.ItemsId,
                            HOverPrice = HOverPrice,
                            Absenceprice = Absenceprice,
                            CatagoriesName= Catagories.Data.Name,
                            CatagoriesName2 = Catagories.Data.Name2,
                        };
                        if (ISEXIT == true)
                        {
                            OPMPayroll.Children.Add(contractEmp);
                        }
                       

                    }

                    if (!string.IsNullOrEmpty(MsgErrors))
                    {
                        MsgErrors = MsgErrors.Substring(0, MsgErrors.Length - 1);
                        string Massge = "تم الاضافة للموظف لهذا الشهر مسبقا" + " " + MsgErrors;
                        TempData.AddErrorMessage($"{Massge}");
                        return OPMPayroll;
                    }
                    return OPMPayroll;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return null;
            }
        }
        [HttpPost]
        public async Task<ActionResult> PayrollAdd(OPMPayrollVm obj, String? Name)
        {
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
            var chk = await permission.HasPermission(1989, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }

            SetErrors();
            if (!ModelState.IsValid)
            {
                var ddl = await GetDDl();
                return View(obj);
            }
            try
            {
                var details = obj.Children.Where(x => x.IsSelected == false);
                while (details.Count() > 0)
                {
                    TempData.AddErrorMessage("Chooseitems");
                    var ddl = await GetDDl();
                    return View(obj);
                }

                var FinYear = await accServiceManager.AccFinancialYearService.GetOne(x => x.FinYearGregorian, s => s.FinYear == obj.OPMPayrollDto.FinancelYear && s.IsDeleted == false);
                var MsMothTxt = await hrServiceManager.InvestMonthService.GetOne(x => x.MonthName, S => S.MonthId == int.Parse(obj.OPMPayrollDto.MsMonth));
                obj.OPMPayrollDto.FinancelYear = FinYear.Data;
                obj.OPMPayrollDto.MsMothTxt = MsMothTxt.Data;
                var items = await opmServiceManager.OpmPayrollService.GetAll(x => x.IsDeleted == false);
                long codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data.Where(x => x.FacilityId == session.FacilityId);
                    codeAut = filteredItems.Select(t => t.MsCode != null ? Convert.ToInt64(t.MsCode) : 0).DefaultIfEmpty().Max() + 1;
                }
                obj.OPMPayrollDto.MsCode = codeAut;
                var add = await opmServiceManager.OpmPayrollService.AddDetails(obj);
                if (add.Succeeded)

                {
                    var addFile = await filesHelper.SaveFiles(add.Data.MsId, 133);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }
                    var ddl = await GetDDl();
                    TempData.AddSuccessMessage("success");
                    //return RedirectToAction(nameof(Index));
                    obj.OPMPayrollDto.MsId = add.Data.MsId;
                    return View(obj);
                }
                else
                {
                    TempData.AddErrorMessage($"{add.Status.message}");
                    var ddl = await GetDDl();

                    return View(obj);
                }
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                var ddl = await GetDDl();
                return View();
            }
        }
        public int AttendanceValue(string checkContractExpiryDate, string doAppointment, string contractExpiryDate, string startDate, string endDate)
        {
            int result = 0;

            DateTime? doAppointmentDate = null;
            DateTime? contractExpiryDateValue = null;
            DateTime? startDateValue = null;
            DateTime? endDateValue = null;

            if (doAppointment != null && DateTime.TryParseExact(doAppointment, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime doAppointmentParsed))
                doAppointmentDate = doAppointmentParsed;

            if (contractExpiryDate != null && DateTime.TryParseExact(contractExpiryDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime contractExpiryDateParsed))
                contractExpiryDateValue = contractExpiryDateParsed;

            if (startDate != null && DateTime.TryParseExact(startDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDateParsed))
                startDateValue = startDateParsed;

            if (endDate != null && DateTime.TryParseExact(endDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDateParsed))
                endDateValue = endDateParsed;

            if (checkContractExpiryDate != "1")
            {
                if (doAppointmentDate.HasValue && startDateValue.HasValue && doAppointmentDate > startDateValue)
                {
                    result = 30 - (int)(doAppointmentDate.Value - startDateValue.Value).TotalDays;
                }
                else
                {
                    result = 30;
                }
            }
            else
            {
                if (contractExpiryDateValue.HasValue && endDateValue.HasValue && contractExpiryDateValue > endDateValue)
                {
                    if (doAppointmentDate.HasValue && startDateValue.HasValue && doAppointmentDate > startDateValue)
                    {
                        result = 30 - (int)(doAppointmentDate.Value - startDateValue.Value).TotalDays;
                    }
                    else
                    {
                        result = 30;
                    }
                }
                else
                {
                    if (doAppointmentDate.HasValue && startDateValue.HasValue && contractExpiryDateValue.HasValue)
                    {
                        int daysBeforeContractExpiry = (int)(startDateValue.Value - contractExpiryDateValue.Value).TotalDays;
                        int daysAfterDoAppointment = (doAppointmentDate > startDateValue) ? (30 - (int)(doAppointmentDate.Value - startDateValue.Value).TotalDays) : 30;
                        result = 31 - (daysAfterDoAppointment - daysBeforeContractExpiry);
                    }
                }
            }

            return result;
        }

        //public int AttendanceValue(string checkContractExpiryDate, string doAppointment, string contractExpiryDate, string startDate, string endDate)
        //{
        //    int result = 0;

        //    DateTime? doAppointmentDate = null;
        //    DateTime? contractExpiryDateValue = null;
        //    DateTime? startDateValue = null;
        //    DateTime? endDateValue = null;

        //    if (doAppointment != null && DateTime.TryParseExact(doAppointment, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime doAppointmentParsed))
        //        doAppointmentDate = doAppointmentParsed;

        //    if (contractExpiryDate != null && DateTime.TryParseExact(contractExpiryDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime contractExpiryDateParsed))
        //        contractExpiryDateValue = contractExpiryDateParsed;

        //    if (startDate != null && DateTime.TryParseExact(startDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDateParsed))
        //        startDateValue = startDateParsed;

        //    if (endDate != null && DateTime.TryParseExact(endDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDateParsed))
        //        endDateValue = endDateParsed;

        //    if (checkContractExpiryDate != "1")
        //    {
        //        if (doAppointmentDate.HasValue && startDateValue.HasValue && doAppointmentDate > startDateValue)
        //        {
        //            int daysInMonth = (startDateValue.Value.Year == startDateValue.Value.Year && startDateValue.Value.Month == startDateValue.Value.Month)
        //                                ? endDateValue.Value.Day - startDateValue.Value.Day + 1
        //                                : DateTime.DaysInMonth(startDateValue.Value.Year, startDateValue.Value.Month) - startDateValue.Value.Day + 1;
        //            result = daysInMonth - (int)(doAppointmentDate.Value - startDateValue.Value).TotalDays;
        //        }
        //        else
        //        {
        //            int daysInMonth = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
        //            result = daysInMonth;
        //        }
        //    }
        //    else
        //    {
        //        if (contractExpiryDateValue.HasValue && endDateValue.HasValue && contractExpiryDateValue > endDateValue)
        //        {
        //            if (doAppointmentDate.HasValue && startDateValue.HasValue && doAppointmentDate > startDateValue)
        //            {
        //                int daysInMonth = (startDateValue.Value.Year == endDateValue.Value.Year && startDateValue.Value.Month == endDateValue.Value.Month)
        //                                ? endDateValue.Value.Day - startDateValue.Value.Day + 1
        //                                : DateTime.DaysInMonth(startDateValue.Value.Year, startDateValue.Value.Month) - startDateValue.Value.Day + 1;
        //                result = daysInMonth - (int)(doAppointmentDate.Value - startDateValue.Value).TotalDays;
        //            }
        //            else
        //            {
        //                int daysInMonth = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
        //                result = daysInMonth;
        //            }
        //        }
        //        else
        //        {
        //            if (doAppointmentDate.HasValue && startDateValue.HasValue && contractExpiryDateValue.HasValue)
        //            {
        //                int daysBeforeContractExpiry = (int)(startDateValue.Value - contractExpiryDateValue.Value).TotalDays;
        //                int daysAfterDoAppointment = (doAppointmentDate > startDateValue) ? (DateTime.DaysInMonth(doAppointmentDate.Value.Year, doAppointmentDate.Value.Month) - (int)(doAppointmentDate.Value - startDateValue.Value).TotalDays) : DateTime.DaysInMonth(doAppointmentDate.Value.Year, doAppointmentDate.Value.Month);
        //                int daysInMonth = DateTime.DaysInMonth(doAppointmentDate.Value.Year, doAppointmentDate.Value.Month);
        //                result = daysInMonth - (daysAfterDoAppointment - daysBeforeContractExpiry);
        //            }
        //        }
        //    }

        //    return result;
        //}

        public async Task<int> GetEmployeeAbsenceCount(int employeeID, string attStartDate, string attEndDate)
        {
            try
            {
                var absence = await hrServiceManager.HrAbsenceService.GetAll(x=>x.IsDeleted==false && x.EmpId == employeeID);
                if (absence.Succeeded)
                {
                    var absenceCount = absence.Data
                        .Count(a => a.EmpId == employeeID && a.IsDeleted == false &&
                            DateTime.ParseExact(a.AbsenceDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= DateTime.ParseExact(attStartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) &&
                            DateTime.ParseExact(a.AbsenceDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= DateTime.ParseExact(attEndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture));
                    return absenceCount;
                }
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return 0;
            }

            return 0;
        }
        public async Task<int> GetEmployeeVacationCntDay(int employeeID, string attStartDate, string attEndDate)
        {
            try
            {
                if (attStartDate == null || attEndDate == null)
                {
                    return 0;
                }

                var res = await hrServiceManager.HrVacationsService.GetAll(v => v.EmpId == employeeID && v.IsDeleted == false && v.IsSalary == true);
                if (res.Succeeded)
                {
                    var vacation = res.Data.AsEnumerable().Where(u => u.VacationSdate != null &&
                        DateHelper.StringToDate1(u.VacationSdate) >= DateHelper.StringToDate1(attStartDate) &&
                        DateHelper.StringToDate1(u.VacationEdate) <= DateHelper.StringToDate1(attEndDate)).ToList()
                        .Sum(v => (int)((DateTime.ParseExact(v.VacationEdate, "yyyy/MM/dd", CultureInfo.InvariantCulture) > DateTime.ParseExact(attEndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)
                        ? DateTime.ParseExact(attEndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)
                        : DateTime.ParseExact(v.VacationEdate, "yyyy/MM/dd", CultureInfo.InvariantCulture)).Date - DateHelper.StringToDate1(v.VacationSdate).Date).TotalDays);

                    return vacation;
                }

                return 0;
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return 0;
            }
        }


        public async Task<int> GetDelayCount(int employeeID, string attStartDate, string attEndDate)
        {
            try
            {
                DateTime? startDate;
                DateTime? endDate;
                if (!DateTime.TryParseExact(attStartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedStartDate))
                    startDate = null;
                else
                    startDate = parsedStartDate;

                if (!DateTime.TryParseExact(attEndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedEndDate))
                    endDate = null;
                else
                    endDate = parsedEndDate;

                var res = await hrServiceManager.HrDelayService.GetAll(d => d.EmpId == employeeID && d.IsDeleted == false);
                if (res.Succeeded)
                {

                    var delayCount = res.Data.AsEnumerable().Where(u => u.DelayDate != null &&
                   DateHelper.StringToDate1(u.DelayDate) >= DateHelper.StringToDate1(attStartDate) &&
                   DateHelper.StringToDate1(u.DelayDate) <= DateHelper.StringToDate1(attEndDate)).ToList()
  .Sum(d => (int)d.DelayTime.Value.TotalMinutes);

                    return delayCount;
                }


                return 0;
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return 0;
            }
        }
        public async Task<decimal> HRApplyPoliciesFn(long FacilityID, int PolicieID, long? EmpID)
        {
            try
            {
                int? RateType = 0;
                int? AccordingTo = 0;
                bool Salary = false;
                decimal? Value = null;
                string Deductions = null;
                decimal RetAmount = 0;


                var res = await opmServiceManager.OpmPolicyService.GetOne(x => x.FacilityId == FacilityID && x.IsDeleted == false && x.Id == PolicieID);
                if (res.Succeeded)
                {

                    if (res != null)
                    {
                        RateType = res.Data.TypeId;
                        AccordingTo = res.Data.AccordingTo;
                        Salary = true;
                        Value = res.Data.Value;
                    }
                    //	--في حال لم يتم عمل اعداد لسياسة التأخرات يتم الإحتساب من الأساسي فقط
                   



                    decimal? HrBasicSalary = 0;
                    decimal? CoBasicSalary = 0;
                    decimal TotalSalary = 0;
                    decimal NetSalary = 0;
                    decimal TotalDeduction = await GetTotalAllowanceDeduction(EmpID??0, 2);
                    decimal TotalAllawance = await GetTotalAllowanceDeduction(EmpID??0, 1);
                    //            //TotalDeduction_Custom = await GetTotalAllowanceDeduction(EmpID, 2);
                    //            //TotalAllawance_Custom = await GetTotalAllowanceDeduction(EmpID, 1);
                    //------------- (Contract)في حال كان  سياسة اختساب من راتب الموظف 

                    var ContractSalary = await opmServiceManager.OpmContarctEmpService.GetOneVW(x => x.EmpId == EmpID && x.IsDeleted == false);
                    if (ContractSalary.Succeeded)
                    {
                        CoBasicSalary = ContractSalary.Data.Salary;
                    }

                    //------------- (Hr)في حال كان  سياسة اختساب من راتب الموظف 
                    var EmpSalary = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id == EmpID && x.IsDeleted == false);
                    if (EmpSalary.Succeeded)
                    {
                        HrBasicSalary = EmpSalary.Data.Salary;
                    }


                    //------------- (Contract)في حال كان  سياسة اختساب من راتب الموظف 
                    if (RateType == 1 && AccordingTo == 1)
                    {
                        RetAmount = CoBasicSalary ?? 0;

                    }
                    //------------- (Hr)في حال كان  سياسة اختساب من راتب الموظف 
                   /// --الراتب الإجمالي
                    else if (RateType == 1 && AccordingTo == 2)
                    {
                        RetAmount = HrBasicSalary ?? 0 + TotalAllawance;

                    }

                   ////// --الراتب الصافي
                   // else if (RateType == 1 && AccordingTo == 2)
                   // {
                   //     RetAmount = HrBasicSalary ?? 0 + TotalAllawance - TotalDeduction;

                   // }


                    //------------- (Contract)في حال كان  سياسة اختساب من راتب الموظف 

                    else if (RateType == 2 && AccordingTo == 1)
                    {
                        RetAmount = CoBasicSalary ?? 0;
                    }
                    //------------- (Hr)في حال كان  سياسة اختساب من راتب الموظف 
                    //	-- الراتب الإجمالي
                    else if (RateType == 2 && AccordingTo == 2)
                    {
                        RetAmount = HrBasicSalary ?? 0 + TotalAllawance;
                    }

                    ////--الراتب الصافي
                    //else if (RateType == 2 && AccordingTo == 2)
                    //{
                    //    RetAmount = HrBasicSalary ?? 0 + TotalAllawance - TotalDeduction;
                    //}

                    //--------------------------------------- 3
                    else if (RateType == 3 && AccordingTo == 1)
                    {
                        RetAmount = CoBasicSalary ?? 0;
                    }
                    //------------- (Hr)في حال كان  سياسة اختساب من راتب الموظف 
                    //	-- الراتب الإجمالي
                    else if (RateType == 3 && AccordingTo == 2)
                    {
                        RetAmount = HrBasicSalary ?? 0 + TotalAllawance;
                    }
                    //-- الراتب الصافي
                    //else if (RateType == 3 && AccordingTo == 2)
                    //{
                    //    RetAmount = HrBasicSalary ?? 0 + TotalAllawance - TotalDeduction;

                    //}


                    return RetAmount;
                }
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return 0;
            }
            return 0;
        }


        public async Task<decimal> GetTotalAllowanceDeduction(long EmpID, long TypeID)
        {
            try
            {
                var res = await hrServiceManager.HrAllowanceDeductionService.GetAll(ad => ad.EmpId == EmpID && ad.TypeId == TypeID && ad.FixedOrTemporary == 1);
                decimal? totalAmount = 0;
                if (res.Succeeded)
                {
                    totalAmount = res.Data.Sum(ad => ad.Amount);
                    return totalAmount ?? 0;
                }
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
            }

            return 0;
        }

        //public async Task<decimal> HRApplyPoliciesFn(long FacilityID, int PolicieID, long? EmpID)

        //{
        //    try
        //    {
        //        int? RateType = 0;
        //        bool Salary = false;
        //        decimal? Value = null;
        //        string Deductions = null;
        //        decimal RetAmount = 0;


        //        var res = await opmServiceManager.OpmPolicyService.GetOne(x => x.FacilityId == FacilityID && x.IsDeleted == false && x.Id == PolicieID);
        //        if (res.Succeeded)
        //        {

        //            if (res != null)
        //            {
        //                RateType = res.Data.TypeId;
        //                Salary = true;
        //                Value = res.Data.Value;
        //            }

        //            if (RateType == 0 && PolicieID == 2)
        //            {
        //                RateType = 1;
        //            }
        //            else if (RateType == 0 && PolicieID == 3)
        //            {
        //                RateType = 2;
        //            }
        //            else if (RateType == 0 && PolicieID == 4)
        //            {
        //                RateType = 3;
        //            }
        //            else if (RateType == 0 && PolicieID == 5)
        //            {
        //                RateType = 2;
        //            }


        //            decimal? BasicSalary = 0;
        //            decimal TotalSalary = 0;
        //            decimal NetSalary = 0;
        //            decimal TotalDeduction = 0;
        //            decimal TotalAllawance = 0;
        //            decimal TotalDeduction_Custom = 0;
        //            decimal TotalAllawance_Custom = 0;

        //            //TotalDeduction = await GetTotalAllowanceDeduction(EmpID, 2);
        //            //TotalAllawance = await GetTotalAllowanceDeduction(EmpID, 1);
        //            //TotalDeduction_Custom = await GetTotalAllowanceDeduction(EmpID, 2);
        //            //TotalAllawance_Custom = await GetTotalAllowanceDeduction(EmpID, 1);

        //            var Empres = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id == EmpID);
        //            if (Empres.Succeeded)
        //            {
        //                BasicSalary = Empres.Data.Salary;
        //            }



        //            if (RateType == 1)
        //            {
        //                RetAmount = BasicSalary ?? 0;
        //            }
        //            else if (RateType == 2)
        //            {
        //                RetAmount = BasicSalary ?? 0 + TotalAllawance;
        //            }
        //            else if (RateType == 3)

        //            {
        //                RateType = 3;
        //                RetAmount = BasicSalary ?? 0 + TotalAllawance - TotalDeduction;
        //            }
        //            else if (RateType == 4)
        //            {
        //                if (Salary == true)
        //                {
        //                    RetAmount = BasicSalary ?? 0;

        //                }

        //            }




        //            return RetAmount;
        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        TempData.AddErrorMessage($"{exp.Message}");
        //        return 0;
        //    }
        //    return 0;
        //}
        //public async Task<(decimal, decimal)> GetEmployeeOverTime(int employeeID, string attStartDate, string attEndDate)
        //{
        //    try
        //    {
        //        var overtime = await hrServiceManager.HrOverTimeDService.GetAllVW(o => o.EmpId == employeeID && o.IsDeleted == false);
        //        if (overtime != null)
        //        {
        //            var overtimeCount = overtime.Data.AsEnumerable().Where(u => u.DateTran != null && !string.IsNullOrEmpty(u.DateTran) &&
        //                DateHelper.StringToDate1(u.DateTran) >= DateHelper.StringToDate1(attStartDate) &&
        //                DateHelper.StringToDate1(u.DateTran) <= DateHelper.StringToDate1(attEndDate)).ToList();

        //            decimal ValOverTime = 0;
        //            decimal H_OverTime = 0;

        //            foreach (var o in overtimeCount)
        //            {
        //                var oIdM = o.IdM; // استخراج القيمة في متغير مساعد
        //                var payrollDList = await opmServiceManager.OpmPayrollDService.GetAll();

        //                var hasPayrollData = false;

        //                foreach (var p in payrollDList.Data.ToList())
        //                {
        //                    var payrollData = await opmServiceManager.OpmPayrollService.GetById(p.MsId);
        //                    if (p.RefranceNo.HasValue && p.RefranceNo.Value == oIdM &&
        //                        !payrollData.Data.IsDeleted && payrollData.Data.PayrollTypeId == 4)
        //                    {
        //                        hasPayrollData = true;
        //                        break;
        //                    }
        //                }

        //                if (!hasPayrollData)
        //                {
        //                    var overtimeSum = overtimeCount
        //                        .Where(x => x.IdM == o.IdM)
        //                        .GroupBy(x => new { x.EmpId })
        //                        .Select(g => new { ValOverTime = g.Sum(x => x.Total) ?? 0, H_OverTime = g.Sum(x => x.Hours) ?? 0 })
        //                        .FirstOrDefault();

        //                    ValOverTime += overtimeSum.ValOverTime;
        //                    H_OverTime += overtimeSum.H_OverTime;
        //                }
        //            }

        //            return (ValOverTime, H_OverTime);
        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        TempData.AddErrorMessage($"{exp.Message}");
        //    }

        //    return (0, 0);
        //}
        public async Task<(decimal, decimal)> GetEmployeeOverTime(int employeeID, string attStartDate, string attEndDate)
        {
            try
            {
                var overtime = await hrServiceManager.HrOverTimeDService.GetAllVW(o => o.EmpId == employeeID && o.IsDeleted == false);
                if (overtime != null)
                {
                    var overtimeCount = overtime.Data.AsEnumerable().Where(u => u.DateTran != null && !string.IsNullOrEmpty(u.DateTran) &&
                        DateHelper.StringToDate1(u.DateTran) >= DateHelper.StringToDate1(attStartDate) &&
                        DateHelper.StringToDate1(u.DateTran) <= DateHelper.StringToDate1(attEndDate)).ToList();

                    decimal ValOverTime = 0;
                    decimal H_OverTime = 0;

                    foreach (var o in overtimeCount)
                    {
                        var oIdM = o.IdM; // استخراج القيمة في متغير مساعد
                        var payrollDList = await opmServiceManager.OpmPayrollDService.GetAll(x=>x.IsDeleted==false);

                        var hasPayrollData = false;

                        foreach (var p in payrollDList.Data.ToList())
                        {
                            var payrollData = await opmServiceManager.OpmPayrollService.GetById(p.MsId);
                            if (p.RefranceNo.HasValue && p.RefranceNo.Value == oIdM &&
                                !payrollData.Data.IsDeleted && payrollData.Data.PayrollTypeId == 4)
                            {
                                hasPayrollData = true;
                                break;
                            }
                        }

                        if (!hasPayrollData)
                        {
                            ValOverTime += o.Total ?? 0;
                            H_OverTime += o.Hours ?? 0;
                        }
                    }

                    return (ValOverTime, H_OverTime);
                }
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
            }

            return (0, 0);
        }


        #endregion "transactions_PayrollAdd"
        //=================transactions_Update================================
        #region "transactions_Update"
        public async Task<IActionResult> Edit(string encId)
        {

            var chk = await permission.HasPermission(1989, PermissionType.Edit);
            if (!chk)
            {
                return View("AccessDenied");
            }

            if (string.IsNullOrEmpty(encId))
            {
                await GetDDl();
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }

            try
            {

                long mainId = EncryptionHelper.Decrypt<long>(encId);
                var getItem = await opmServiceManager.OpmPayrollService.GetForUpdate<OPMPayrollDto>(mainId);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    var ddl = await GetDDlWithDefault(getItem.Data);
                    //await GetDDl();
                    var model = await opmServiceManager.OpmPayrollDService.GetAllVW(x => x.MsId == mainId && x.IsDeleted == false);
                    await filesHelper.HandleFilesEdit(mainId, 133);

                    int lang = session.Language;
                    
                    // تحويل البيانات إلى العرض
                    var viewModel = new OPMPayrollVm
                    {
                        OPMPayrollDto = getItem.Data,
                        Children2 = model.Data.ToList(),

                    };
                    return View(viewModel);
                }
                TempData.AddErrorMessage($"NoIdInUpdate");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception exp)
            {
                await GetDDl();
                TempData.AddErrorMessage($"{exp.Message}");
                return RedirectToAction(nameof(Index));
            }
        }





        #endregion "transactions_Update"
        //=================transactions_Delete================================
        #region "transactions_Delete"
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1989, PermissionType.Delete);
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
                var del = await opmServiceManager.OpmPayrollService.Remove(Id);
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
        #region "transactions_Excel"

        public async Task<IActionResult> Print(OPMPayrollDto filter)
        {
            var chk = await permission.HasPermission(1989, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OPMPayrollDto, OpmPayrollVw>(filter, new List<OpmPayrollVw>());
            await GetDDl();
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
                    var res = await Filter(filter);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                        return View("Print", model);
                    }
                }
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                }

                return View("Print", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Print", model);
            }
        }



     
        [HttpPost]
        public async Task<IActionResult> ExportExcel(OPMPayrollDto filter, string format = ExportFormat.Excel)
        {
            await GetDDl();
            var model = new SearchVM<OPMPayrollDto, OpmPayrollVw>(filter, new List<OpmPayrollVw>());
            int lang = session.Language;
          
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

                            // Add title to the file
                            string title = localization.GetHrResource("Payrolls");
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetHrResource("PayrollNo"),
                        localization.GetCommonResource("Tdate"),
                        localization.GetHrResource("Month"),
                        localization.GetHrResource("Month"),
                        localization.GetHrResource("FinancialYear"),
                        localization.GetHrResource("Status"),
                          localization.GetHrResource("PayrollType"),
                          localization.GetHrResource("Title"),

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
                                worksheet.Cells[row, 1].Value = item.MsCode;
                                worksheet.Cells[row, 2].Value = item.MsDate;
                                worksheet.Cells[row, 3].Value = item.MsMonth;
                                worksheet.Cells[row, 4].Value = item.MsMothTxt;
                                worksheet.Cells[row, 5].Value = item.FinancelYear;
                                worksheet.Cells[row, 6].Value = item.StatusName;
                                worksheet.Cells[row, 7].Value = item.TypeName;
                                worksheet.Cells[row, 8].Value = item.MsTitle;

                                row++;

                            
                            }

                            // Calculate balance


                         
                            worksheet.Cells[row, 1, row, 3].Merge = false;

                            // Format the totals row
                            var totalsRange = worksheet.Cells[row, 1, row, 1];
                            totalsRange.Style.Font.Bold = false;
                            totalsRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            //totalsRange.Style.Fill.BackgroundColor.SetColor(Color.LightYellow);

                            row++;

                            // Auto-fit column widths
                            worksheet.Cells.AutoFitColumns();

                            // Save the file
                            var stream = new MemoryStream(package.GetAsByteArray());
                            stream.Position = 0;

                            var fileName = $"Payrolls-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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

        #region "transactions_ReportPayroll"
        #region "transactions_load"


        [NonAction]
        public async Task<DDLViewModel> GetDDlReport(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;



            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);




            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<long>(branches.Select(s => new DDListItem<long> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //------------------------------------------------------------------
            var FinYear = await accServiceManager.AccFinancialYearService.GetAll(x => x.IsDeleted == false);
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), selectedValue: (int)(session.FinYear), hasDefault: true);
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = s.MonthId }), hasDefault: true);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //--------------------------------------------------------
            var alldeFacility = await accServiceManager.AccFacilityService.GetAll();
            var deFacility = alldeFacility.Data.Where(d => d.IsDeleted == false);
            var ddFacilityList = listHelper.GetFromList<long>(deFacility.Select(s => new DDListItem<long> { Name = lang == 1 ? s.FacilityName : s.FacilityName2 ?? s.FacilityName, Value = s.FacilityId }), selectedValue: (long)(session.FacilityId), defaultText: defaultText);
            ddlvm.AddList(nameof(ddFacilityList), ddFacilityList);
            //------------------------------------------

            var DDLWagesProtection = await listHelper.GetList(320, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLWagesProtection), DDLWagesProtection);
            //--------------------------------------------------------
            var allPayrollType = await hrServiceManager.HrPayrollTypeService.GetAll();
            var dePayrollType = allPayrollType.Data.Where(d => d.IsDeleted == false);
            var ddPayrollTypeList = listHelper.GetFromList<long>(dePayrollType.Select(s => new DDListItem<long> { Name = lang == 1 ? s.TypeName : s.TypeName2 ?? s.TypeName, Value = s.Id }), defaultText: defaultText);
            ddlvm.AddList(nameof(ddPayrollTypeList), ddPayrollTypeList);
            /////==============================
                var contractLocations = new List<SysDepartmentDto>();
            var contractLocationsDDl = listHelper.GetFromList<long>(contractLocations.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(contractLocationsDDl), contractLocationsDDl);
            //--------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }


        #endregion "transactions_load"

        public async Task<IActionResult> ReportPayroll(OPMPayrollDto filter)
        {
            var chk = await permission.HasPermission(2037, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OPMPayrollDto, OPMPayrollDVW>(filter, new List<OPMPayrollDVW>());
            await GetDDlReport();
            try
            {
                var res = await FilterPayroll(filter);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("ReportPayroll", model);
                }
                TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                return View("ReportPayroll", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("ReportPayroll", model);
            }
        }



        [NonAction]
        public async Task<IQueryable<OPMPayrollDVW>?> FilterPayroll(OPMPayrollDto filter)
        {
            try
            {
                var items = await opmServiceManager.OpmPayrollDService.GetAllVW(a => a.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return res;
                    }

                    if (filter.FinancelYear > 0)
                    {
                        var FinYear = await accServiceManager.AccFinancialYearService.GetOne(x => x.FinYear == filter.FinancelYear);
                        res = res.Where(r => r.FinancelYear > 0 && r.FinancelYear.Equals(FinYear.Data.FinYearGregorian));
                    }

                    if (!string.IsNullOrEmpty(filter.ContractCodeS))
                        res = res.Where(e => e.ContractCode != null && e.ContractCode.Equals(filter.ContractCodeS));

                    if (filter.LocationId > 0)
                        res = res.Where(e => e.LocationId != null && e.LocationId.Equals(filter.LocationId));

                    if (!string.IsNullOrEmpty(filter.MsMonth) && Convert.ToInt32(filter.MsMonth) > 0)
                    {
                        res = res.Where(r => !string.IsNullOrEmpty(r.MsMonth) && r.MsMonth.Contains(filter.MsMonth));
                    }
                    if (!string.IsNullOrEmpty(filter.EmpCode))
                    {
                        res = res.Where(s => s.EmpCode != null && s.EmpCode.Equals(filter.EmpCode));
                    }
                    if (!string.IsNullOrEmpty(filter.EmpName))
                    {
                        res = res.Where(s => s.EmpName != null && s.EmpName.Contains(filter.EmpName) || s.EmpName2 != null && s.EmpName.Contains(filter.EmpName));
                    }
                    if (filter.PayrollTypeId > 0)
                        res = res.Where(r => r.PayrollTypeId > 0 && r.PayrollTypeId.Equals(filter.PayrollTypeId));

                    if (filter.MsCode > 0)
                        res = res.Where(r => r.MsCode > 0 && r.MsCode.Equals(filter.MsCode));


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
        public async Task<IActionResult> PrintPayroll(OPMPayrollDto filter)
        {
            var chk = await permission.HasPermission(2037, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OPMPayrollDto, OPMPayrollDVW>(filter, new List<OPMPayrollDVW>());
            await GetDDlReport();
            try
            {//get facility data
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
                    var res = await FilterPayroll(filter);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                        return View("PrintPayroll", model);
                    }
                }
                else
                {
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");

                }

                return View("PrintPayroll", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("PrintPayroll", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExportExcelPayroll(OPMPayrollDto filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<OPMPayrollDto, OPMPayrollDVW>(filter, new List<OPMPayrollDVW>());
            int lang = session.Language;
            try
            {
                var res = await FilterPayroll(filter);
                switch (format)
                {
                    case ExportFormat.Excel:
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                            int row = 1; // Starting row for data

                            // Add title to the file
                            string title = localization.GetCoreResource("ReportPayrolls");
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {

                  localization.GetHrResource("EmpNo"),
                  localization.GetHrResource("EmpName"),
                  localization.GetPMResource("ContractNo"),
                        localization.GetHrResource("OvertimeHours"),
                        localization.GetHrResource("Overtime"),
                        localization.GetHrResource("BasicSalary"),
                      localization.GetHrResource("Attendance"),
                       localization.GetHrResource("Absences"),
                        localization.GetHrResource("AbsenceDeduction"),
                        localization.GetHrResource("DelayDeduction"),
                       localization.GetHrResource("Net"),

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

                            decimal? SumNet = 0;
                            decimal? SumDelay = 0;
                            decimal? SumAbsence = 0;
                            decimal? SumCntAbsence = 0;
                            decimal? SumCountDayWork = 0;
                            decimal? SumSalary = 0;
                            decimal? SumHOverTime = 0;
                            decimal? SumOverTime = 0;

                            // Loop through data and insert rows
                            foreach (var item in res)
                            {
                                worksheet.Cells[row, 1].Value = item.EmpCode;
                               
                                if (lang == 1)
                                {
                                    worksheet.Cells[row, 2].Value = item.EmpName;
                                }
                                else
                                {
                                    worksheet.Cells[row, 2].Value = item.EmpName2;
                                }

                                worksheet.Cells[row, 3].Value = item.ContractCode;
                               
                                    worksheet.Cells[row, 4].Value = item.HOverTime;
                                worksheet.Cells[row, 5].Value = item.OverTime;
                                worksheet.Cells[row, 6].Value = string.Format("{0:N2}", item.Salary);
                                worksheet.Cells[row, 7].Value = string.Format("{0:N2}", item.CountDayWork);
                                worksheet.Cells[row, 8].Value = string.Format("{0:N2}", item.CntAbsence);
                                worksheet.Cells[row, 9].Value = string.Format("{0:N2}", item.Absence);
                                worksheet.Cells[row, 10].Value = string.Format("{0:N2}", item.Delay);
                                worksheet.Cells[row, 11].Value = string.Format("{0:N2}", item.Net);
                                row++;

                                // Calculate totals
                             
                                SumNet += item.Net;
                                SumDelay += item.Delay;
                                SumAbsence += item.Absence;
                                SumCntAbsence += item.CntAbsence;
                                SumCountDayWork += item.CountDayWork;
                                SumSalary += item.Salary;
                                SumHOverTime += item.HOverTime;
                                SumOverTime += item.OverTime;
                            }

                            // Calculate balance


                            // Insert the totals row
                            worksheet.Cells[row, 3].Value = "Total";
                            worksheet.Cells[row, 4].Value = string.Format("{0:N2}", SumHOverTime);
                            worksheet.Cells[row, 5].Value = string.Format("{0:N2}", SumOverTime);
                            worksheet.Cells[row, 6].Value = string.Format("{0:N2}", SumSalary);
                            worksheet.Cells[row, 7].Value = string.Format("{0:N2}", SumCountDayWork);
                            worksheet.Cells[row, 8].Value = string.Format("{0:N2}", SumCntAbsence);
                            worksheet.Cells[row, 9].Value = string.Format("{0:N2}", SumAbsence);
                            worksheet.Cells[row, 10].Value = string.Format("{0:N2}", SumDelay);
                            worksheet.Cells[row, 11].Value = string.Format("{0:N2}", SumNet);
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

                            var fileName = $"Payroll-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
                            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            return File(stream, contentType, fileName);
                        }
                }

                return View("ReportPayroll", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("ReportPayroll", model);
            }
        }

        #endregion "transactions_Excel"


        #endregion "transactions_Report"



        #region ==================== Print One Contract Data ====================
        public async Task<ActionResult> PrintِAdd(string encId)
        {
            var chk = await permission.HasPermission(1989, PermissionType.Print);
            if (!chk)
                return View("AccessDenied");

            if (string.IsNullOrEmpty(encId))
            {
                return RedirectToAction("PayrollAdd");
            }
            long Id = EncryptionHelper.Decrypt<long>(encId);

            if (!(Id > 0))
            {
                TempData.AddErrorMessage("يرجى اضافة المسير أولا");
                return RedirectToAction("PayrollAdd");
            }

            PrintPayrollVM obj = new PrintPayrollVM();
            var contract = await opmServiceManager.OpmPayrollService.GetOne(c => c.MsId == Id && c.IsDeleted == false);
            if (contract.Succeeded && contract.Data != null)
            {
                //First Party Data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;
                    obj.FacilityName = facilityData.FacilityName;
                    obj.FacilityName2 = facilityData.FacilityName2 ?? facilityData.FacilityName;
                    obj.FacilityLogo = facilityData.LogoPrint;

                    obj.FacilityAddress = facilityData.RegionName + " - " + facilityData.DistrictName + " - " + facilityData.StreetName;
                    obj.FacilityMobile = facilityData.FacilityMobile;
                  
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                    return RedirectToAction("PayrollAdd");
                }

                //Contract Data
                

                var contractItems = await opmServiceManager.OpmPayrollDService.GetAllVW(c => c.MsId == Id && c.IsDeleted == false);
                if (contractItems.Succeeded)
                {

                    obj.Children2.AddRange(contractItems.Data);

                }
                else
                {
                    TempData.AddErrorMessage($"{contractItems.Status.message}");
                    return RedirectToAction("PayrollAdd");
                }
               

                return View(obj);
            }
            TempData.AddErrorMessage($"{contract.Status.message}");
            return RedirectToAction("PayrollAdd");
        }

        public async Task<ActionResult> PrintِEdit(string encId)
        {
            var chk = await permission.HasPermission(1989, PermissionType.Print);
            if (!chk)
                return View("AccessDenied");

            if (string.IsNullOrEmpty(encId))
            {
                return RedirectToAction("Index");
            }
            long Id = EncryptionHelper.Decrypt<long>(encId);

            if (!(Id > 0))
            {
                TempData.AddErrorMessage("يرجى اضافة المسير أولا");
                return RedirectToAction("Index");
            }

            PrintPayrollVM obj = new PrintPayrollVM();
            var contract = await opmServiceManager.OpmPayrollService.GetOne(c => c.MsId == Id && c.IsDeleted == false);
            if (contract.Succeeded && contract.Data != null)
            {
                //First Party Data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;
                    obj.FacilityName = facilityData.FacilityName;
                    obj.FacilityName2 = facilityData.FacilityName2 ?? facilityData.FacilityName;

                    obj.FacilityLogo=facilityData.LogoPrint;
                    obj.FacilityAddress = facilityData.RegionName + " - " + facilityData.DistrictName + " - " + facilityData.StreetName;
                    obj.FacilityMobile = facilityData.FacilityMobile;

                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                    return RedirectToAction("Edit", new { encId = encId });
                }

                //Contract Data


                var contractItems = await opmServiceManager.OpmPayrollDService.GetAllVW(c => c.MsId == Id && c.IsDeleted == false);
                if (contractItems.Succeeded)
                {

                    obj.Children2.AddRange(contractItems.Data);

                }
                else
                {
                    TempData.AddErrorMessage($"{contractItems.Status.message}");
                    return RedirectToAction("Edit", new { encId = encId });
                }


                return View(obj);
            }
            TempData.AddErrorMessage($"{contract.Status.message}");
            return RedirectToAction("Edit", new { encId = encId });
        }


        #endregion

    }
}
