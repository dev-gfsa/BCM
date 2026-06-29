using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.SAL;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.Main;
using Logix.Domain.OPM;
using Logix.Domain.SAL;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using System.Globalization;
using System.Linq;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class OPMContractController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly IOPMServiceManager oPMServiceManager;
        private readonly ISalServiceManager salServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IExportService exportService;
        private readonly IFilesHelper filesHelper;

        public OPMContractController(IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session
            , IDDListHelper listHelper, ILocalizationService localization, IOPMServiceManager oPMServiceManager
             , ISalServiceManager salServiceManager, IHrServiceManager hrServiceManager,
            IAccServiceManager accServiceManager,
            IExportService exportService,
            IFilesHelper filesHelper
            )
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.listHelper = listHelper;
            this.localization = localization;
            this.oPMServiceManager = oPMServiceManager;
            this.salServiceManager = salServiceManager;
            this.hrServiceManager = hrServiceManager;
            this.accServiceManager = accServiceManager;
            this.exportService = exportService;
            this.filesHelper = filesHelper;
        }


        #region ====== Operating Contract action (Index, Add, Edit, Delete) =====

        public async Task<IActionResult> Index(OpmContractDto filter)
        {
            var chk = await permission.HasPermission(1962, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());

            //await GetDDl();
            await GetDDlSelected(filter);
            try
            {
                var res = await Filter(filter, 1);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("Index", model);
                }
                return View("Index", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }

        ///من عرض سعر
        public async Task<IActionResult> Add(string? salOrderId)
        {
            setErrors();
            var chk = await permission.HasPermission(1962, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var Items = new List<OpmContractItemDto>();
            session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, Items);

            var Location = new List<OpmContractLocationDto>();
            session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, Location);

            session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());

            var contract = new OpmContractDto();
            var qutList = new List<QuotationVM>();
            var items = new List<OpmContractItemDto>();
            var locations = new List<OpmContractLocationDto>();
            var vm = new OpmContractAddVM();

            await GetDDl(hasDefault: true, defaultText: "choose");

            var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
            if (getQuts.Succeeded && getQuts.Data != null)
            {
                foreach (var item in getQuts.Data)
                {
                    qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = false });
                }
            }

            if (!string.IsNullOrEmpty(salOrderId))
            {
                var mainCode = EncryptionHelper.Decrypt<string>(salOrderId);
                if (!string.IsNullOrEmpty(mainCode))
                {
                    var getSal = await salServiceManager.SalTransactionService.GetOneVW(a => a.Code == mainCode && a.TransTypeId == 7 && a.IsDeleted == false);
                    if (getSal.Succeeded && getSal.Data != null)
                    {
                        //هل قد تم تحويله إلى عقد من قبل
                        var isExist = await oPMServiceManager.OpmContractService.GetOne(c => c.QuotationId == getSal.Data.Id && c.IsDeleted == false);
                        if (isExist.Succeeded && isExist.Data != null)
                        {
                            TempData.AddErrorMessage("قد تم مسبقا تحويل هذا العرض إلى عقد");
                            return RedirectToAction("Index", "SALTransaction");
                        }
                        var QuotationData = getSal.Data;
                        var contDto = new OpmContractDto
                        {
                            ExchangeRate = QuotationData.ExchangeRate ?? 0,
                            CurrencyId = QuotationData.CurrencyId,
                            BranchId = QuotationData.BranchId,
                            CustomerCode = QuotationData.CustomerCode,
                            CustomerName = QuotationData.CustomerName,
                            EmpCode = QuotationData.EmpCode,
                            EmpName = QuotationData.EmpName,
                            PaymentTerms = QuotationData.PaymentTerms,
                            DocumentNote = QuotationData.DocumentNote,
                            QuotationCode = QuotationData.Code,
                            QuotationId = QuotationData.Id,
                            ContractAmount = QuotationData.Total ?? 0,
                            CustomerId = QuotationData.CustomerId,
                            Empid = QuotationData.EmpId,
                            FacilityId = (int)(QuotationData.FacilityId ?? 0),
                            Name = QuotationData.Title,
                            ConditionsAddition = QuotationData.ConditionsAddition,
                            IsDeleted = false
                        };

                        contract = contDto;
                        var currentQuts = QuotationData.QuotationIncludes ?? "";
                        var selectedQuts = currentQuts.Split(",");

                        if (!string.IsNullOrEmpty(currentQuts))
                        {
                            foreach (var q in selectedQuts)
                            {
                                foreach (var qt in qutList)
                                {
                                    if (qt.Code == int.Parse(q))
                                    {
                                        qt.Selected = true;
                                        break;
                                    }
                                }
                            }
                        }
                        //===================== get items =========================
                        var salItems = await oPMServiceManager.OpmTransactionsItemService.GetAll(c => c.TransactionId == QuotationData.Id && c.IsDeleted == false);
                        if (salItems.Succeeded && salItems.Data != null)
                        {
                            int i = 0;
                            foreach (var item in salItems.Data)
                            {
                                ++i;
                                var ItemsDto = new OpmContractItemDto
                                {
                                    IncreasId = i,
                                    //ContractId = item.TransactionId,
                                    JobCatagoriesId = item.JobCatagoriesId,
                                    NationalityId = item.NationalityId,
                                    GenderId = item.GenderId,
                                    Qty = item.Qty,
                                    Salary = item.Salary,
                                    DiscRate = item.DiscRate,
                                    DiscountAmount = item.DiscountAmount,
                                    Vat = item.Vat,
                                    VatAmount = item.VatAmount,
                                    Total = item.Total,
                                    CurrencyId = item.CurrencyId,
                                    ExchangeRate = item.ExchangeRate,
                                    WorkHours = item.WorkHours,
                                    WorkDays = item.WorkDays,
                                    OverTimePolicy = item.OverTimePolicy,
                                    AbsencePolicy = item.AbsencePolicy,
                                    Description = item.Description,
                                    GenderName = item.GenderName,
                                    JobCatagoriesName = item.JobCatagoriesName,
                                    NationalityName = item.NationalityName,
                                    IsDeleted = false,
                                    LatePolicy = item.LatePolicy,
                                };

                                items.Add(ItemsDto);
                            }
                        }

                        //=============== get locations =================
                        var salLocations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(c => c.TransactionId == QuotationData.Id && c.IsDeleted == false);
                        if (salLocations.Succeeded && salLocations.Data != null)
                        {
                            int i = 0;
                            foreach (var item in salLocations.Data)
                            {
                                ++i;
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
                                    var locationDto = new OpmContractLocationDto
                                    {
                                        IncreasId = i,
                                        //ContractId = item.TransactionId,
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

                                    locations.Add(locationDto);
                                }
                            }
                        }
                    }
                }
            }

            session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, items);
            session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, locations);

            vm.QuotationList = qutList;
            vm.OpmContractDto = contract;

            var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == session.EmpId && e.IsDeleted == false);
            if (employee.Succeeded && employee.Data != null)
            {
                vm.OpmContractDto.EmpCode = employee.Data.EmpId;
                vm.OpmContractDto.EmpName = (session.Language == 1) ? employee.Data.EmpName : employee.Data.EmpName2;
            }
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Add(OpmContractAddVM obj)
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
                var Items1 = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem);

                if (Items1.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة البنود");
                    return View(obj);
                }
                //----------------------
                var Location2 = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation);

                if (Location2.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة المواقع");
                    return View(obj);
                }

                int itemQty = 0;
                int locationQty = 0;
                foreach (var item in Items1)
                {
                    if (item.IsDeleted == false)
                        itemQty += Convert.ToInt32(item.Qty);
                }

                foreach (var item in Location2)
                {
                    if (item.IsDeleted == false)
                        locationQty += Convert.ToInt32(item.Qty);
                }

                if (itemQty != locationQty)
                {
                    TempData.AddErrorMessage("يجب أن يتساوى عدد الموظفين في البنود مع عددهم في المواقع");
                    return View(obj);
                }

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
                obj.OpmContractDto.ContractIncludes = quts;
                var contVm = new OpmContractVM { OpmContractDto = obj.OpmContractDto };

                var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == contVm.OpmContractDto.CustomerCode && s.CusTypeId == 2 && s.IsDeleted == false);
                if (cudid.Succeeded)
                {
                    contVm.OpmContractDto.CustomerId = cudid.Data;
                }
                //SalVw.OpmContractDto.RecipientName = obj.OpmContractDto.CustomerName;
                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == contVm.OpmContractDto.EmpCode);

                if (Eid.Succeeded)
                {
                    contVm.OpmContractDto.Empid = Eid.Data;
                }

                //رقم عرض السعر
                if (!string.IsNullOrEmpty(contVm.OpmContractDto.QuotationCode))
                {
                    var quotationData = await salServiceManager.SalTransactionService.GetOne(q => q.Code.Equals(contVm.OpmContractDto.QuotationCode) && q.TransTypeId == 7 && q.IsDeleted == false);
                    if (quotationData.Succeeded && quotationData.Data != null)
                        contVm.OpmContractDto.QuotationId = quotationData.Data.Id;
                }

                contVm.Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem) ?? new List<OpmContractItemDto>();
                if (contVm.Items.Any())
                {
                    contVm.OpmContractDto.ContractAmount = contVm.Items.Sum(s => s.Total) ?? 0;
                }
                contVm.Locations = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation) ?? new List<OpmContractLocationDto>();
                var getEmp = await hrServiceManager.HrEmployeeService.GetAll();

                contVm.OpmContractDto.FacilityId = (int)session.FacilityId;
                contVm.OpmContractDto.IsDeleted = false;
                contVm.OpmContractDto.TransTypeId = 1;
                var AddRes = await oPMServiceManager.OpmContractService.Add(contVm);
                if (AddRes.Succeeded)
                {
                    ViewData["Code"] = AddRes.Data.Code;
                    var Items = new List<OpmContractItemDto>();
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, Items);

                    var Location = new List<OpmContractLocationDto>();
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, Location);

                    var addFile = await filesHelper.SaveFiles(AddRes.Data.Id, 129);
                    if (addFile == true)
                    {
                        TempData.AddSuccessMessage("success");
                    }

                    obj.OpmContractDto.Id = AddRes.Data.Id;
                    obj.OpmContractDto.Code = AddRes.Data.Code;

                    //OpmContractAddVM retObj = new OpmContractAddVM()
                    //{
                    //    OpmContractDto = AddRes.Data,
                    //    QuotationList = obj.QuotationList
                    //};
                    //return View(retObj);

                    TempData.AddSuccessMessage("success");
                    return View(obj);
                    //return RedirectToAction(nameof(Index));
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
            try
            {
                var chk = await permission.HasPermission(1962, PermissionType.Edit);
                if (!chk)
                    return View("AccessDenied");
                setErrors();
                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInUpdate")}");
                    return RedirectToAction("Index");
                }
                var Items = new List<OpmTransactionsItemDto>();
                session.AddData<List<OpmTransactionsItemDto>>(SessionKeys.AddOpmContractItem, Items);

                var Location = new List<OpmContractItemDto>();
                session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractLocation, Location);

                var ContractId = EncryptionHelper.Decrypt<long>(encId);
                await GetDDl(hasDefault: false);
                //get contract data
                var contract = await oPMServiceManager.OpmContractService.GetOne(c => c.Id == ContractId && c.TransTypeId == 1 && c.IsDeleted == false);
                if (contract.Succeeded && contract.Data != null)
                {
                    var vm = new OpmContractAddVM() { OpmContractDto = contract.Data };
                    //get emp code, name by id from hrEmployee
                    var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == contract.Data.Empid);
                    if (employee.Succeeded && employee.Data != null)
                    {
                        vm.OpmContractDto.EmpCode = employee.Data.EmpId;
                        vm.OpmContractDto.EmpName = employee.Data.EmpName;
                    }

                    //get customer code, name by id from sysCustomer
                    var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 2 && c.Id == contract.Data.CustomerId);
                    if (customer.Succeeded && customer.Data != null)
                    {
                        vm.OpmContractDto.CustomerCode = customer.Data.Code;
                        vm.OpmContractDto.CustomerName = customer.Data.Name;
                    }
                    var qutList = new List<QuotationVM>();
                    var items = new List<OpmContractItemDto>();
                    var locations = new List<OpmContractLocationDto>();

                    //split contractIncludes to QuotationList
                    var QuotArray = contract.Data.ContractIncludes.Split(',');

                    //get all quotations
                    var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
                    if (getQuts.Succeeded && getQuts.Data != null)
                    {
                        foreach (var item in getQuts.Data)
                        {
                            qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = (QuotArray.Contains(item.Code.ToString())) });
                        }
                    }
                    vm.QuotationList = qutList;

                    //get contract items by contract id,, to session
                    var contractItems = await oPMServiceManager.OpmContractItemService.GetAll(c => c.ContractId == ContractId && c.IsDeleted == false);
                    if (contractItems.Succeeded)
                    {
                        foreach (var item in contractItems.Data)
                        {
                            item.IncreasId = (items.Count + 1);
                            items.Add(item);
                        }
                    }
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, items);

                    //get contract locations by contract id,, to session
                    var contractLocations = await oPMServiceManager.OpmContractLocationService.GetAll(l => l.ContractId == ContractId && l.IsDeleted == false);
                    if (contractLocations.Succeeded)
                    {
                        foreach (var item in contractLocations.Data)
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
                                var locationDto = new OpmContractLocationDto
                                {
                                    IncreasId = (locations.Count + 1),
                                    ContractId = item.ContractId,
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

                                locations.Add(locationDto);
                            }
                        }
                    }
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, locations);

                    //return view with vm object
                    return View(vm);
                }
                else
                {
                    TempData.AddErrorMessage($"{contract.Status.message}");
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(OpmContractAddVM obj)
        {
            setErrors();
            await GetDDl(hasDefault: false);
            if (!ModelState.IsValid)
                return View(obj);

            try
            {
                var Items1 = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem);

                if (Items1.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة البنود");
                    return View(obj);
                }
                //----------------------
                var Location2 = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation);

                if (Location2.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة المواقع");
                    return View(obj);
                }

                int itemQty = 0;
                int locationQty = 0;
                foreach (var item in Items1)
                {
                    if (item.IsDeleted == false)
                        itemQty += Convert.ToInt32(item.Qty);
                }

                foreach (var item in Location2)
                {
                    if (item.IsDeleted == false)
                        locationQty += Convert.ToInt32(item.Qty);
                }

                if (itemQty != locationQty)
                {
                    TempData.AddErrorMessage("يجب أن يتساوى عدد الموظفين في البنود مع عددهم في المواقع");
                    return View(obj);
                }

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
                obj.OpmContractDto.ContractIncludes = quts;
                var contVm = new OpmContractVM { OpmContractDto = obj.OpmContractDto };

                var cudid = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == contVm.OpmContractDto.CustomerCode && s.CusTypeId == 2 && s.IsDeleted == false);
                if (cudid.Succeeded)
                {
                    contVm.OpmContractDto.CustomerId = cudid.Data;
                }
                //SalVw.OpmContractDto.RecipientName = obj.OpmContractDto.CustomerName;
                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == contVm.OpmContractDto.EmpCode);

                if (Eid.Succeeded)
                {
                    contVm.OpmContractDto.Empid = Eid.Data;
                }

                //رقم عرض السعر
                if (!string.IsNullOrEmpty(contVm.OpmContractDto.QuotationCode))
                {
                    var quotationData = await salServiceManager.SalTransactionService.GetOne(q => q.Id, q => q.Code.Equals(contVm.OpmContractDto.QuotationCode) && q.TransTypeId == 7 && q.IsDeleted == false);
                    if (quotationData.Succeeded)
                        contVm.OpmContractDto.QuotationId = quotationData.Data;
                }

                contVm.Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem) ?? new List<OpmContractItemDto>();
                if (contVm.Items.Any())
                {
                    contVm.OpmContractDto.ContractAmount = contVm.Items.Sum(s => s.Total) ?? 0;
                }
                contVm.Locations = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation) ?? new List<OpmContractLocationDto>();

                contVm.OpmContractDto.FacilityId = (int)session.FacilityId;
                contVm.OpmContractDto.IsDeleted = false;
                contVm.OpmContractDto.TransTypeId = 1;
                var update = await oPMServiceManager.OpmContractService.Update(contVm);
                if (update.Succeeded)
                {
                    ViewData["Code"] = update.Data.Code;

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
            try
            {
                var chk = await permission.HasPermission(1962, PermissionType.Delete);
                if (!chk)
                    return View("AccessDenied");

                if (Id == 0)
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                    return RedirectToAction(nameof(Index));
                }

                var delete = await oPMServiceManager.OpmContractService.Remove(Id);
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

        #endregion ====End Operating Contract====


        #region ====== Purchase Contract action (Index, Add, Edit, Delete) ======

        
        public async Task<IActionResult> IndexPurchase(OpmContractDto filter)
        {
            var chk = await permission.HasPermission(1990, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());

            //await GetDDl();
            await GetDDlSelected(filter);
            try
            {
                var res = await Filter(filter, 2);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("IndexPurchase", model);
                }
                model.ListModel = res.ToList();
                if (!model.ListModel.Any())
                    TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                return View("IndexPurchase", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("IndexPurchase", model);
            }
        }


        public async Task<IActionResult> AddPurchase()
        {
            try
            {
                setErrors();
                var chk = await permission.HasPermission(1990, PermissionType.Add);
                if (!chk)
                {
                    return View("AccessDenied");
                }

                var contract = new OpmContractDto();
                var qutList = new List<QuotationVM>();
                var items = new List<OpmContractItemDto>();
                var locations = new List<OpmContractLocationDto>();
                var vm = new OpmContractAddVM();

                await GetDDl(hasDefault: true, defaultText: "choose");

                var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
                if (getQuts.Succeeded && getQuts.Data != null)
                {
                    foreach (var item in getQuts.Data)
                    {
                        qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = false });
                    }
                }
                //session.AddData<List<SysFileDto>>(SessionKeys.AddTempFiles, new List<SysFileDto>());

                session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem, items);
                session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation, locations);

                vm.QuotationList = qutList;
                vm.OpmContractDto = contract;
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("IndexPurchase");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddPurchase(OpmContractAddVM obj)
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
                var Items1 = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem);

                if (Items1.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة البنود");
                    return View(obj);
                }
                //----------------------
                var Location2 = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation);

                if (Location2.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة المواقع");
                    return View(obj);
                }

                int itemQty = 0;
                int locationQty = 0;
                foreach (var item in Items1)
                {
                    if (item.IsDeleted == false)
                        itemQty += Convert.ToInt32(item.Qty);
                }

                foreach (var item in Location2)
                {
                    if (item.IsDeleted == false)
                        locationQty += Convert.ToInt32(item.Qty);
                }

                if (itemQty != locationQty)
                {
                    TempData.AddErrorMessage("يجب أن يتساوى عدد الموظفين في البنود مع عددهم في المواقع");
                    return View(obj);
                }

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
                obj.OpmContractDto.ContractIncludes = quts;
                var contVm = new OpmContractVM { OpmContractDto = obj.OpmContractDto };

                var supplierId = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == contVm.OpmContractDto.SupplierCode && s.CusTypeId == 1 && s.IsDeleted == false);
                if (supplierId.Succeeded)
                {
                    contVm.OpmContractDto.SupplierId = supplierId.Data;
                }
                //SalVw.OpmContractDto.RecipientName = obj.OpmContractDto.CustomerName;
                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == contVm.OpmContractDto.EmpCode);

                if (Eid.Succeeded)
                {
                    contVm.OpmContractDto.Empid = Eid.Data;
                }
                contVm.Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem) ?? new List<OpmContractItemDto>();
                if (contVm.Items.Any())
                {
                    contVm.OpmContractDto.ContractAmount = contVm.Items.Sum(s => s.Total) ?? 0;
                }
                contVm.Locations = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation) ?? new List<OpmContractLocationDto>();
                var getEmp = await hrServiceManager.HrEmployeeService.GetAll();

                // SalVw.OpmContractDto.TypeId = 7;
                // SalVw.OpmContractDto.StatusId = 1;
                // SalVw.SalTransactionDto.RecipientName = obj.SalTransactionDto.CustomerName;
                // SalVw.SalTransactionDto.Subtotal = Convert.ToDecimal(SalVw.SalTransactionDto.Total) - Convert.ToDecimal(SalVw.SalTransactionDto.DiscountAmount);

                contVm.OpmContractDto.FacilityId = (int)session.FacilityId;
                contVm.OpmContractDto.IsDeleted = false;
                contVm.OpmContractDto.TransTypeId = 2;
                var AddRes = await oPMServiceManager.OpmContractService.Add(contVm);
                if (AddRes.Succeeded)
                {
                    ViewData["Code"] = AddRes.Data.Code;
                    var Items = new List<OpmContractItemDto>();
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem, Items);

                    var Location = new List<OpmContractLocationDto>();
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation, Location);
                    obj.OpmContractDto.Id = AddRes.Data.Id;
                    obj.OpmContractDto.Code = AddRes.Data.Code;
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


        public async Task<IActionResult> EditPurchase(string encId)
        {
            try
            {
                var chk = await permission.HasPermission(1990, PermissionType.Edit);
                if (!chk)
                    return View("AccessDenied");
                setErrors();
                if (string.IsNullOrEmpty(encId))
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInUpdate")}");
                    return RedirectToAction("IndexPurchase");
                }
                var ContractId = EncryptionHelper.Decrypt<long>(encId);
                await GetDDl(hasDefault: false);
                //get contract data
                var contract = await oPMServiceManager.OpmContractService.GetOne(c => c.Id == ContractId && c.TransTypeId == 2 && c.IsDeleted == false);
                if (contract.Succeeded && contract.Data != null)
                {
                    var vm = new OpmContractAddVM() { OpmContractDto = contract.Data };
                    //get emp code, name by id from hrEmployee
                    var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == contract.Data.Empid);
                    if (employee.Succeeded && employee.Data != null)
                    {
                        vm.OpmContractDto.EmpCode = employee.Data.EmpId;
                        vm.OpmContractDto.EmpName = employee.Data.EmpName;
                    }

                    //get customer code, name by id from sysCustomer
                    var supplier = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 1 && c.Id == contract.Data.SupplierId);
                    if (supplier.Succeeded && supplier.Data != null)
                    {
                        vm.OpmContractDto.SupplierCode = supplier.Data.Code;
                        vm.OpmContractDto.SupplierName = supplier.Data.Name;
                    }
                    var qutList = new List<QuotationVM>();
                    var items = new List<OpmContractItemDto>();
                    var locations = new List<OpmContractLocationDto>();

                    //split contractIncludes to QuotationList
                    var QuotArray = contract.Data.ContractIncludes.Split(',');

                    //get all quotations
                    var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
                    if (getQuts.Succeeded && getQuts.Data != null)
                    {
                        foreach (var item in getQuts.Data)
                        {
                            qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = (QuotArray.Contains(item.Code.ToString())) });
                        }
                    }
                    vm.QuotationList = qutList;

                    //get contract items by contract id,, to session
                    var contractItems = await oPMServiceManager.OpmContractItemService.GetAll(c => c.ContractId == ContractId && c.IsDeleted == false);
                    if (contractItems.Succeeded)
                    {
                        foreach (var item in contractItems.Data)
                        {
                            item.IncreasId = (items.Count + 1);
                            items.Add(item);
                        }
                    }
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem, items);

                    //get contract locations by contract id,, to session
                    var contractLocations = await oPMServiceManager.OpmContractLocationService.GetAll(l => l.ContractId == ContractId && l.IsDeleted == false);
                    if (contractLocations.Succeeded)
                    {
                        foreach (var item in contractLocations.Data)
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
                                var locationDto = new OpmContractLocationDto
                                {
                                    IncreasId = (locations.Count + 1),
                                    ContractId = item.ContractId,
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

                                locations.Add(locationDto);
                            }
                        }
                    }
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation, locations);

                    //return view with vm object
                    return View(vm);
                }
                else
                {
                    TempData.AddErrorMessage($"{contract.Status.message}");
                    return RedirectToAction("IndexPurchase");
                }
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("IndexPurchase");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditPurchase(OpmContractAddVM obj)
        {
            setErrors();
            await GetDDl(hasDefault: false);
            if (!ModelState.IsValid)
                return View(obj);

            try
            {
                var Items1 = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem);

                if (Items1.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة البنود");
                    return View(obj);
                }
                //----------------------
                var Location2 = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation);

                if (Location2.Where(x => x.IsDeleted == false).Count() == 0)
                {
                    TempData.AddWarningMessage("الرجاء اضافة المواقع");
                    return View(obj);
                }

                int itemQty = 0;
                int locationQty = 0;
                foreach (var item in Items1)
                {
                    if (item.IsDeleted == false)
                        itemQty += Convert.ToInt32(item.Qty);
                }

                foreach (var item in Location2)
                {
                    if (item.IsDeleted == false)
                        locationQty += Convert.ToInt32(item.Qty);
                }

                if (itemQty != locationQty)
                {
                    TempData.AddErrorMessage("يجب أن يتساوى عدد الموظفين في البنود مع عددهم في المواقع");
                    return View(obj);
                }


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
                obj.OpmContractDto.ContractIncludes = quts;
                var contVm = new OpmContractVM { OpmContractDto = obj.OpmContractDto };

                var supplier = await mainServiceManager.SysCustomerService.GetOne(x => x.Id, s => s.Code == contVm.OpmContractDto.SupplierCode && s.CusTypeId == 1 && s.IsDeleted == false);
                if (supplier.Succeeded)
                {
                    contVm.OpmContractDto.SupplierId = supplier.Data;
                }
                //SalVw.OpmContractDto.RecipientName = obj.OpmContractDto.CustomerName;
                var Eid = await hrServiceManager.HrEmployeeService.GetOne(x => x.Id, s => s.EmpId == contVm.OpmContractDto.EmpCode);

                if (Eid.Succeeded)
                {
                    contVm.OpmContractDto.Empid = Eid.Data;
                }

                //رقم عرض السعر
                if (!string.IsNullOrEmpty(contVm.OpmContractDto.QuotationCode))
                {
                    var quotationData = await salServiceManager.SalTransactionService.GetOne(q => q.Id, q => q.Code.Equals(contVm.OpmContractDto.QuotationCode) && q.TransTypeId == 7 && q.IsDeleted == false);
                    if (quotationData.Succeeded)
                        contVm.OpmContractDto.QuotationId = quotationData.Data;
                }

                contVm.Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem) ?? new List<OpmContractItemDto>();
                if (contVm.Items.Any())
                {
                    contVm.OpmContractDto.ContractAmount = contVm.Items.Sum(s => s.Total) ?? 0;
                }
                contVm.Locations = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation) ?? new List<OpmContractLocationDto>();

                contVm.OpmContractDto.FacilityId = (int)session.FacilityId;
                contVm.OpmContractDto.IsDeleted = false;
                contVm.OpmContractDto.TransTypeId = 2;
                var update = await oPMServiceManager.OpmContractService.Update(contVm);
                if (update.Succeeded)
                {
                    ViewData["Code"] = update.Data.Code;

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


        public async Task<ActionResult> DeletePurchase(long Id = 0)
        {
            if (Id == 0)
            {
                TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                return RedirectToAction("IndexPurchase");
            }

            try
            {
                var chk = await permission.HasPermission(1990, PermissionType.Delete);
                if (!chk)
                    return View("AccessDenied");

                var delete = await oPMServiceManager.OpmContractService.Remove(Id);
                if (delete.Succeeded)
                    TempData.AddSuccessMessage("success");
                else
                    TempData.AddErrorMessage($"{delete.Status.message}");
                return RedirectToAction("IndexPurchase");
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return RedirectToAction("IndexPurchase");
            }
        }

        #region=================== Details Function =============================

        [HttpPost]
        public async Task<IActionResult> ItemsPurchaseAdd(OpmContractItemDto obj)
        {
            setErrors();
            var ddl = await GetDDlWithDefault(obj);
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_AddItemsPurchase", obj);
                    }
                    var Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem);
                    if (Items == null)
                    {
                        Items = new List<OpmContractItemDto>();
                    }
                    obj.IncreasId = Items.Count + 1;
                    obj.IsDeleted = false;
                    obj.GenderName = "";
                    obj.Total = (((obj.Salary ?? 0) * (obj.Qty ?? 0)) - (obj.DiscountAmount ?? 0));
                    Items.Add(obj);
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem, Items);
                }
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = $"Exp: {ex.Message}";
                return PartialView("_AddItemsPurchase", obj);
            }

            return PartialView("_AddItemsPurchase");
        }
        [HttpPost]
        public async Task<IActionResult> DeletePurchaseItem(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            items.Remove(itemToRemove);
                            session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem, items);
                            return PartialView("_AddItemsPurchase");
                        }
                    }
                }

                TempData["itemsError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_AddItemsPurchase");
            }
            catch (Exception ex)
            {
                TempData["itemsError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_AddItemsPurchase");
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetLocationsPurchaseView(long Id)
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
                        var locationDto = new OpmContractLocationDto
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
                        return PartialView("_AddProject_LocationPurchase", locationDto);
                    }
                }
                TempData["locationError"] = localization.GetMessagesResource("NoLocationFound");
                return PartialView("_AddProject_LocationPurchase", new OpmContractLocationDto());
            }
            catch (Exception ex)
            {
                TempData["locationError"] = $"Exp: {ex.Message}";
                return PartialView("_AddProject_LocationPurchase", new OpmContractLocationDto());
            }
        }


        [HttpPost]
        public async Task<IActionResult> LocationPurchaseAdd(OpmContractLocationDto obj)
        {
            setErrors();
            await GetDDlWithLocation(obj);

            try
            {
                decimal? Qty = 0;
                decimal? LocationQty = 0;
                var Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractPurchaseItem);
                if (Items != null)
                {
                    foreach (var itmes in Items)
                    {
                        Qty += itmes.Qty;
                    }
                }
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_AddProject_LocationPurchase", obj);
                    }
                    var Location = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation);
                    if (Location == null)
                    {
                        Location = new List<OpmContractLocationDto>();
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
                        return PartialView("_AddProject_LocationPurchase", obj);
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
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation, Location);
                }
            }
            catch (Exception ex)
            {
                TempData["locationError"] = $"Exp: {ex.Message}";
                return PartialView("_AddProject_LocationPurchase", obj);
            }

            return PartialView("_AddProject_LocationPurchase");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLocationPurchase(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var locations = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation);
                    if (locations != null)
                    {
                        var itemToRemove = locations.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            locations.Remove(itemToRemove);
                            session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractPurchaseLocation, locations);
                            return PartialView("_AddProject_LocationPurchase");
                        }
                    }
                }

                TempData["locationError"] = localization.GetMessagesResource("NoItemFoundToDelete");
                return PartialView("_AddProject_LocationPurchase");
            }
            catch (Exception ex)
            {
                TempData["locationError"] = localization.GetMessagesResource($"EXP: {ex.Message}");
                return PartialView("_AddProject_LocationPurchase");
            }

        }

      

        #endregion ===End Details Function


        #endregion ====End Purchase Contract


        #region=================== Shared Function =============================

        [HttpGet]
        public async Task<IActionResult> GetLocations(string cusCode)
        {
            var locations = new SelectList(new List<DDListItem<SysDepartment>>());
            if (cusCode == "0")
            {
                return Json(new { locations });
            }
            else
            {
                //get customerId
                var customerId = await mainServiceManager.SysCustomerService.GetOne(c => c.Id, c => c.Code != null && c.Code.Equals(cusCode) && c.IsDeleted == false && c.CusTypeId == 2);
                if (customerId.Succeeded && customerId.Data > 0)
                {
                    var allLocations = await mainServiceManager.SysDepartmentService.GetAll(d => d.CustomerID != null && d.CustomerID == customerId.Data && d.IsDeleted == false);
                    if (allLocations.Succeeded && allLocations.Data.Any())
                    {
                        locations = listHelper.GetFromList<long>(allLocations.Data.Select(l => new DDListItem<long> { Name = (session.Language == 1) ? l.Name : l.Name2 ?? l.Name, Value = l.Id }), hasDefault: true, defaultText: "choose");
                        return Json(new { locations });
                    }
                }
                return Json(new { locations });
            }
        }
        [NonAction]
        public async Task<IQueryable<OpmContractVw>?> Filter(OpmContractDto filter, int transTypeId)
        {
            try
            {
                var items = await oPMServiceManager.OpmContractService.GetAllVW(a => a.TransTypeId == transTypeId && a.IsDeleted == false && a.FacilityId == session.FacilityId);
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

                    if (!string.IsNullOrEmpty(filter.CustomerCode))
                    {
                        res = res.Where(s => s.CustomerCode != null && s.CustomerCode.Equals(filter.CustomerCode));
                    }

                    if (!string.IsNullOrEmpty(filter.SupplierCode))
                    {
                        res = res.Where(s => s.SupplierCode != null && s.SupplierCode.Equals(filter.SupplierCode));
                    }

                    //if (filter.StartDate != null && filter.EndDate != null)
                    //{
                    //    DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                    //    res = res.Where(s => DateTime.ParseExact(s.ContractDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                    //}
                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(s => s.BranchId != null && s.BranchId.Equals(filter.BranchId));
                    }

                    if (!string.IsNullOrEmpty(filter.FromDate))
                    {
                        res = res.Where(s => s.ContractDate != null && (DateTime.ParseExact(s.ContractDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= DateTime.ParseExact(filter.FromDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }
                    if (!string.IsNullOrEmpty(filter.ToDate))
                    {
                        res = res.Where(s => s.ContractDate != null && (DateTime.ParseExact(s.ContractDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= DateTime.ParseExact(filter.ToDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }

                    if (filter.Empid != null && filter.Empid > 0)
                    {
                        res = res.Where(s => s.Empid != null && s.Empid.Equals(filter.Empid));
                    }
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

            //var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);

            var ddStatusList = await listHelper.GetList(6, hasDefault: hasDefault, defaultText: defaultText); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);
            var ddCitiesList = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: defaultText);
            ddlvm.AddList(nameof(ddCitiesList), ddCitiesList);
            //var AllCity = await mainServiceManager.SysCitesService.GetAll();
            //var deptCity = AllCity.Data?.Where(d => d.IsDeleted == false) ?? new List<SysCitesDto>();
            //var ddCitiesList = listHelper.GetFromList<long>(deptCity.OrderBy(d => d.CityName).Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.CityName : s.CityName2 ?? s.CityName, Value = s.CityID }), hasDefault: hasDefault, defaultText: text);
            //ddlvm.AddList(nameof(ddCitiesList), ddCitiesList);
            //---------------------------------------------------
            ////var allBranches = await mainServiceManager.SysSystemService.GetSysBranchVw();
            ////var branches = allBranches.Data.Where(d => d.Isdel == false);
            ////var DDLBranches = listHelper.GetFromList<int>(branches.Select(s => new DDListItem<int> { Name = s.BraName, Value = s.BranchId }), hasDefault: hasDefault, defaultText: text);
            ////ddlvm.AddList(nameof(DDLBranches), DDLBranches);
            //--------------------------------------------------------
            //ddTypesList,
            var allTypes = await mainServiceManager.SysDepartmentCatagoryService.GetAll(x=>x.Id==2);
            var ddTypesList = listHelper.GetFromList<int>(allTypes.Data.Select(s => new DDListItem<int> { Name = s.CatName, Value = s.Id }), hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(ddTypesList), ddTypesList);

            //ddParentsList,
            //now get all departments for DDList of parentId, but when DDList of TypeId change we refill this list according the TypeId & facilityId
            var allDepartments = await mainServiceManager.SysDepartmentService.GetAll(d => d.FacilityId == session.FacilityId && d.IsDeleted == false && d.Id != d.ParentId && d.TypeId==2);
            var ddParentsList = listHelper.GetFromList<long>(allDepartments.Data.Select(s => new DDListItem<long> { Name = (session.Language == 1) ? s.Name : s.Name2, Value = s.Id }), hasDefault: true, defaultText: localization.GetResource1("MainItem"));
            ddlvm.AddList(nameof(ddParentsList), ddParentsList);
            var allClients = await mainServiceManager.SysCustomerService.GetAll(z => z.IsDeleted == false&&z.CusTypeId==2);
            var ddCustomerList = listHelper.GetFromList<int>(allClients.Data.Select(c => new DDListItem<int> { Name = (session.Language == 1) ? c.Name : c.Name2??c.Name, Value = (int)c.Id  }), hasDefault: false, defaultText: defaultText);
            ddlvm.AddList(nameof(ddCustomerList), ddCustomerList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [NonAction]
        public async Task<DDLViewModel> GetDDlSelected(OpmContractDto filter, bool hasDefault = true, string defaultText = "all")
        {
            if (filter == null)
            {
                return await GetDDl(hasDefault, defaultText);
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

            //var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: defaultText, selectedValue: filter.CurrencyId ?? 0);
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

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(OpmContractItemDto model, bool hasDefault = true, string defaultText = "all")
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

            var DDLCurrencys = listHelper.GetFromList<long>(deCurrency.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }), selectedValue: (long)(DefaultCurrencyID.Data), defaultText: defaultText);
            ddlvm.AddList(nameof(DDLCurrencys), DDLCurrencys);

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithLocation(OpmContractLocationDto model, bool hasDefault = true, string defaultText = "all")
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

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        public async Task<IActionResult> GetQuotationData(string code)
        {
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code) || code == "0")
                {
                    //clear session
                    var Items = new List<OpmContractItemDto>();
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, Items);

                    var Locations = new List<OpmContractLocationDto>();
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, Locations);

                    return Ok(new SalTransactionDto() { BranchId = 0, CurrencyId = 0 });
                }
                var getSal = await salServiceManager.SalTransactionService.GetOneVW(a => a.Code == code);
                if (getSal.Succeeded && getSal.Data != null)
                {
                    var QuotationData = getSal.Data;
                    var SalDto = new SalTransactionDto
                    {
                        Title = QuotationData.Title,
                        ExchangeRate = QuotationData.ExchangeRate,
                        CurrencyId = QuotationData.CurrencyId,
                        BranchId = QuotationData.BranchId,
                        CustomerCode = QuotationData.CustomerCode,
                        CustomerName = QuotationData.RecipientName,
                        EmpCode = QuotationData.EmpCode,
                        EmpName = QuotationData.EmpName,
                        PaymentTerms = QuotationData.PaymentTerms,
                        DocumentNote = QuotationData.DocumentNote,
                        ConditionsAddition = QuotationData.ConditionsAddition,
                        Total = QuotationData.Total ?? 0
                    };

                    var itemsList = new List<OpmContractItemDto>();
                    var items = await oPMServiceManager.OpmTransactionsItemService.GetAll(c => c.TransactionId == QuotationData.Id && c.IsDeleted == false);
                    if (items.Succeeded && items.Data != null)
                    {
                        int i = 0;
                        foreach (var item in items.Data)
                        {
                            ++i;
                            var ItemsDto = new OpmContractItemDto
                            {
                                IncreasId = i,
                                //ContractId = item.TransactionId,
                                JobCatagoriesId = item.JobCatagoriesId,
                                NationalityId = item.NationalityId,
                                GenderId = item.GenderId,
                                Qty = item.Qty,
                                Salary = item.Salary,
                                DiscRate = item.DiscRate,
                                DiscountAmount = item.DiscountAmount,
                                Vat = item.Vat,
                                VatAmount = item.VatAmount,
                                Total = item.Total,
                                CurrencyId = item.CurrencyId,
                                ExchangeRate = item.ExchangeRate,
                                WorkHours = item.WorkHours,
                                WorkDays = item.WorkDays,
                                OverTimePolicy = item.OverTimePolicy,
                                AbsencePolicy = item.AbsencePolicy,
                                Description = item.Description,
                                GenderName = item.GenderName,
                                JobCatagoriesName = item.JobCatagoriesName,
                                NationalityName = item.NationalityName,
                                IsDeleted = false

                            };

                            itemsList.Add(ItemsDto);
                        }
                    }
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, itemsList);

                    //get locations
                    var locationsList = new List<OpmContractLocationDto>();
                    var locations = await oPMServiceManager.OpmTransactionsLocationService.GetAll(c => c.TransactionId == QuotationData.Id && c.IsDeleted == false);
                    if (locations.Succeeded && locations.Data != null)
                    {
                        int i = 0;
                        foreach (var location in locations.Data)
                        {
                            ++i;
                            //get location data
                            var sysLocation = await mainServiceManager.SysDepartmentService.GetOne(s => s.Id == Convert.ToInt64(location.LocationId));
                            var city = await mainServiceManager.SysCitesService.GetOne(c => c.CityID == Convert.ToInt64(sysLocation.Data.CityId));
                            var locationsDto = new OpmContractLocationDto
                            {
                                IncreasId = i,
                                LocationId = location.LocationId,
                                LocationName = sysLocation.Data.Name,
                                Qty = location.Qty,
                                CityName = city.Succeeded ? city.Data.CityName : "",
                                ContactPerson = sysLocation.Data.ContactPerson,
                                Address = sysLocation.Data.Address,
                                Latitude = sysLocation.Data.Latitude,
                                Longitude = sysLocation.Data.Longitude,
                                IsDeleted = false
                            };

                            locationsList.Add(locationsDto);
                        }
                    }
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, locationsList);

                    return Ok(SalDto);
                }

                return Ok(new SalTransactionDto());
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        public async Task<IActionResult> GetQuotationInclude(string code)
        {
            OpmContractAddVM retObj = new OpmContractAddVM();
            var qutList = new List<QuotationVM>();

            var getQuts = await mainServiceManager.SysLookupDataService.GetDataByCategory(558);
            if (getQuts.Succeeded && getQuts.Data != null)
            {
                foreach (var item in getQuts.Data)
                {
                    qutList.Add(new QuotationVM { Code = item.Code ?? 0, Name = item.Name ?? "", Selected = false });
                }
            }

            var getSal = await salServiceManager.SalTransactionService.GetOneVW(a => a.Code == code);
            if (getSal.Succeeded && getSal.Data != null)
            {
                var currentQuts = getSal.Data.QuotationIncludes ?? "";
                var selectedQuts = currentQuts.Split(",");

                if (!string.IsNullOrEmpty(currentQuts))
                {
                    foreach (var q in selectedQuts)
                    {
                        foreach (var qt in qutList)
                        {
                            if (qt.Code == int.Parse(q))
                            {
                                qt.Selected = true;
                                break;
                            }
                        }
                    }
                }

                retObj.QuotationList = qutList;
                return PartialView("_Contractincludes", retObj);
            }
            retObj.QuotationList = qutList;
            return PartialView("_Contractincludes", retObj);
        }


        [HttpGet]
        public async Task<IActionResult> GetQuotationItems()
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            return PartialView("_AddItems", new OpmContractItemDto());
        }

        [HttpGet]
        public async Task<IActionResult> GetQuotationLocations()
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            return PartialView("_AddProject_Location", new OpmContractLocationDto());
        }

        [HttpPost]
        public async Task<IActionResult> ItemsAdd(OpmContractItemDto obj)
        {
            setErrors();
            var ddl = await GetDDlWithDefault(obj);
            try
            {
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_AddItems", obj);
                    }
                    var Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem);
                    if (Items == null)
                    {
                        Items = new List<OpmContractItemDto>();
                    }
                    obj.IncreasId = Items.Count + 1;
                    obj.IsDeleted = false;
                    obj.GenderName = "";
                    obj.Total = (((obj.Salary ?? 0) * (obj.Qty ?? 0)) - (obj.DiscountAmount ?? 0));
                    Items.Add(obj);
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, Items);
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
        public async Task<IActionResult> DeleteItem(int Id)
        {
            setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem);
                    if (items != null)
                    {
                        var itemToRemove = items.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            items.Remove(itemToRemove);
                            session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, items);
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
                        var locationDto = new OpmContractLocationDto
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
                return PartialView("_AddProject_Location", new OpmContractLocationDto());
            }
            catch (Exception ex)
            {
                TempData["locationError"] = $"Exp: {ex.Message}";
                return PartialView("_AddProject_Location", new OpmContractLocationDto());
            }
        }

        [HttpPost]
        public async Task<IActionResult> ItemsUpdate(long Id, int JobCatagoriesId, int NationalityId, int GenderId, decimal Qty, decimal WorkHours, decimal Salary, int OverTime, int Absence, int Delay,string Description)
        {
            //setErrors();
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                if (Id != 0)
                {
                    var Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem);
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
                         
                            session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, Items);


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
                var Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem);
                if (Items != null)
                {
                    session.AddData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem, Items);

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
        public async Task<IActionResult> LocationAdd(OpmContractLocationDto obj)
        {
            setErrors();
            await GetDDlWithLocation(obj);

            try
            {
                decimal? Qty = 0;
                decimal? LocationQty = 0;
                var Items = session.GetData<List<OpmContractItemDto>>(SessionKeys.AddOpmContractItem);
                if (Items != null)
                {
                    foreach (var itmes in Items)
                    {
                        Qty += itmes.Qty;
                    }
                }
                if (obj != null)
                {
                    if (!ModelState.IsValid)
                    {
                        return PartialView("_AddProject_Location", obj);
                    }
                    var Location = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation);
                    if (Location == null)
                    {
                        Location = new List<OpmContractLocationDto>();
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
                    session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, Location);
                }
            }
            catch (Exception ex)
            {
                TempData["locationError"] = $"Exp: {ex.Message}";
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
                    var locations = session.GetData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation);
                    if (locations != null)
                    {
                        var itemToRemove = locations.FirstOrDefault(x => x.IncreasId == Id);
                        if (itemToRemove != null)
                        {
                            locations.Remove(itemToRemove);
                            session.AddData<List<OpmContractLocationDto>>(SessionKeys.AddOpmContractLocation, locations);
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

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }

        #endregion ===End Shared Function


        #region ==================== Export Ecel ================================
        [HttpPost]
        public async Task<IActionResult> OperationExportExcel(OpmContractDto filter, string format = ExportFormat.Excel)
        {
            await GetDDlSelected(filter, true, "all");

            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());
            try
            {
                var res = await Filter(filter, 1);
                if (res != null && res.Count() > 0)
                {
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            return File(
                                await exportService.ExportToExcel<OpmContractVw>(res.ToList()),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "OperationContracts.xlsx");

                        case ExportFormat.Csv:
                            return File(await exportService.ExportToCsv<OpmContractVw>(res.ToList()),
                                "application/csv",
                                "data.csv");

                        case ExportFormat.Html:
                            return File(await exportService.ExportToHtml<OpmContractVw>(res.ToList()),
                                "application/csv",
                                "data.html");

                        case ExportFormat.Json:
                            return File(await exportService.ExportToJson<OpmContractVw>(res.ToList()),
                                "application/json",
                                "data.json");

                        case ExportFormat.Xml:
                            return File(await exportService.ExportToXml<OpmContractVw>(res.ToList()),
                                "application/xml",
                                "data.xml");

                        case ExportFormat.Yaml:
                            return File(await exportService.ExportToYaml<OpmContractVw>(res.ToList()),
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
                TempData.AddErrorMessage($"{exp.Message}");
                return View("Index", model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> PurchaseExportExcel(OpmContractDto filter, string format = ExportFormat.Excel)
        {
            await GetDDlSelected(filter, true, "all");

            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());
            try
            {
                var res = await Filter(filter, 2);
                if (res != null && res.Count() > 0)
                {
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            return File(
                                await exportService.ExportToExcel<OpmContractVw>(res.ToList()),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "PurchaseContracts.xlsx");

                        case ExportFormat.Csv:
                            return File(await exportService.ExportToCsv<OpmContractVw>(res.ToList()),
                                "application/csv",
                                "data.csv");

                        case ExportFormat.Html:
                            return File(await exportService.ExportToHtml<OpmContractVw>(res.ToList()),
                                "application/csv",
                                "data.html");

                        case ExportFormat.Json:
                            return File(await exportService.ExportToJson<OpmContractVw>(res.ToList()),
                                "application/json",
                                "data.json");

                        case ExportFormat.Xml:
                            return File(await exportService.ExportToXml<OpmContractVw>(res.ToList()),
                                "application/xml",
                                "data.xml");

                        case ExportFormat.Yaml:
                            return File(await exportService.ExportToYaml<OpmContractVw>(res.ToList()),
                                "application/yaml",
                                "data.yaml");
                    }

                    model.ListModel = res.ToList();
                    return View("IndexPurchase", model);
                }

                return View("IndexPurchase", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("IndexPurchase", model);
            }
        }
        #endregion


        #region ==================== Print One Contract Data ====================
        public async Task<ActionResult> Print(string encId)
        {
            var chk = await permission.HasPermission(1962, PermissionType.Print);
            if (!chk)
                return View("AccessDenied");

            if (string.IsNullOrEmpty(encId))
            {
                return RedirectToAction("Add");
            }
            long Id = EncryptionHelper.Decrypt<long>(encId);

            if (!(Id > 0))
            {
                TempData.AddErrorMessage("يرجى اضافة العقد أولا");
                return RedirectToAction("Add");
            }

            PrintContractVM obj = new PrintContractVM();
            var contract = await oPMServiceManager.OpmContractService.GetOne(c => c.Id == Id && c.IsDeleted == false);
            if (contract.Succeeded && contract.Data != null)
            {
                //First Party Data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;
                    obj.FirstParty = facilityData.FacilityName;
                    obj.FirstPartyEn = facilityData.FacilityName2 ?? facilityData.FacilityName;

                    obj.FirstPartyName = facilityData.CommissionerName;
                    //obj.FirstPartyAddress = facility.Data.FacilityAddress;
                    obj.FirstPartyAddress = facilityData.RegionName + " - " + facilityData.DistrictName + " - " + facilityData.StreetName;
                    obj.FirstPartyPOBox = facilityData.PostalCode;
                    obj.IdentityTypeParty1 = GetIdentityType(facilityData.IdentitiType ?? -1);
                    obj.IdentityNumberParty1 = facilityData.IdNumber;
                    //obj.FirstPartyJobName
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                    return RedirectToAction("Add");
                }

                //Contract Data
                obj.NotificationDuration = contract.Data.NoticeDuration;
                obj.AutoRenewal = contract.Data.AutomaticRenewal;
                obj.ContractDuration = contract.Data.DeliveryTerm;
                obj.ContractStartDate = contract.Data.StartDate;
                obj.PaymentTerms = contract.Data.PaymentTerms;
                obj.DocumentNote = contract.Data.DocumentNote;
                obj.DeliveryTerm = contract.Data.DeliveryTerm;
                obj.ConditionsAddition = contract.Data.ConditionsAddition;

                var contractItems = await oPMServiceManager.OpmContractItemService.GetAllVW(c => c.ContractId == Id && c.IsDeleted == false);
                if (contractItems.Succeeded)
                {
                    foreach (var item in contractItems.Data)
                    {
                        obj.ContractItems.Add(item);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{contractItems.Status.message}");
                    return RedirectToAction("Add");
                }
                //Second Party Data
                var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 2 && c.Id == contract.Data.CustomerId);
                if (customer.Succeeded && customer.Data != null)
                {
                    obj.SecondParty = customer.Data.Name;
                    obj.SecondPartyEn = customer.Data.Name2 ?? customer.Data.Name;

                    obj.SecondPartyName = customer.Data.CustomerName;
                    obj.SecondPartyJobName = customer.Data.JobName;
                    obj.SecondPartyAddress = customer.Data.RegionName + " - " + customer.Data.DistrictName + " - " + customer.Data.StreetName;
                    obj.SecondPartyPOBox = customer.Data.Pobox;
                    obj.IdentityTypeParty2 = GetIdentityType(customer.Data.IdType ?? -1);
                    obj.IdentityNumberParty2 = customer.Data.IdNo;
                }
                else
                {
                    TempData.AddErrorMessage($"{customer.Status.message}");
                    return RedirectToAction("Add");
                }

                return View(obj);
            }
            TempData.AddErrorMessage($"{contract.Status.message}");
            return RedirectToAction("Add");
        }

        public async Task<ActionResult> PrintEdit(string encId)
        {
            var chk = await permission.HasPermission(1962, PermissionType.Print);
            if (!chk)
                return View("AccessDenied");

            if (string.IsNullOrEmpty(encId))
            {

                TempData.AddErrorMessage("يرجى اضافة العقد أولاا");
                return RedirectToAction("Index");
            }
            long Id = EncryptionHelper.Decrypt<long>(encId);

            if (!(Id > 0))
            {
                TempData.AddErrorMessage("يرجى اضافة العقد أولا");
                return RedirectToAction("Index");
            }

            PrintContractVM obj = new PrintContractVM();
            var contract = await oPMServiceManager.OpmContractService.GetOne(c => c.Id == Id && c.IsDeleted == false);
            if (contract.Succeeded && contract.Data != null)
            {
                //First Party Data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;
                    obj.FirstParty = facilityData.FacilityName;
                    obj.FirstPartyEn = facilityData.FacilityName2 ?? facilityData.FacilityName;

                    obj.FirstPartyName = facilityData.CommissionerName;
                    //obj.FirstPartyAddress = facility.Data.FacilityAddress;
                    obj.FirstPartyAddress = facilityData.RegionName + " - " + facilityData.DistrictName + " - " + facilityData.StreetName;
                    obj.FirstPartyPOBox = facilityData.PostalCode;
                    obj.IdentityTypeParty1 = GetIdentityType(facilityData.IdentitiType ?? -1);
                    obj.IdentityNumberParty1 = facilityData.IdNumber;
                    //obj.FirstPartyJobName
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                    return RedirectToAction("Edit", new { encId = encId });
                }

                //Contract Data
                obj.NotificationDuration = contract.Data.NoticeDuration;
                obj.AutoRenewal = contract.Data.AutomaticRenewal;
                obj.ContractDuration = contract.Data.DeliveryTerm;
                obj.ContractStartDate = contract.Data.StartDate;
                obj.PaymentTerms = contract.Data.PaymentTerms;
                obj.DocumentNote = contract.Data.DocumentNote;
                obj.DeliveryTerm = contract.Data.DeliveryTerm;
                obj.ConditionsAddition = contract.Data.ConditionsAddition;
                var contractItems = await oPMServiceManager.OpmContractItemService.GetAllVW(c => c.ContractId == Id && c.IsDeleted == false);
                if (contractItems.Succeeded)
                {
                    foreach (var item in contractItems.Data)
                    {
                        obj.ContractItems.Add(item);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{contractItems.Status.message}");
                    return RedirectToAction("Edit", new { encId = encId });
                }
                //Second Party Data
                var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 2 && c.Id == contract.Data.CustomerId);
                if (customer.Succeeded && customer.Data != null)
                {
                    obj.SecondParty = customer.Data.Name;
                    obj.SecondPartyEn = customer.Data.Name2 ?? customer.Data.Name;

                    obj.SecondPartyName = customer.Data.CustomerName;
                    obj.SecondPartyJobName = customer.Data.JobName;
                    obj.SecondPartyAddress = customer.Data.RegionName + " - " + customer.Data.DistrictName + " - " + customer.Data.StreetName;
                    obj.SecondPartyPOBox = customer.Data.Pobox;
                    obj.IdentityTypeParty2 = GetIdentityType(customer.Data.IdType ?? -1);
                    obj.IdentityNumberParty2 = customer.Data.IdNo;
                }
                else
                {
                    TempData.AddErrorMessage($"{customer.Status.message}");
                    return RedirectToAction("Edit", new { encId = encId });
                }

                return View(obj);
            }
            TempData.AddErrorMessage($"{contract.Status.message}");
            return RedirectToAction("Edit", new { encId = encId });
        }
        public string GetIdentityType(int typeId)
        {
            string type = "";
            switch (typeId)
            {
                case 0:
                    type = "بطاقة أحوال";
                    break;
                case 1:
                    type = "اقامة";
                    break;
                case 2:
                    type = "جواز سفر";
                    break;
                case 3:
                    type = "رقم ضريبي";
                    break;
                case 4:
                    type = "سجل تجاري";
                    break;
                case 5:
                    type = "رخصة وزارة الشؤؤن البلدية والقرويةو والإسكان";
                    break;
                case 6:
                    type = "الرقم السبعمائة";
                    break;
                case 7:
                    type = "رخصة وزارة العمل والتنمية الاجتماعية";
                    break;
                case 8:
                    type = "رخصة استثمار";
                    break;
                case 9:
                    type = "معرف دول مجلس التعاون الخليجي";
                    break;
                case 10:
                    type = "رخصة قيادة";
                    break;
                case 11:
                    type = "أخرى";
                    break;
            }
            return type;
        }

        #endregion


        #region ==================== Print Contracts ============================
        public async Task<IActionResult> PrintIndex(OpmContractDto filter)
        {
            var chk = await permission.HasPermission(1962, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());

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

                    var res = await Filter(filter, 1);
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

        public async Task<IActionResult> PrintIndexPurchase(OpmContractDto filter)
        {
            var chk = await permission.HasPermission(1990, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());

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

                    var res = await Filter(filter, 2);
                    if (res != null && res.Count() > 0)
                    {
                        model.ListModel = res.ToList();
                        return View("PrintIndexPurchase", model);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                }

                return View("PrintIndexPurchase", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("PrintIndexPurchase", model);
            }
        }

        #endregion


        #region ======================= Reports =================================

        public async Task<IActionResult> ContractReport(OpmContractDto filter)
        {
            var chk = await permission.HasPermission(2028, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());

            //await GetDDl();
            await GetDDlSelected(filter);
            try
            {
                var res = await ContractFilter(filter, 1);
                if (res != null && res.Count() > 0)
                {
                    model.ListModel = res.ToList();
                    return View("ContractReport", model);
                }
                return View("ContractReport", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("ContractReport", model);
            }
        }
        [NonAction]
        public async Task<IQueryable<OpmContractVw>?> ContractFilter(OpmContractDto filter, int transTypeId)
        {
            try
            {
                var items = await oPMServiceManager.OpmContractService.GetAllVW(a => a.TransTypeId == transTypeId && a.IsDeleted == false && a.FacilityId == session.FacilityId);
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

                    if (!string.IsNullOrEmpty(filter.CustomerCode))
                    {
                        res = res.Where(s => s.CustomerCode != null && s.CustomerCode.Equals(filter.CustomerCode));
                    }

                    if (!string.IsNullOrEmpty(filter.SupplierCode))
                    {
                        res = res.Where(s => s.SupplierCode != null && s.SupplierCode.Equals(filter.SupplierCode));
                    }

                    //if (filter.StartDate != null && filter.EndDate != null)
                    //{
                    //    DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                    //    res = res.Where(s => DateTime.ParseExact(s.ContractDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                    //}
                    if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(s => s.BranchId != null && s.BranchId.Equals(filter.BranchId));
                    }

                    if (!string.IsNullOrEmpty(filter.FromDate))
                    {
                        res = res.Where(s => s.ContractDate != null && (DateTime.ParseExact(s.ContractDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= DateTime.ParseExact(filter.FromDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }
                    if (!string.IsNullOrEmpty(filter.ToDate))
                    {
                        res = res.Where(s => s.ContractDate != null && (DateTime.ParseExact(s.ContractDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= DateTime.ParseExact(filter.ToDate, "yyyy/MM/dd", CultureInfo.InvariantCulture)));
                    }

                    if (filter.Empid != null && filter.Empid > 0)
                    {
                        res = res.Where(s => s.Empid != null && s.Empid.Equals(filter.Empid));
                    }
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

        public async Task<IActionResult> PrintReportData(OpmContractDto filter)
        {
            var chk = await permission.HasPermission(2028, PermissionType.Print);
            if (!chk)
            {
                return View("AccessDenied");
            }
            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());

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

                    var res = await Filter(filter, 1);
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
        [HttpPost]
        public async Task<IActionResult> ContractExportExcel(OpmContractDto filter, string format = ExportFormat.Excel)
        {
            await GetDDlSelected(filter, true, "all");

            var model = new SearchVM<OpmContractDto, OpmContractVw>(filter, new List<OpmContractVw>());
            try
            {
                var res = await Filter(filter, 1);
                if (res != null && res.Count() > 0)
                {
                    switch (format)
                    {
                        case ExportFormat.Excel:
                            return File(
                                await exportService.ExportToExcel<OpmContractVw>(res.ToList()),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "OperationContracts.xlsx");

                        case ExportFormat.Csv:
                            return File(await exportService.ExportToCsv<OpmContractVw>(res.ToList()),
                                "application/csv",
                                "data.csv");

                        case ExportFormat.Html:
                            return File(await exportService.ExportToHtml<OpmContractVw>(res.ToList()),
                                "application/csv",
                                "data.html");

                        case ExportFormat.Json:
                            return File(await exportService.ExportToJson<OpmContractVw>(res.ToList()),
                                "application/json",
                                "data.json");

                        case ExportFormat.Xml:
                            return File(await exportService.ExportToXml<OpmContractVw>(res.ToList()),
                                "application/xml",
                                "data.xml");

                        case ExportFormat.Yaml:
                            return File(await exportService.ExportToYaml<OpmContractVw>(res.ToList()),
                                "application/yaml",
                                "data.yaml");
                    }

                    model.ListModel = res.ToList();
                    return View("ContractReport", model);
                }

                return View("ContractReport", model);
            }
            catch (Exception exp)
            {
                TempData.AddErrorMessage($"{exp.Message}");
                return View("ContractReport", model);
            }
        }

        #endregion

        #region ==================== Print One Contract Data ====================
        public async Task<ActionResult> PrintPurchase(string encId)
        {
            var chk = await permission.HasPermission(1990, PermissionType.Print);
            if (!chk)
                return View("AccessDenied");

            if (string.IsNullOrEmpty(encId))
            {
                return RedirectToAction("AddPurchase");
            }
            long Id = EncryptionHelper.Decrypt<long>(encId);

            if (!(Id > 0))
            {
                TempData.AddErrorMessage("يرجى اضافة العقد أولا");
                return RedirectToAction("AddPurchase");
            }

            PrintContractVM obj = new PrintContractVM();
            var contract = await oPMServiceManager.OpmContractService.GetOne(c => c.Id == Id && c.IsDeleted == false);
            if (contract.Succeeded && contract.Data != null)
            {
                //First Party Data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;
                    obj.FirstParty = facilityData.FacilityName;
                    obj.FirstPartyEn = facilityData.FacilityName2 ?? facilityData.FacilityName;

                    obj.FirstPartyName = facilityData.CommissionerName;
                    //obj.FirstPartyAddress = facility.Data.FacilityAddress;
                    obj.FirstPartyAddress = facilityData.RegionName + " - " + facilityData.DistrictName + " - " + facilityData.StreetName;
                    obj.FirstPartyPOBox = facilityData.PostalCode;
                    obj.IdentityTypeParty1 = GetIdentityType(facilityData.IdentitiType ?? -1);
                    obj.IdentityNumberParty1 = facilityData.IdNumber;
                    //obj.FirstPartyJobName
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                    return RedirectToAction("AddPurchase");
                }

                //Contract Data
                obj.NotificationDuration = contract.Data.NoticeDuration;
                obj.AutoRenewal = contract.Data.AutomaticRenewal;
                obj.ContractDuration = contract.Data.DeliveryTerm;
                obj.ContractStartDate = contract.Data.StartDate;

                var contractItems = await oPMServiceManager.OpmContractItemService.GetAllVW(c => c.ContractId == Id && c.IsDeleted == false);
                if (contractItems.Succeeded)
                {
                    foreach (var item in contractItems.Data)
                    {
                        obj.ContractItems.Add(item);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{contractItems.Status.message}");
                    return RedirectToAction("AddPurchase");
                }
                //Second Party Data
                var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 1 && c.Id == contract.Data.SupplierId);
                if (customer.Succeeded && customer.Data != null)
                {
                    obj.SecondParty = customer.Data.Name;
                    obj.SecondPartyEn = customer.Data.Name2 ?? customer.Data.Name;

                    obj.SecondPartyName = customer.Data.CustomerName;
                    obj.SecondPartyJobName = customer.Data.JobName;
                    obj.SecondPartyAddress = customer.Data.RegionName + " - " + customer.Data.DistrictName + " - " + customer.Data.StreetName;
                    obj.SecondPartyPOBox = customer.Data.Pobox;
                    obj.IdentityTypeParty2 = GetIdentityType(customer.Data.IdType ?? -1);
                    obj.IdentityNumberParty2 = customer.Data.IdNo;
                }
                else
                {
                    TempData.AddErrorMessage($"{customer.Status.message}");
                    return RedirectToAction("AddPurchase");
                }

                return View(obj);
            }
            TempData.AddErrorMessage($"{contract.Status.message}");
            return RedirectToAction("AddPurchase");
        }

        public async Task<ActionResult> PrintPurchaseEdit(string encId)
        {
            var chk = await permission.HasPermission(1990, PermissionType.Print);
            if (!chk)
                return View("AccessDenied");

            if (string.IsNullOrEmpty(encId))
            {

                TempData.AddErrorMessage("يرجى اضافة العقد أولاا");
                return RedirectToAction("Index");
            }
            long Id = EncryptionHelper.Decrypt<long>(encId);

            if (!(Id > 0))
            {
                TempData.AddErrorMessage("يرجى اضافة العقد أولا");
                return RedirectToAction("Index");
            }

            PrintContractVM obj = new PrintContractVM();
            var contract = await oPMServiceManager.OpmContractService.GetOne(c => c.Id == Id && c.IsDeleted == false);
            if (contract.Succeeded && contract.Data != null)
            {
                //First Party Data
                var facility = await accServiceManager.AccFacilityService.GetById(session.FacilityId);
                if (facility.Succeeded && facility.Data != null)
                {
                    var facilityData = facility.Data;
                    obj.FirstParty = facilityData.FacilityName;
                    obj.FirstPartyEn = facilityData.FacilityName2 ?? facilityData.FacilityName;

                    obj.FirstPartyName = facilityData.CommissionerName;
                    //obj.FirstPartyAddress = facility.Data.FacilityAddress;
                    obj.FirstPartyAddress = facilityData.RegionName + " - " + facilityData.DistrictName + " - " + facilityData.StreetName;
                    obj.FirstPartyPOBox = facilityData.PostalCode;
                    obj.IdentityTypeParty1 = GetIdentityType(facilityData.IdentitiType ?? -1);
                    obj.IdentityNumberParty1 = facilityData.IdNumber;
                    //obj.FirstPartyJobName
                }
                else
                {
                    TempData.AddErrorMessage($"{facility.Status.message}");
                    return RedirectToAction("EditPurchase", new { encId = encId });
                }

                //Contract Data
                obj.NotificationDuration = contract.Data.NoticeDuration;
                obj.AutoRenewal = contract.Data.AutomaticRenewal;
                obj.ContractDuration = contract.Data.DeliveryTerm;
                obj.ContractStartDate = contract.Data.StartDate;

                var contractItems = await oPMServiceManager.OpmContractItemService.GetAllVW(c => c.ContractId == Id && c.IsDeleted == false);
                if (contractItems.Succeeded)
                {
                    foreach (var item in contractItems.Data)
                    {
                        obj.ContractItems.Add(item);
                    }
                }
                else
                {
                    TempData.AddErrorMessage($"{contractItems.Status.message}");
                    return RedirectToAction("EditPurchase", new { encId = encId });
                }
                //Second Party Data
                var customer = await mainServiceManager.SysCustomerService.GetOne(c => c.CusTypeId == 1 && c.Id == contract.Data.SupplierId);
                if (customer.Succeeded && customer.Data != null)
                {
                    obj.SecondParty = customer.Data.Name;
                    obj.SecondPartyEn = customer.Data.Name2 ?? customer.Data.Name;

                    obj.SecondPartyName = customer.Data.CustomerName;
                    obj.SecondPartyJobName = customer.Data.JobName;
                    obj.SecondPartyAddress = customer.Data.RegionName + " - " + customer.Data.DistrictName + " - " + customer.Data.StreetName;
                    obj.SecondPartyPOBox = customer.Data.Pobox;
                    obj.IdentityTypeParty2 = GetIdentityType(customer.Data.IdType ?? -1);
                    obj.IdentityNumberParty2 = customer.Data.IdNo;
                }
                else
                {
                    TempData.AddErrorMessage($"{customer.Status.message}");
                    return RedirectToAction("EditPurchase", new { encId = encId });
                }

                return View(obj);
            }
            TempData.AddErrorMessage($"{contract.Status.message}");
            return RedirectToAction("EditPurchase", new { encId = encId });
        }

        #endregion
        #region SysDepartment =====


        [NonAction]
        public async Task<DDLViewModel> GetDDlLocation(bool hasDefault, string text = "")
        {
            var ddlvm = new DDLViewModel();

       

            ////ddCitiesList
            //var ddCitiesList = await listHelper.GetList(27, hasDefault: hasDefault, defaultText: text);
            //ddlvm.AddList(nameof(ddCitiesList), ddCitiesList);

 

            //ddStatusList,
            var ddStatusList = await listHelper.GetList(443, hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data?.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1) ?? new List<SysDepartmentDto>();
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }), hasDefault: hasDefault, defaultText: text);
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);
         
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }

        [HttpPost]
        public async Task<IActionResult> AddLocation(SysDepartmentDto obj)
        {
            try
            {
                await GetDDl(hasDefault: true, defaultText: "choose");
                if (!ModelState.IsValid)
                    return PartialView("_SysDepartmentAdd", obj);
                obj.StatusId = 1;
                var add = await mainServiceManager.SysDepartmentService.Add(obj);
                if (add.Succeeded)
                {
                    obj=new SysDepartmentDto(); 
                    TempData["msg"] = localization.GetMessagesResource("success");
                    return PartialView("_SysDepartmentAdd",new SysDepartmentDto());
                  
                }
                else
                {
                   
                    TempData["error"] = $"{add.Status.message}" ;
                    

                    return PartialView("_SysDepartmentAdd", obj);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"Exp: {ex.Message}";
                return PartialView("_SysDepartmentAdd", obj);
            }
        }
        #endregion ====End SysDepartment
    }
}
 