using Castle.MicroKernel.Registration;
using Logix.Application.Common;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.ACC;
using Logix.Domain.HR;
using Logix.MVC.Areas.ACC.ViewModels;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Polly;
using System;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using Logix.Domain.OPM;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc.Rendering;
using Logix.Domain.Main;
using Logix.Application.DTOs.HR;
using Microsoft.IdentityModel.Tokens;
using ZXing.Common;
using NuGet.Packaging;
using Logix.Application.DTOs.ACC;
using Logix.Infrastructure.Resources;
using Castle.MicroKernel;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class OpmContractEmpController : Controller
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
        private readonly IExportService _exportService;

        public OpmContractEmpController(IOPMServiceManager opmServiceManager,
            IHrServiceManager hrServiceManager,
            IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            ISessionHelper session,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISysConfigurationHelper configurationHelper,
            IAccServiceManager accServiceManager,
            IExportService exportService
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
            this._exportService = exportService;
        }


        #region =============== Basic action(index, Add, delete) =============
        [NonAction]
        public async Task<IQueryable<OpmContarctEmpVw>?> Filter(OpmContarctEmpVw filter)
        {
            try
            {
                var items = await opmServiceManager.OpmContarctEmpService.GetAllVW(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.DistinctBy(e => e.EmpId).AsQueryable();

                    if (!string.IsNullOrEmpty(filter.EmpCode))
                        res = res.Where(e => e.EmpCode != null && e.EmpCode == filter.EmpCode);


                    if (!string.IsNullOrEmpty(filter.ContractCode))
                        res = res.Where(e => e.ContractCode != null && e.ContractCode.Equals(filter.ContractCode));

                    if (filter.SysDepLocationId > 0)
                        res = res.Where(e => e.SysDepLocationId != null && e.SysDepLocationId.Equals(filter.SysDepLocationId));

                    if (filter.JobCatagoriesId > 0)
                        res = res.Where(e => e.JobCatagoriesId != null && e.JobCatagoriesId.Equals(filter.JobCatagoriesId));

                    if (filter.NationalityId > 0)
                        res = res.Where(e => e.NationalityId != null && e.NationalityId.Equals(filter.NationalityId));

                    if (!string.IsNullOrEmpty(filter.DateJoin))
                        res = res.Where(e => e.DateJoin != null && (DateTime.ParseExact(e.DateJoin, "yyyy/MM/dd", CultureInfo.InvariantCulture)).Equals((DateTime.ParseExact(filter.DateJoin, "yyyy/MM/dd", CultureInfo.InvariantCulture))));

                    if (!string.IsNullOrEmpty(filter.Date1))
                        res = res.Where(e => e.Date1 != null && (DateTime.ParseExact(e.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture)).Equals((DateTime.ParseExact(filter.Date1, "yyyy/MM/dd", CultureInfo.InvariantCulture))));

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
        public async Task<IEnumerable<OpmContarctAssignVM>?> AssignmentsFilter(OpmContarctAssignVM filter)
        {
            try
            { 
             var items = await opmServiceManager.OpmContarctAssignService.GetAllVW(x => x.IsDeleted == false);
            if (items.Succeeded)
            {
                var res = items.Data;
                if (filter.ContractId != 0)
                    res = res.Where(e => e.ContractId == filter.ContractId);
                if (!string.IsNullOrEmpty(filter.AssignDate))
                    res = res.Where(e => e.AssignDate == filter.AssignDate);
                if (!string.IsNullOrEmpty(filter.Code))
                    res = res.Where(e => e.Code == filter.Code);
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
        public async Task<IActionResult> Index(OpmContarctEmpVw filter)
        {
            var model = new SearchVM<OpmContarctEmpVw, OpmContarctEmpVw>(filter, new List<OpmContarctEmpVw>());
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Show);
                if (!chk)
                    return View("AccessDenied");

                await GetDDlSelected(filter, true, "all");
                //await GetDDl(true, "all");

                var res = await Filter(filter);
                if (res != null)
                {
                    model.ListModel = res.ToList();
                    if (!model.ListModel.Any())
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Index", model);
                }
                return View("Index", model);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View("Index", model);
            }
        }
        public async Task<IActionResult> Assignments(OpmContarctAssignVM filter)
        {
            var model = new SearchVM<OpmContarctAssignVM, OpmContarctAssignVM>(filter, new List<OpmContarctAssignVM>());
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Show);
                if (!chk)
                    return View("AccessDenied");

                //await GetDDlSelected(filter, true, "all");
                //await GetDDl(true, "all");

                var res = await opmServiceManager.OpmContarctAssignService.GetAllVW(filter);
                if (res.Succeeded)
                {
                    model.ListModel = res.Data;
                    if (!model.ListModel.Any())
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Assignments", model);
                }
                return View("Assignments", model);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View("Assignments", model);
            }
        }
        public async Task<IActionResult> AssignmentDetail(string AssignId)
        {
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Show);
                if (!chk)
                    return View("AccessDenied");
                long mainId = EncryptionHelper.Decrypt<long>(AssignId);
                var AssignmentVM= await opmServiceManager.OpmContarctAssignService.getAssignmentWithEmployees(mainId);
                if (AssignmentVM.Succeeded)
                { var emplos = await opmServiceManager.OpmContarctEmpService.GetAllVW(e => e.IsDeleted == false&&e.ContarctAssignId== AssignmentVM.Data.Assignment.Id);
                    AssignmentVM.Data.Employees.AddRange(emplos.Data);
                    return View(AssignmentVM.Data);
                }
            }
            catch (Exception ex)
            {

                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction(nameof(Assignments));
            }
            return View();
        }

        public async Task<ActionResult> DeleteAssignment(long Id = 0)
        {
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Delete);
                if (!chk)
                    return View("AccessDenied");
                if (Id == 0)
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                    return RedirectToAction(nameof(Assignments));
                }

                var delete = await opmServiceManager.OpmContarctAssignService.Remove(Id);
                if (delete.Succeeded)
                    TempData.AddSuccessMessage("success");
                else
                    TempData.AddErrorMessage($"{delete.Status.message}");
                return RedirectToAction("Assignments");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Assignments");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var chk = await permission.HasPermission(2030, PermissionType.Add);
            if (!chk)
                return View("AccessDenied");
            session.AddData<string>("itemsJobCategories", "");
            session.AddData<string>("itemsNationalities", "");
            //await GetDDl(0, true, "all");
            await GetDDlWithDefault(new OpmContractEmpDto(), true, "all");
            var emp = new List<InvestEmployeeDto>();
            session.AddData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee, emp);
            return View(new OpmContarctEmpVm());
        }

        [HttpPost]
        public async Task<IActionResult> Add(OpmContarctEmpVm obj)
        {
            try
            {
                long contractId = obj.OpmContractDto.Id;
                //await GetDDl(contractId, hasDefault: true, defaultText: "choose");
                await GetDDlWithDefault(obj.OpmContractEmpDto, hasDefault: true, defaultText: "choose");

                //var employees = obj.EmpRes;
                var employees = session.GetData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee);

                if (employees == null || !(employees.Count > 0))
                {
                    TempData.AddErrorMessage("لم يتم اختيار أي موظف");
                    obj.EmpRes = new List<InvestEmployeeDto>();

                    return View(obj);
                }
                List<OpmContractEmpDto> entities = new List<OpmContractEmpDto>();
                foreach (var item in employees)
                {
                    if (item.IsSelected == false)
                        continue;
                    var contractEmp = new OpmContractEmpDto()
                    {
                        DateofAssign = obj.OpmContractEmpDto.DateJoin,
                        ContractId = contractId,
                        EmpId = Convert.ToInt64(item.Id),
                        LocationId = obj.OpmContractEmpDto.LocationId,
                        Notes = obj.OpmContractEmpDto.Notes,
                        DateJoin = obj.OpmContractEmpDto.DateJoin,
                        Date1 = obj.OpmContractEmpDto.Date1,
                        ItemsId = obj.OpmContractEmpDto.ItemsId,
                        JobCatagoriesId = item.JobCatagoriesId,
                        NationalityId = item.NationalityId,
                    };
                    entities.Add(contractEmp);
                }

                //EmpCount
                int empCount = entities.Count();

                if (!(empCount > 0))
                {
                    TempData.AddErrorMessage("لم يتم تحديد أي موظف");
                    return View(obj);
                }

                //get items and locations
                var getItem = await opmServiceManager.OpmContractItemService.GetOne(i => i.Id == obj.OpmContractEmpDto.ItemsId && i.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var itemQty = getItem.Data.Qty;

                    var getLocation = await opmServiceManager.OpmContractLocationService.GetOne(l => l.Id == obj.OpmContractEmpDto.LocationId && l.IsDeleted == false);
                    if (getLocation.Succeeded)
                    {
                        var locationQty = getLocation.Data.Qty;

                        //get employee by item id
                        var getEmpbyItem = await opmServiceManager.OpmContarctEmpService.GetAll(e => e.Id, e => e.ItemsId == obj.OpmContractEmpDto.ItemsId && e.IsDeleted == false);
                        if (getEmpbyItem.Succeeded)
                        {
                            var itemAlreadyHas = getEmpbyItem.Data.Count();
                            //get employee by location id
                            var getEmpbyLocation = await opmServiceManager.OpmContarctEmpService.GetAll(e => e.Id, e => e.LocationId == obj.OpmContractEmpDto.LocationId && e.IsDeleted == false);
                            if (getEmpbyLocation.Succeeded)
                            {
                                var locationAlreadyHas = getEmpbyLocation.Data.Count();

                                var empAvailableInItem = itemQty - itemAlreadyHas;
                                bool chkAvailableInItem = true;
                                bool chkAvailableEmpInLocation = true;
                                if (empCount > empAvailableInItem)
                                {
                                    chkAvailableInItem = false;
                                    //TempData.AddErrorMessage($"الموظفين الممكن اسنادهم إلى هذا البند عددهم {Convert.ToInt32(empAvailableInItem)}");
                                    //return View(obj);
                                }

                                var empAvailableInLocation = locationQty - locationAlreadyHas;
                                if (empCount > empAvailableInLocation)
                                {
                                    chkAvailableEmpInLocation = false;
                                    //TempData.AddErrorMessage($"الموظفين الممكن اسنادهم إلى هذا الموقع عددهم {Convert.ToInt32(empAvailableInLocation)}");
                                    //return View(obj);
                                }
                               
                                //chk job
                                bool chkJob = true;
                                foreach (var emp in entities)
                                {
                                    if (emp.JobCatagoriesId != getItem.Data.JobCatagoriesId)
                                        chkJob = false;
                                }
                                if (!chkJob)
                                {
                                    TempData.AddErrorMessage("يجب أن يكون جميع الموظفين بنفس المسمى الوظيفي للبند");
                                    return View(obj);
                                }

                                //chk Nationality
                                bool chknationality = true;
                                foreach (var emp in entities)
                                {
                                    if (emp.NationalityId != getItem.Data.NationalityId)
                                        chknationality = false;
                                }
                                //if (!chknationality)
                                //{
                                //    TempData.AddErrorMessage("يجب أن يكون جميع الموظفين من نفس الجنسية حسب البند");
                                //    return View(obj);
                                //}

                                //final assign
                                string massage = "تمت العملية بنجاح";
                                var add = await opmServiceManager.OpmContarctAssignService.Add(entities);
                                if (add.Succeeded)
                                {
                                    if (chknationality && chkAvailableInItem && chkAvailableEmpInLocation)
                                        TempData.AddSuccessMessage("success");
                                    else
                                    {
                                        if (!chknationality)
                                            massage += Environment.NewLine + "تم اسناد موظفين بجنسية مختلفة عما في البند";

                                        if (!chkAvailableInItem)
                                            massage += Environment.NewLine + "تم اسناد موظفين بعدد أكبر من عددهم في البند";

                                        if (!chkAvailableEmpInLocation)
                                            massage += Environment.NewLine + "تم اسناد موظفين بعدد أكبر من عددهم في الموقع";
                                    }
                                    obj.OpmContractEmpDto=add.Data.First();
                                    obj.OpmContractDto.Id = contractId;
                                    var assi= await opmServiceManager.OpmContarctAssignService.GetById(obj.OpmContractEmpDto.ContarctAssignId??0);
                                    obj.OpmContarctAssignDto.Code = assi.Data.Code;

                                    TempData.AddSuccessMessage(massage);
                                    var emp = new List<InvestEmployeeDto>();
                                    session.AddData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee, emp);
                                    return View(obj);
                                }
                                else
                                {
                                    TempData.AddErrorMessage($"{add.Status.message}");
                                   
                                    return View(obj);
                                }

                            }
                            else
                            {
                                TempData.AddErrorMessage("حدث خطأ أثناء جلب الموظفين المسندين سابقا إلى الموقع من أجل التحقق من الكمية");
                                return View(obj);
                            }
                        }
                        else
                        {
                            TempData.AddErrorMessage("حدث خطأ أثناء جلب الموظفين المسندين سابقا للبند من أجل التحقق من الكمية");
                            return View(obj);
                        }
                    }
                    else
                    {
                        TempData.AddErrorMessage("حدث خطأ أثناء جلب المواقع من أجل التحقق من الكمية");
                        return View(obj);
                    }
                }
                else
                {
                    TempData.AddErrorMessage("حدث خطأ أثناء جلب البنود من أجل التحقق من الكمية");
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
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Delete);
                if (!chk)
                    return View("AccessDenied");
                if (Id == 0)
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                    return RedirectToAction(nameof(Index));
                }

                var delete = await opmServiceManager.OpmContarctEmpService.Remove(Id);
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

        #region =================== Ajax Function ============================
        //for partial view
        [HttpPost]
        public async Task<IActionResult> AddEmp(InvestEmployeeDto obj)
        {
            try
            {
                var emp = new List<InvestEmployeeDto>();
                session.AddData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee, emp);
                await GetDDlForPartial(obj);
                var allCategories = session.GetData<string>("itemsJobCategories");
                var allnationalities = session.GetData<string>("itemsNationalities");

                if (string.IsNullOrEmpty(allCategories))
                {
                    TempData["EmpError"] = "يرجى تحديد العقد أولا";
                    var vm = new OpmContarctEmpVm() { SearchDto = obj };
                    return PartialView("_AddEmployees");
                }
                var categoriesIdArr = allCategories.Split(',');
                var naionalitisIdArr = allnationalities.Split(',');


                //var employees = await mainServiceManager.InvestEmployeeService.GetAll(e => e.IsDeleted == false && e.StatusId == 1 && categoriesIdArr.Contains(e.JobCatagoriesId.ToString()) && naionalitisIdArr.Contains(e.NationalityId.ToString()));
                var employees = await mainServiceManager.InvestEmployeeService.GetAll(e => e.IsDeleted == false && e.StatusId == 1 && categoriesIdArr.Contains(e.JobCatagoriesId.ToString()));
                if (employees.Succeeded)
                {
                    var res = employees.Data.AsQueryable();
                    if (obj.BranchId > 0)
                        res = res.Where(r => r.BranchId > 0 && r.BranchId.Equals(obj.BranchId));

                    if (obj.DeptId > 0)
                        res = res.Where(r => r.DeptId > 0 && r.DeptId.Equals(obj.DeptId));

                    if (obj.Location > 0)
                        res = res.Where(r => r.Location > 0 && r.Location.Equals(obj.Location));

                    if (obj.JobCatagoriesId > 0)
                        res = res.Where(r => r.JobCatagoriesId > 0 && r.JobCatagoriesId.Equals(obj.JobCatagoriesId));

                    if (obj.NationalityId > 0)
                        res = res.Where(r => r.NationalityId > 0 && r.NationalityId.Equals(obj.NationalityId));

                    if (!string.IsNullOrEmpty(obj.EmpId))
                        res = res.Where(r => r.EmpId != null && r.EmpId.Equals(obj.EmpId));

                    //استبعاد الموظفين المرتبطين بأي عقد
                    var results = res.ToList();
                    List<InvestEmployeeDto> empRes = new List<InvestEmployeeDto>();
                    foreach (var item in results)
                    {
                        var chk = await opmServiceManager.OpmContarctEmpService.GetOne(e => e.EmpId == item.Id && e.IsDeleted == false);
                        if (chk.Data == null)
                            empRes.Add(item);
                    }
                    long IncreasId = 1;

                    foreach (var item in empRes)
                    {
                        var getVw = await hrServiceManager.HrEmployeeService.GetOneVW(e => e.Id == item.Id);
                        if (getVw.Succeeded && getVw.Data != null)
                        {
                            item.IncreasId = IncreasId;

                            item.BraName = getVw.Data.BraName;
                            item.DepName = getVw.Data.DepName;
                            item.LocName = getVw.Data.LocationName;
                            item.CatName = getVw.Data.CatName;
                            item.NationalityName = getVw.Data.NationalityName;
                        }
                        IncreasId += 1;
                    }

                    OpmContarctEmpVm retObj = new()
                    {
                        SearchDto = obj,
                        EmpRes = empRes
                    };

                    //if (!(retObj.EmpRes.Count() > 0))
                    //    TempData["NoEmpRes"] = localization.GetResource1("NosearchResult");
                    session.AddData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee, empRes);

                    return PartialView("_AddEmployees");
                }

                TempData["EmpError"] = $"{employees.Status.message}";
                return PartialView("_AddEmployees");
            }
            catch (Exception ex)
            {
                TempData["EmpError"] = $"Exp: {ex.Message}";
                return PartialView("_AddEmployees");
            }
        }

        public async Task<IActionResult> GetLocationsInFilter(string contractCode)
        {
            var locations = new SelectList(new List<DDListItem<OPMContractLocationVW>>());
            if (string.IsNullOrEmpty(contractCode) || contractCode == "0")
            {
                return Json(new { locations });
            }
            else
            {
                var contract = await opmServiceManager.OpmContractService.GetOne(c => c.Code == contractCode && c.IsDeleted == false);
                if (contract.Succeeded && contract.Data != null)
                {
                    var locationsId = await opmServiceManager.OpmContractLocationService.GetAll(l => l.LocationId, l => l.ContractId == contract.Data.Id && l.IsDeleted == false);
                    if (locationsId.Succeeded)
                    {
                        string contractLocIds = "";
                        foreach (var locationId in locationsId.Data)
                        {
                            if (!string.IsNullOrEmpty(contractLocIds))
                                contractLocIds += "," + locationId.ToString();
                            else
                                contractLocIds += locationId.ToString();
                        }

                        var contractLocIdsArr = contractLocIds.Split(',');

                        var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
                        var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1 && contractLocIdsArr.Contains(d.Id.ToString())) ?? new List<SysDepartmentDto>();
                        locations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: true, defaultText: "all");
                        return Json(new { locations });
                    }
                }
                return Json(new { locations });
            }
        }

        public async Task<IActionResult> FillContractData(string contractCode)
        {
            try
            {
                //await GetDDl(0, false);
                if (string.IsNullOrEmpty(contractCode))
                {
                    return Ok(new OpmContractDto());
                }

                //SetErrors();
                var contract = await opmServiceManager.OpmContractService.GetOneVW(c => c.Code == contractCode && c.IsDeleted == false);
                if (contract.Succeeded && contract.Data != null)
                {
                    await GetDDl(contract.Data.Id, hasDefault: true, defaultText: "choose");

                    var count = await opmServiceManager.OpmContractItemService.GetAll(i => i.Qty, i => i.ContractId == contract.Data.Id && i.IsDeleted == false);
                    if (count.Succeeded)
                    {
                        //int employeeCount = 0;
                        //foreach (var item in count.Data)
                        //{
                        //    employeeCount += Convert.ToInt32(item);
                        //}

                        ////get all employees that already in contract
                        //var allEmps = await opmServiceManager.OpmContarctEmpService.GetAll(e => e.ContractId == contract.Data.Id && e.IsDeleted == false);
                        //int empCountInContract = 0;
                        //if (allEmps.Succeeded)
                        //{
                        //    foreach (var item in allEmps.Data)
                        //    {
                        //        ++empCountInContract;
                        //    }
                        //}

                        //save items categories id in session
                        var jobIds = await opmServiceManager.OpmContractItemService.GetAll(i => i.JobCatagoriesId, i => i.ContractId == contract.Data.Id && i.IsDeleted == false);
                        if (jobIds.Succeeded)
                        {
                            string jobCategoriesId = "";
                            foreach (var jobId in jobIds.Data)
                            {
                                if (jobId > 0)
                                {
                                    if (!string.IsNullOrEmpty(jobCategoriesId))
                                        jobCategoriesId += "," + jobId.ToString();
                                    else
                                        jobCategoriesId += jobId.ToString();
                                }
                            }

                            session.AddData<string>("itemsJobCategories", jobCategoriesId);
                        }

                        //save items categories id in session
                        var nationaityIds = await opmServiceManager.OpmContractItemService.GetAll(i => i.NationalityId, i => i.ContractId == contract.Data.Id && i.IsDeleted == false);
                        if (nationaityIds.Succeeded)
                        {
                            string natnalitiesId = "";
                            foreach (var nationalityId in nationaityIds.Data)
                            {
                                if (nationalityId > 0)
                                {
                                    if (!string.IsNullOrEmpty(natnalitiesId))
                                        natnalitiesId += "," + nationalityId.ToString();
                                    else
                                        natnalitiesId += nationalityId.ToString();
                                }
                            }

                            session.AddData<string>("itemsNationalities", natnalitiesId);
                        }

                        var obj = new OpmContractDto
                        {
                            Id = contract.Data.Id,
                            Code = contract.Data.Code,
                            Name = contract.Data.Name,
                            CustomerId = contract.Data.CustomerId ?? contract.Data.SupplierId,
                            CustomerCode = contract.Data.CustomerCode ?? contract.Data.SupplierCode,
                            CustomerName = contract.Data.CustomerName ?? contract.Data.SupplierName,
                            //SupplierId = contract.Data.SupplierId,
                            //SupplierCode = contract.Data.SupplierCode,
                            //SupplierName = contract.Data.SupplierName,
                            TransTypeId = contract.Data.TransTypeId,
                            //EmpCount = empCountInContract + " من أصل " + employeeCount
                        };

                        return Ok(obj);
                    }
                    else
                    {
                        return BadRequest();
                    }
                }
                else
                {
                    return Ok(new OpmContractDto());
                }
            }
            catch
            {
                return BadRequest();
            }
        }

        public async Task<IActionResult> GetEmpCount(string contractCode)
        {
            try
            {
                string empCount = "";

                if (string.IsNullOrEmpty(contractCode))
                {
                    return Ok("");
                }
                var contract = await opmServiceManager.OpmContractService.GetOneVW(c => c.Code == contractCode && c.IsDeleted == false);
                if (contract.Succeeded && contract.Data != null)
                {
                    var count = await opmServiceManager.OpmContractItemService.GetAll(i => i.Qty, i => i.ContractId == contract.Data.Id && i.IsDeleted == false);
                    if (count.Succeeded)
                    {
                        int employeeCount = 0;
                        foreach (var item in count.Data)
                        {
                            employeeCount += Convert.ToInt32(item);
                        }

                        //get all employees that already in contract
                        var allEmps = await opmServiceManager.OpmContarctEmpService.GetAll(e => e.ContractId == contract.Data.Id && e.IsDeleted == false);
                        int empCountInContract = 0;
                        if (allEmps.Succeeded)
                        {
                            foreach (var item in allEmps.Data)
                            {
                                ++empCountInContract;
                            }
                            empCount = empCountInContract + " من أصل " + employeeCount;
                            return Ok(empCount);
                        }
                    }
                }

                return Ok("");
            }
            catch
            {
                return Ok("");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetItemsDdl(string contractId)
        {
            if (contractId == "0")
            {
                var items = new SelectList(new List<DDListItem<OpmContractItemsVw>>());
                return Json(new { items });
            }
            else
            {
                var allitems = await opmServiceManager.OpmContractItemService.GetAllVW();
                var Deitems = allitems.Data.Where(d => d.IsDeleted == false && d.ContractId.ToString() == contractId);
                var items = listHelper.GetFromList<int>(Deitems.Select(s => new DDListItem<int> { Name = (session.Language == 1) ? s.JobCateName + " " + s.NationalityName + " العدد : " + Convert.ToInt32(s.Qty) : s.JobCateName2 + " " + s.NationalityName2 + " العدد : " + Convert.ToInt32(s.Qty), Value = (int)s.Id }), hasDefault: true, defaultText: "choose");
                return Json(new { items });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLocationsDdl(string contractId)
        {
            if (contractId == "0")
            {
                var locations = new SelectList(new List<DDListItem<OPMContractLocationVW>>());
                return Json(new { locations });
            }
            else
            {
                var allLocations = await opmServiceManager.OpmContractLocationService.GetAllVW();
                var LocationsData = allLocations.Data.Where(d => d.IsDeleted == false && d.ContractId.ToString() == contractId);
                var locations = listHelper.GetFromList<long>(LocationsData.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.LocationName : s.LocationName2 ?? s.LocationName, Value = s.Id }), hasDefault: true, defaultText: "choose");

                return Json(new { locations });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBranchLocationDdl(int BranchId)
        {
            if (BranchId==0)
            {
                var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1 && d.IsResidence == true);

                var locations = listHelper.GetFromList<long>(allDepts.Data.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: true, defaultText: "all");

                return Json(new { locations });
            }
            else
            {

                var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 2 && d.BranchId == BranchId && d.IsDeleted == false && d.StatusId == 1 && d.IsResidence == true);

                var locations = listHelper.GetFromList<long>(allDepts.Data.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: true, defaultText:"all");

                return Json(new { locations });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetJobCatDdl()
        {
            string itemsJobCat = session.GetData<string>("itemsJobCategories");
            var JobCatArr = itemsJobCat.Split(',');
            var allJobCat = await mainServiceManager.SysLookupDataService.GetAll(j => j.CatagoriesId == 5 && j.Isdel == false && JobCatArr.Contains(j.Code.ToString()));
            var jobs = listHelper.GetFromList<long>(allJobCat.Data.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.Name : s.Name2 ?? s.Name, Value = s.Code ?? 0 }), hasDefault: true, defaultText: "all");

            return Json(new { jobs });
        }

        [HttpGet]
        public async Task<IActionResult> GetNationalityDdl()
        {
            string itemsNation = session.GetData<string>("itemsNationalities");
            var NationalityArr = itemsNation.Split(',');
            var allNation = await mainServiceManager.SysLookupDataService.GetAll(n => n.CatagoriesId == 40 && n.Isdel == false && NationalityArr.Contains(n.Code.ToString()));
            var nationalities = listHelper.GetFromList<long>(allNation.Data.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.Name : s.Name2 ?? s.Name, Value = s.Code ?? 0 }), hasDefault: true, defaultText: "all");

            return Json(new { nationalities });
        }

        #endregion

        #region =================== Get DDL Use in Add =======================

        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(OpmContractEmpDto filter, bool hasDefault = true, string defaultText = "all")
        {
            if (filter == null)
            {
                return await GetDDL(true, "choose");
            }

            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLNationaliy = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLNationaliy), DDLNationaliy);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            //var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            //var ddLocationsList = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            //ddlvm.AddList(nameof(ddLocationsList), ddLocationsList);


            var deptLocations = new List<SysDepartmentDto>();
            var ddLocationsList = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddLocationsList), ddLocationsList);
            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            //
            var allLocations = await opmServiceManager.OpmContractLocationService.GetAllVW();
            var LocationsData = allLocations.Data.Where(d => d.IsDeleted == false && d.ContractId == filter.ContractId);
            var contractLocationsDDl = listHelper.GetFromList<int>(LocationsData.Select(s => new DDListItem<int> { Name = (session.Language == 1) ? s.LocationName : s.LocationName2 ?? s.LocationName, Value = Convert.ToInt32(s.Id) }), hasDefault: true, defaultText: "choose", selectedValue: filter.LocationId ?? 0);
            ddlvm.AddList(nameof(contractLocationsDDl), contractLocationsDDl);

            var allitems = await opmServiceManager.OpmContractItemService.GetAllVW();
            var Deitems = allitems.Data.Where(d => d.IsDeleted == false && d.ContractId == filter.ContractId);
            var contractItemsDDl = listHelper.GetFromList<long>(Deitems.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.JobCateName + " " + s.NationalityName + " العدد : " + Convert.ToInt32(s.Qty) : s.JobCateName2 + " " + s.NationalityName2 + " العدد : " + Convert.ToInt32(s.Qty), Value = (int)s.Id }), hasDefault: true, defaultText: "choose", selectedValue: filter.ItemsId ?? 0);
            ddlvm.AddList(nameof(contractItemsDDl), contractItemsDDl);

            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDL(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLNationaliy = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLNationaliy), DDLNationaliy);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            //var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            //var ddLocationsList = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            //ddlvm.AddList(nameof(ddLocationsList), ddLocationsList);

            var deptLocations = new List<SysDepartmentDto>();
            var ddLocationsList = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddLocationsList), ddLocationsList);
            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);

            //
            var contractLocations = new List<OPMContractLocationVW>();
            var contractLocationsDDl = listHelper.GetFromList<long>(contractLocations.Select(s => new DDListItem<long> { Name = s.LocationName, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(contractLocationsDDl), contractLocationsDDl);

            var contractItems = new List<OpmContractItemsVw>();
            var contractItemsDDl = listHelper.GetFromList<long>(contractItems.Select(s => new DDListItem<long> { Name = s.JobCateName, Value = s.Id ?? 0 }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(contractItemsDDl), contractItemsDDl);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        #endregion

        #region =================== Export Excel =============================
        [HttpPost]
        public async Task<IActionResult> ExportExcel(OpmContarctEmpVw filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<OpmContarctEmpVw, OpmContarctEmpVw>(filter, new List<OpmContarctEmpVw>());
            try
            {
                await GetDDlSelected(filter, true, "all");
                var chk = await permission.HasPermission(1991, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");
                var res = await Filter(filter);
                if (res != null && res.Count() > 0)
                {

                    switch (format)
                    {
                        case ExportFormat.Excel:
                            return File(
                                await _exportService.ExportToExcel<OpmContarctEmpVw>(res.ToList()),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                $"Contract Employees-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx");

                        case ExportFormat.Csv:
                            return File(await _exportService.ExportToCsv<OpmContarctEmpVw>(res.ToList()),
                                "application/csv",
                                "data.csv");

                        case ExportFormat.Html:
                            return File(await _exportService.ExportToHtml<OpmContarctEmpVw>(res.ToList()),
                                "application/csv",
                                "data.html");

                        case ExportFormat.Json:
                            return File(await _exportService.ExportToJson<OpmContarctEmpVw>(res.ToList()),
                                "application/json",
                                "data.json");

                        case ExportFormat.Xml:
                            return File(await _exportService.ExportToXml<OpmContarctEmpVw>(res.ToList()),
                                "application/xml",
                                "data.xml");

                        case ExportFormat.Yaml:
                            return File(await _exportService.ExportToYaml<OpmContarctEmpVw>(res.ToList()),
                                "application/yaml",
                                "data.yaml");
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
        public async Task<IActionResult> ExportExcelAssign(OpmContarctAssignVM filter, string format = ExportFormat.Excel)
        {
            var model = new SearchVM<OpmContarctAssignVM, OpmContarctAssignVM>(filter, new List<OpmContarctAssignVM>());
            try
            {
                //await GetDDlSelected(filter, true, "all");
                var chk = await permission.HasPermission(1991, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");
                var res = await opmServiceManager.OpmContarctAssignService.GetAllVW(filter);
                if (res.Succeeded)
                {
                    //format=ExportFormat.Excel;
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            return File(
                                await _exportService.ExportToExcel<OpmContarctAssignVM>(res.Data.ToList()),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                $"Contract Assignments-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx");

                        case ExportFormat.Csv:
                            return File(await _exportService.ExportToCsv<OpmContarctAssignVM>(res.Data.ToList()),
                                "application/csv",
                                "data.csv");

                        case ExportFormat.Html:
                            return File(await _exportService.ExportToHtml<OpmContarctAssignVM>(res.Data.ToList()),
                                "application/csv",
                                "data.html");

                        case ExportFormat.Json:
                            return File(await _exportService.ExportToJson<OpmContarctAssignVM>(res.Data.ToList()),
                                "application/json",
                                "data.json");

                        case ExportFormat.Xml:
                            return File(await _exportService.ExportToXml<OpmContarctAssignVM>(res.Data.ToList()),
                                "application/xml",
                                "data.xml");

                        case ExportFormat.Yaml:
                            return File(await _exportService.ExportToYaml<OpmContarctAssignVM>(res.Data.ToList()),
                                "application/yaml",
                                "data.yaml");
                    }

                    model.ListModel = res.Data;
                    return View("Assignments", model);
                }

                return View("Assignments", model);
            }
            catch (Exception exp)
            {
                TempData["error"] = $"EXP: {exp.Message}";
                return View("InAssignmentsdex", model);
            }
        }
        #endregion

        #region =================== Get DDL ==================================
        [NonAction]
        public async Task<DDLViewModel> GetDDl(long Id = 0, bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLNationaliy = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLNationaliy), DDLNationaliy);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddLocationsList = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddLocationsList), ddLocationsList);
            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //------------------------------------------------------------------
            var FinYear = await accServiceManager.AccFinancialYearService.GetAll();
            var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), hasDefault: false);
            ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
            //--------------------------------------------------------------------
            var Month = await hrServiceManager.InvestMonthService.GetAll();
            var DrpMonth = listHelper.GetFromList<long>(Month.Data.Select(s => new DDListItem<long> { Name = s.MonthName.ToString(), Value = int.Parse(s.MonthCode) }), hasDefault: false);
            ddlvm.AddList(nameof(DrpMonth), DrpMonth);
            //-------------------------------
            var allitems = await opmServiceManager.OpmContractItemService.GetAllVW();
            var Deitems = allitems.Data.Where(d => d.IsDeleted == false && d.ContractId == Id);
            var DDLitems = listHelper.GetFromList<int>(Deitems.Select(s => new DDListItem<int> { Name = (session.Language == 1) ? s.JobCateName + " " + s.NationalityName + " العدد : " + Convert.ToInt32(s.Qty) : s.JobCateName2 + " " + s.NationalityName2 + " العدد : " + Convert.ToInt32(s.Qty), Value = (int)s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLitems), DDLitems);
            //---------------------------------------------------
            var allLocations = await opmServiceManager.OpmContractLocationService.GetAllVW();
            var Locations = allLocations.Data.Where(d => d.IsDeleted == false && d.ContractId == Id);
            var DDLLocations = listHelper.GetFromList<int>(Locations.Select(s => new DDListItem<int> { Name = (session.Language == 1) ? s.LocationName : s.LocationName2 ?? s.LocationName, Value = s.LocationId ?? 0 }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var contractLocations = new List<SysDepartmentDto>();
            var contractLocationsDDl = listHelper.GetFromList<long>(contractLocations.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(contractLocationsDDl), contractLocationsDDl);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlSelected(OpmContarctEmpVw filter, bool hasDefault = true, string defaultText = "all")
        {
            if (filter == null)
            {
                return await GetDDl(0, hasDefault, defaultText);
            }
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.JobCatagoriesId ?? 0); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);


            var DDLNationaliy = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.NationalityId ?? 0);
            ddlvm.AddList(nameof(DDLNationaliy), DDLNationaliy);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.SysDepLocationId ?? 0);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.DeptId ?? 0);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.BranchId ?? 0);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            if (!string.IsNullOrEmpty(filter.ContractCode))
            {
                var contract = await opmServiceManager.OpmContractService.GetOne(c => c.Code == filter.ContractCode && c.IsDeleted == false);
                if (contract.Succeeded && contract.Data != null)
                {
                    var locationsId = await opmServiceManager.OpmContractLocationService.GetAll(l => l.LocationId, l => l.ContractId == contract.Data.Id && l.IsDeleted == false);
                    if (locationsId.Succeeded)
                    {
                        string contractLocIds = "";
                        foreach (var locationId in locationsId.Data)
                        {
                            if (!string.IsNullOrEmpty(contractLocIds))
                                contractLocIds += "," + locationId.ToString();
                            else
                                contractLocIds += locationId.ToString();
                        }

                        var contractLocIdsArr = contractLocIds.Split(',');

                        var contractLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1 && contractLocIdsArr.Contains(d.Id.ToString())) ?? new List<SysDepartmentDto>();
                        var contractLocationsDDl = listHelper.GetFromList<long>(contractLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), selectedValue: Convert.ToInt64(filter.SysDepLocationId), hasDefault: true, defaultText: "all");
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
        public async Task<DDLViewModel> GetDDlForPartial(InvestEmployeeDto filter, bool hasDefault = true, string defaultText = "all")
        {
            if (filter == null)
            {
                return await GetDDl(0, hasDefault, defaultText);
            }
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.JobCatagoriesId ?? 0); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);


            var DDLNationaliy = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLNationaliy), DDLNationaliy);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddLocationsList = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.Location ?? 0);
            ddlvm.AddList(nameof(ddLocationsList), ddLocationsList);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.DeptId ?? 0);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            //------------------------------------------------------

            var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            var branches = allBranches.Data.Where(d => d.Isdel == false);
            var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.BranchId ?? 0);
            ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        #endregion

        [NonAction]
        private void SetErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }

        #region ===================== Print ==================================
        public async Task<IActionResult> Print(OpmContarctEmpVw filter)
        {
            var model = new SearchVM<OpmContarctEmpVw, OpmContarctEmpVw>(filter, new List<OpmContarctEmpVw>());
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");
                var url = await configurationHelper.GetValue(266);
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;

                    model.FacilityName = facilityData.FacilityName ?? "";
                    model.FacilityName2 = facilityData.FacilityName2 ?? "";
                    string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
                    model.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
                    model.FacilityMobile = facilityData.FacilityMobile ?? "";
                    model.FacilityLogoPrint = url + "/images/" + facilityData.LogoPrint ?? "";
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
                    TempData.AddErrorMessage($"{facility.Status.message}");
                }
                return View("Print", model);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View("Print", model);
            }
        }
        public async Task<IActionResult> PrintAssignments(OpmContarctAssignVM filter)
        {
            var model = new SearchVM<OpmContarctAssignVM, OpmContarctAssignVM>(filter, new List<OpmContarctAssignVM>());
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");
                var url = await configurationHelper.GetValue(266);
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;

                    model.FacilityName = facilityData.FacilityName ?? "";
                    model.FacilityName2 = facilityData.FacilityName2 ?? "";
                    string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
                    model.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
                    model.FacilityMobile = facilityData.FacilityMobile ?? "";
                    model.FacilityLogoPrint = url + "/images/" + facilityData.LogoPrint ?? "";
                    model.UserName = session.GetData<SysUser>("user").UserFullname ?? "";

                    var res = await opmServiceManager.OpmContarctAssignService.GetAllVW(filter);
                    if (res.Succeeded)
                    {
                        model.ListModel = res.Data;
                        return View("PrintAssignments", model);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                }
                return View("Print", model);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View("Print", model);
            }
        }
        public async Task<IActionResult> PrintAssignment(string AssignId)
        {
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Show);
                if (!chk)
                    return View("AccessDenied");
                var url = await configurationHelper.GetValue(266);
                long mainId = EncryptionHelper.Decrypt<long>(AssignId);
                var AssignmentVM = await opmServiceManager.OpmContarctAssignService.getAssignmentWithEmployees(mainId);
                if (AssignmentVM.Succeeded)
                {
                    var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facility.Succeeded && facility.Data != null)
                    {
                        var facilityData = facility.Data;
                        var fa = new AccFacilityDto();
                        fa.FacilityName = facilityData.FacilityName ?? "";
                        fa.FacilityName2 = facilityData.FacilityName2 ?? "";
                        string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
                        fa.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
                        fa.FacilityMobile = facilityData.FacilityMobile ?? "";
                        fa.LogoPrint = url + "/images/" + facilityData.LogoPrint ?? "";
                        ViewBag.Facilitys = fa;
                    }
                        var emplos = await opmServiceManager.OpmContarctEmpService.GetAllVW(e => e.IsDeleted == false && e.ContarctAssignId == AssignmentVM.Data.Assignment.Id);
                    AssignmentVM.Data.Employees.AddRange(emplos.Data);
                    return View(AssignmentVM.Data);
                }
                TempData.AddErrorMessage($"{AssignmentVM.Status}");
                return RedirectToAction(nameof(Assignments));
            }
            catch (Exception ex)
            {

                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction(nameof(Assignments));
            }
        }


        public async Task<ActionResult> PrintAdd(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1991, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة إسناد أولا");
                    return RedirectToAction("Add");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة إسناد أولا");
                    return RedirectToAction("Add");
                }
                var url = await configurationHelper.GetValue(266);
                var AssignmentVM = await opmServiceManager.OpmContarctAssignService.getAssignmentWithEmployees(Id);
                if (AssignmentVM.Succeeded)
                {
                    var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facility.Succeeded && facility.Data != null)
                    {
                        var facilityData = facility.Data;
                        var fa = new AccFacilityDto();
                        fa.FacilityName = facilityData.FacilityName ?? "";
                        fa.FacilityName2 = facilityData.FacilityName2 ?? "";
                        string secondAddress = facilityData.RegionName + " " + facilityData.DistrictName + " " + facilityData.StreetName;
                        fa.FacilityAddress = facilityData.FacilityAddress ?? secondAddress;
                        fa.FacilityMobile = facilityData.FacilityMobile ?? "";
                        fa.LogoPrint = url + "/images/" + facilityData.LogoPrint ?? "";
                        ViewBag.Facility = fa;
                    }
                    var emplos = await opmServiceManager.OpmContarctEmpService.GetAllVW(e => e.IsDeleted == false && e.ContarctAssignId == AssignmentVM.Data.Assignment.Id);
                    AssignmentVM.Data.Employees.AddRange(emplos.Data);
                    return View(AssignmentVM.Data);
                    //get invoice data
                    //var item = await opmServiceManager.OpmContarctEmpService.GetAllVW(e => e.ContractId == Id && e.IsDeleted == false);
                    //if (item.Succeeded && item.Data != null)
                    //{
                    //    var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    //    if (facilityt.Succeeded && facilityt.Data != null)
                    //    {
                    //        PrintContractEmpDto obj = new PrintContractEmpDto()
                    //        {
                    //            Details = item.Data.ToList(),
                    //            FacilityLogo = facilityt.Data.LogoPrint,
                    //            FacilityName = facilityt.Data.FacilityName,
                    //            FacilityName2 = facilityt.Data.FacilityName2
                    //        };

                    //        // Perform the printing logic here

                    //        return View(obj); // أو أي عبارة تعود بقيمة الـ ActionResult المناسبة
                    //    }
                    //    else
                    //    {
                    //        TempData.AddErrorMessage($"{facilityt.Status.message}");
                    //        return RedirectToAction("Add");
                    //    }
                    //}

                }
                else
                {
                    TempData.AddErrorMessage($"{AssignmentVM.Status.message}");
                    return RedirectToAction("Add");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Add");
            }
        }
        #endregion

        [HttpGet]
        public IActionResult Detailevalue(long Id, bool value)
        {

            try
            {
                if (Id != 0)
                {
                    var employees = session.GetData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee);
                    if (employees != null)
                    {
                        var itemTo = employees.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemTo != null)
                        {


                            foreach (var item in employees)
                            {
                                if (item.IncreasId == Id)
                                {
                                    item.IsSelected = value;

                                }
                               

                            }

                            session.AddData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee, employees);


                        }
                    }
                }
                else
                {
                    TempData["NoEmpRes"] = localization.GetMessagesResource("NoItemFoundToDelete");

                }

                return PartialView("_AddEmployees");
            }
            catch (Exception ex)
            {
                TempData["NoEmpRes"] = $"Exp: {ex.Message}";
                return PartialView("_AddEmployees");
            }

        }

        [HttpGet]
        public IActionResult DetailevalueAll(bool value)
        {

            try
            {

                var employees = session.GetData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee);
                if (employees != null)
                {
                    var itemToRemove = employees;
                    if (itemToRemove != null)
                    {


                        foreach (var item in employees)
                        {

                            item.IsSelected = value;


                        }

                        session.AddData<List<InvestEmployeeDto>>(SessionKeys.InvestEmployee, employees);


                    }
                }


                return PartialView("_AddEmployees");
            }
            catch (Exception ex)
            {
                TempData["NoEmpRes"] = $"Exp: {ex.Message}";
                return PartialView("_AddEmployees");
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetLocationBranchIdDdl(int BranchId)
        {
            if (BranchId == 0)
            {
                var locations = new SelectList(new List<DDListItem<SysDepartmentDto>>());
                return Json(new { locations });
            }
            else
            {

                var allDepts = await mainServiceManager.SysDepartmentService.GetAll(d => d.TypeId == 2 && d.BranchId == BranchId && d.IsDeleted == false && d.StatusId == 1 && d.IsResidence == true);

                var locations = listHelper.GetFromList<long>(allDepts.Data.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: true, defaultText: "all");

                return Json(new { locations });
            }
        }
    }
}
