using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.Main;
using Logix.Domain.OPM;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Globalization;
using System.Drawing;
using Logix.Application.DTOs.SAL;
using Logix.Domain.SAL;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class OpmContractReplaceEmpController : Controller
    {

        private readonly IPermissionHelper permission;
        private readonly IOPMServiceManager opmServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly IAccServiceManager accServiceManager;

        public OpmContractReplaceEmpController(IOPMServiceManager opmServiceManager,
            IPermissionHelper permission,
            IMainServiceManager mainServiceManager,
            IHrServiceManager hrServiceManager,
            ISessionHelper session,
            IDDListHelper listHelper,
            ILocalizationService localization,
            IAccServiceManager accServiceManager
            )
        {
            this.opmServiceManager = opmServiceManager;
            this.permission = permission;
            this.session = session;
            this.mainServiceManager = mainServiceManager;
            this.hrServiceManager = hrServiceManager;
            this.listHelper = listHelper;
            this.localization = localization;
            this.accServiceManager = accServiceManager;
        }


        #region "transactions_Search"
        public async Task<IActionResult> Index(OpmContractReplaceEmpDto filter)
        {
            var chk = await permission.HasPermission(1992, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractReplaceEmpDto, OpmContractReplaceEmpVw>(filter, new List<OpmContractReplaceEmpVw>());

            await GetDDlSelected(filter);

            try
            {
                var res = await Filter(filter);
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
        public async Task<IQueryable<OpmContractReplaceEmpVw>?> Filter(OpmContractReplaceEmpDto filter)
        {
            try
            {
                var items = await opmServiceManager.OpmContractReplaceEmpService.GetAllVW(a => a.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();

                    if (filter.EmpId > 0)
                        res = res.Where(e => e.OldEmpCode != null && e.OldEmpCode.Equals(filter.EmpId.ToString()));

                    if (filter.EmpId2 > 0)
                        res = res.Where(e => e.NewEmpCode != null && e.NewEmpCode.Equals(filter.EmpId2.ToString()));

                    if (filter.LocationId > 0)
                        res = res.Where(e => (e.LocationId != null && e.LocationId.Equals(filter.LocationId)) || (e.LocationId2 != null && e.LocationId2.Equals(filter.LocationId)));

                    if (!string.IsNullOrEmpty(filter.ContractCode))
                        res = res.Where(e => e.ContractCode != null && e.ContractCode.Equals(filter.ContractCode.ToString()));

                    if (filter.TypeId > 0)
                        res = res.Where(e => e.TypeId != null && e.TypeId.Equals(filter.TypeId));
                    else
                        res = res.Where(e => e.TypeId != null && e.TypeId == 1);
                    if (!res.Any())
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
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

        public async Task<ActionResult> Add()
        {
            var chk = await permission.HasPermission(1992, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }

            try
            {
                await GetDDl(true, "choose");

                return View(new OpmContractReplaceEmpDto());
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View();
            }
        }

        [HttpPost]
        public async Task<ActionResult> Add(OpmContractReplaceEmpDto obj)
        {
            await GetDDl(true, "choose");
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(obj);
                }

                var add = await opmServiceManager.OpmContractReplaceEmpService.Add(obj);
                if (add.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    obj.Id = add.Data.Id;
                    return View(obj);
                }
                else
                {
                    TempData.AddErrorMessage($"{add.Status.message}");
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
            //استعراض البيانات فقط
            try
            {
                var chk = await permission.HasPermission(1992, PermissionType.Show);
                if (!chk)
                    return View("AccessDenied");

                await GetDDl(false);
                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInUpdate")}");
                    return RedirectToAction("Index");
                }
                long id = EncryptionHelper.Decrypt<long>(encId);

                //var item = await opmServiceManager.OpmContractReplaceEmpService.GetOneVW(e => e.Id == id && e.IsDeleted == false);
                var item = await opmServiceManager.OpmContractReplaceEmpService.GetAllVW(e => e.Id == id && e.IsDeleted == false);
                if (item.Succeeded && item != null)
                {
                    var obj = item.Data.DistinctBy(e => e.Id).FirstOrDefault();
                    return View(obj);
                }
                else
                {
                    TempData.AddErrorMessage($"لا يوجد بيانات");
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInitialData(long EmpId)
        {
            //EmpId is the code of employee
            try
            {
                long Id = 0; //actual Id of emp

                var employee = await mainServiceManager.InvestEmployeeService.GetOne(e => e.EmpId != null && e.EmpId.Equals(EmpId.ToString()) && e.IsDeleted == false);
                if (employee.Data != null)
                {
                    Id = employee.Data.Id ?? 0;
                }
                else
                {
                    return Json(new ReplaceEmpVM());
                }

                //get contractEmp data by EmpId
                var contractEmp = await opmServiceManager.OpmContarctEmpService.GetOne(e => e.EmpId == Id && e.IsDeleted == false);
                if (contractEmp.Data != null)
                {
                    //get contractVw data by contractId
                    var contractVw = await opmServiceManager.OpmContractService.GetOneVW(e => e.Id == contractEmp.Data.ContractId && e.IsDeleted == false);
                    var location = await opmServiceManager.OpmContractLocationService.GetOne(l => l.Id == contractEmp.Data.LocationId && l.IsDeleted == false);
                    if (contractVw.Data != null)
                    {
                        ReplaceEmpVM replaceEmpVM = new ReplaceEmpVM
                        {
                            ContractId = contractEmp.Data.ContractId ?? 0,
                            LocationId = location.Data.LocationId,
                            EmpId = employee.Data.EmpId,
                            EmpName = employee.Data.EmpName,
                            ContractCode = contractVw.Data.Code ?? "",
                            ContractName = contractVw.Data.Name,
                            CustomerId = (contractVw.Data.TransTypeId == 1) ? contractVw.Data.CustomerId : contractVw.Data.SupplierId,
                            CustomerCode = (contractVw.Data.TransTypeId == 1) ? contractVw.Data.CustomerCode : contractVw.Data.SupplierCode,
                            CustomerName = (contractVw.Data.TransTypeId == 1) ? contractVw.Data.CustomerName : contractVw.Data.SupplierName,
                        };

                        return Json(replaceEmpVM);
                    }
                }
                return Json(new ReplaceEmpVM());
            }
            catch
            {
                return Json(new ReplaceEmpVM());
            }
        }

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
                    locations = listHelper.GetFromList<long>(contractLocations.Data.Select(l => new DDListItem<long> { Name = l.LocationName, Value = l.Id }), hasDefault: false);
                    return Json(new { locations });
                }
            }
            return Json(new { locations });
        }
        [HttpGet]
        public async Task<IActionResult> FillItems(string contractCode)
        {
            var Items = new SelectList(new List<DDListItem<OpmContractLocationDto>>());

            var contractId = await opmServiceManager.OpmContractService.GetOne(c => c.Id, c => c.Code != null && c.Code.Equals(contractCode));
            if (contractId.Succeeded && contractId.Data > 0)
            {
                var contractLocations = await opmServiceManager.OpmContractLocationService.GetAllVW(l => l.ContractId == contractId.Data && l.IsDeleted == false);
                if (contractLocations.Succeeded && contractLocations.Data.Any())
                {
                    Items = listHelper.GetFromList<long>(contractLocations.Data.Select(l => new DDListItem<long> { Name = l.LocationName, Value = l.Id }), hasDefault: false);
                    return Json(new { Items });
                }
            }
            return Json(new { Items });
        }

        [HttpGet]
        public async Task<IActionResult> GetResidenceLocations(string customerId)
        {
            //جلب المواقع الخاصة بالسكن على حسب رقم العميل

            long CustomerId = Convert.ToInt64(customerId);
            
            var residenceLocations = new SelectList(new List<DDListItem<SysDepartmentDto>>());

            var sysLocations = await mainServiceManager.SysDepartmentService.GetAll(l => l.TypeId == 2 && l.IsResidence == true && l.IsDeleted == false);
            if (sysLocations.Succeeded && sysLocations.Data.Any())
            {
                residenceLocations = listHelper.GetFromList<long>(sysLocations.Data.Select(l => new DDListItem<long> { Name = l.Name, Value = l.Id }), hasDefault: true, defaultText: "choose");
                return Json(new { residenceLocations });
            }

            return Json(new { residenceLocations });
        }


        [HttpGet]
        public async Task<IActionResult> GetEmployeesPopUp(OpmContractEmpDto filter)
        {
            await GetDDl();
            var list = new List<OpmContractEmpDto>();
            var employeesIds = await opmServiceManager.OpmContarctEmpService.GetAll(e => e.IsDeleted == false);

            if (employeesIds.Succeeded && employeesIds.Data.Any())
            {
                var allEmpIds = employeesIds.Data.DistinctBy(e => e.EmpId);

                foreach (var item in allEmpIds)
                {
                    var getContract = await opmServiceManager.OpmContractService.GetOne(c => c.Id == item.ContractId && c.IsDeleted == false);
                    if (getContract.Succeeded && getContract.Data != null)
                    {
                        var getEmployee = await mainServiceManager.InvestEmployeeService.GetOne(e => e.Id == item.EmpId && e.IsDeleted == false);
                        if (getEmployee.Succeeded && getEmployee.Data != null)
                        {
                            OpmContractEmpDto emp = new OpmContractEmpDto()
                            {
                                EmpId = item.EmpId,
                                EmpCode = getEmployee.Data.EmpId,
                                EmpName = getEmployee.Data.EmpName,
                                ContractId = getContract.Data.Id,
                                ContractCode = getContract.Data.Code,
                                ContractName = getContract.Data.Name,
                            };

                            list.Add(emp);
                        }
                        else
                        {
                            return PartialView("_OldEmployeePopUp", list);
                        }
                    }
                    else
                    {
                        return PartialView("_OldEmployeePopUp", list);
                    }
                }

                var searchList = list.AsQueryable();

                if (!string.IsNullOrEmpty(filter.EmpCode))
                {
                    searchList = searchList.Where(e => e.EmpCode == filter.EmpCode);
                }

                if (!string.IsNullOrEmpty(filter.EmpName))
                {
                    searchList = searchList.Where(e => e.EmpName != null && e.EmpName.Contains(filter.EmpName));
                }

                if (!string.IsNullOrEmpty(filter.ContractCode))
                {
                    searchList = searchList.Where(e => e.ContractCode == filter.ContractCode);
                }

                return PartialView("_OldEmployeePopUp", searchList.ToList());
            }
            return PartialView("_OldEmployeePopUp", list);
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeNameById(long id)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (id == 0)
                {
                    return Ok("");
                }
                var getEmp = await hrServiceManager.HrEmployeeService.GetById(id);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    var chkEmp = await opmServiceManager.OpmContarctEmpService.GetAll(e => e.EmpId == getEmp.Data.Id && e.IsDeleted == false);
                    if (chkEmp.Succeeded && chkEmp.Data.Any())
                    {
                        if (session.Language == 1)
                        {
                            return Ok(getEmp.Data.EmpName);
                        }
                        else
                        {
                            return Ok(getEmp.Data.EmpName2 ?? getEmp.Data.EmpName);
                        }
                    }
                    else
                    {
                        return Ok("");
                    }
                }
                else
                {
                    return Ok("");
                }
            }
            catch (Exception)
            {
                return Ok("");
            }
        }


        //بوب اب للموظف الجديد،، بحيث يكون غير مرتبط بعقد آخر
        [HttpGet]
        public async Task<IActionResult> GetNewEmployeesPopUp(HrEmployeeDto filter)
        {
            await GetDDl();
         
                var list = new List<HrEmployeeDto>();
                var screens = await hrServiceManager.HrEmployeeService.GetAll(e => e.IsDeleted == false && e.StatusId == 1);
            if (filter != null)
            {
                if (screens.Succeeded && screens.Data != null)
                {
                    list.AddRange(screens.Data);
                }

                if (!string.IsNullOrEmpty(filter.EmpName))
                {
                    list = list.Where(e => e.EmpName != null && e.EmpName.ToLower().Contains(filter.EmpName.ToLower())).ToList();
                }

                if (filter.DeptId != null && filter.DeptId > 0)
                {
                    list = list.Where(e => e.DeptId == filter.DeptId).ToList();
                }

                if (filter.NationalityId > 0)
                {
                    list = list.Where(e => e.NationalityId == filter.NationalityId).ToList();
                }

                if (filter.JobCatagoriesId > 0)
                {
                    list = list.Where(e => e.JobCatagoriesId == filter.JobCatagoriesId).ToList();
                }

                var newList = new List<HrEmployeeDto>();
                foreach (var item in list)
                {
                    var chkEmp = await opmServiceManager.OpmContarctEmpService.GetOne(e => e.EmpId == item.Id && e.IsDeleted == false);
                    if (chkEmp.Succeeded && chkEmp.Data != null)
                        continue;
                    else
                        newList.Add(item);
                }

                return PartialView("_NewEmployeePopUp", newList);
            }
            else
            {
                return PartialView("_NewEmployeePopUp");

            }

            return PartialView("_NewEmployeePopUp");
        }

        [HttpGet]
        public async Task<IActionResult> GetNewEmployeeNameById(string Id)
        {
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    return Ok("");
                }
                var getEmp = await hrServiceManager.HrEmployeeService.GetOne(a => a.EmpId == Id && a.IsDeleted == false && a.StatusId == 1);
                if (getEmp.Succeeded && getEmp.Data != null)
                {
                    var chkEmp = await opmServiceManager.OpmContarctEmpService.GetOne(e => e.EmpId == getEmp.Data.Id && e.IsDeleted == false);
                    if (chkEmp.Succeeded && chkEmp.Data != null)
                    {
                        return Ok("");
                    }
                    else
                    {
                        if (session.Language == 1)
                        {
                            return Ok(getEmp.Data.EmpName);
                        }
                        else
                        {
                            return Ok(getEmp.Data.EmpName2 ?? getEmp.Data.EmpName);
                        }
                    }
                }
                else
                {
                    return Ok("");
                }
            }
            catch (Exception)
            {
                return Ok("");
            }
        }


        [NonAction]
        public async Task<DDLViewModel> GetDDl(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLNationaliy = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLNationaliy), DDLNationaliy);

            var ddReasonsList = await listHelper.GetList(560);
            ddlvm.AddList(nameof(ddReasonsList), ddReasonsList);
            //----------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlSelected(OpmContractReplaceEmpDto filter, bool hasDefault = true, string defaultText = "all")
        {
            if (filter == null)
            {
                return await GetDDl(hasDefault, defaultText);
            }

            var ddlvm = new DDLViewModel();
            int lang = session.Language;

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var deptLocations = allDepts.Data?.Where(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var DDLLocations = listHelper.GetFromList<long>(deptLocations.OrderBy(d => d.Name).Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.LocationId ?? 0);
            ddlvm.AddList(nameof(DDLLocations), DDLLocations);

            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);

            var DDLjobCat = await listHelper.GetList(5, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(DDLjobCat), DDLjobCat);

            var DDLNationaliy = await listHelper.GetList(40, hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLNationaliy), DDLNationaliy);
            //----------------------------------------------
            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<ActionResult> PrintReplace(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1992, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة إستبدال أولا");
                    return RedirectToAction("Add");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة إستبدال أولا");
                    return RedirectToAction("Add");
                }

                //get invoice data
                var item = await opmServiceManager.OpmContractReplaceEmpService.GetAllVW(e => e.Id == Id && e.IsDeleted == false);
                if (item.Succeeded && item.Data != null)
                {
                    var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facilityt.Succeeded && facilityt.Data != null)
                    {
                        PrintOpmContractReplaceEmpDto obj = new PrintOpmContractReplaceEmpDto()
                        {
                            Details = item.Data.ToList(),
                            FacilityLogo = facilityt.Data.LogoPrint,
                            FacilityName = facilityt.Data.FacilityName,
                            FacilityName2 = facilityt.Data.FacilityName2
                        };

                        // Perform the printing logic here

                        return View(obj); // أو أي عبارة تعود بقيمة الـ ActionResult المناسبة
                    }
                    else
                    {
                        TempData.AddErrorMessage($"{facilityt.Status.message}");
                        return RedirectToAction("Add");
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{item.Status.message}");
                    return RedirectToAction("Add");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Add");
            }
        }
        public async Task<ActionResult> PrintReplaceEdit(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1992, PermissionType.Print);
                if (!chk)
                    return View("AccessDenied");

                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage("يرجى اضافة إستبدال أولا");
                    return RedirectToAction("Index");
                }
                long Id = EncryptionHelper.Decrypt<long>(encId);

                if (!(Id > 0))
                {
                    TempData.AddErrorMessage("يرجى اضافة إستبدال أولا");
                    return RedirectToAction("Index");
                }

                //get invoice data
                var item = await opmServiceManager.OpmContractReplaceEmpService.GetAllVW(e => e.Id == Id && e.IsDeleted == false);
                if (item.Succeeded && item.Data != null)
                {
                    var facilityt = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                    if (facilityt.Succeeded && facilityt.Data != null)
                    {
                        PrintOpmContractReplaceEmpDto obj = new PrintOpmContractReplaceEmpDto()
                        {
                            Details = item.Data.ToList(),
                            FacilityLogo = facilityt.Data.LogoPrint,
                            FacilityName = facilityt.Data.FacilityName,
                            FacilityName2 = facilityt.Data.FacilityName2
                        };

                        // Perform the printing logic here

                        return View(obj); // أو أي عبارة تعود بقيمة الـ ActionResult المناسبة
                    }
                    else
                    {
                        TempData.AddErrorMessage($"{facilityt.Status.message}");
                        return RedirectToAction("Edit", new { encId = encId });
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{item.Status.message}");
                    return RedirectToAction("Edit", new { encId = encId });
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Edit", new { encId = encId });
            }
        }

        //[NonAction]
        //private void SetErrors()
        //{
        //    var errors = new ErrorsHelper(ModelState);
        //    ViewData["ERRORS"] = errors;
        //}


        #region ==================== Print Data ====================

 
      
     

        public async Task<IActionResult> PrintIndex(OpmContractReplaceEmpDto filter)
        {
            var chk = await permission.HasPermission(1992, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractReplaceEmpDto, OpmContractReplaceEmpVw>(filter, new List<OpmContractReplaceEmpVw>());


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


        [HttpPost]
        public async Task<IActionResult> ExportExcel(OpmContractReplaceEmpDto filter, string format = ExportFormat.Excel)
        {
            await GetDDl();
            var model = new SearchVM<OpmContractReplaceEmpDto, OpmContractReplaceEmpVw>(filter, new List<OpmContractReplaceEmpVw>());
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
                            string title = "استبدالات الموظفين";
                            worksheet.Cells[row, 1].Value = title;
                            worksheet.Cells[row, 1, row, 8].Merge = true; // Assuming there are 6 columns in total
                            worksheet.Cells[row, 1].Style.Font.Bold = true;
                            worksheet.Cells[row, 1].Style.Font.Size = 14;
                            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            row++;

                            // Insert table headers
                            var headers = new List<string>
                    {
                        localization.GetHrResource("النوع"),
                        localization.GetHrResource("الموظف السابق"),
                        localization.GetHrResource("الموظف الجديد"),
                        localization.GetCoreResource("الموقع"),
                        localization.GetCommonResource("رقم العقد"),
                       localization.GetCommonResource("اسم العقد"),
                        localization.GetHrResource("اسم العميل"),
                          localization.GetHrResource("التاريخ"),
                       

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
                                if (item.TypeId==1)
                                {
                                    worksheet.Cells[row, 1].Value = "استبدال موظف";
                                }
                                else if (item.TypeId == 2)
                                {
                                    worksheet.Cells[row, 1].Value = "اخلاء موظف";
                                }
                                else if (item.TypeId == 3)
                                {
                                    worksheet.Cells[row, 1].Value = "نقل موظف";
                                }
                              
                                worksheet.Cells[row, 2].Value = item.OldEmpName;
                                worksheet.Cells[row, 3].Value = item.NewEmpName;
                                if (item.TypeId == 1)
                                {
                                    worksheet.Cells[row, 4].Value = item.LocationName;
                                }
                                else
                                {
                                    worksheet.Cells[row, 4].Value = item.LocationName2;
                                }
                                worksheet.Cells[row, 5].Value = item.ContractCode;
                                worksheet.Cells[row, 6].Value = item.ContractName;
                                worksheet.Cells[row, 7].Value = item.CustomerName;
                                worksheet.Cells[row, 8].Value = item.ReplacingDate;
                               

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

                            var fileName = $"ContractReplace-{DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}.xlsx";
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
        #endregion


    }
}
