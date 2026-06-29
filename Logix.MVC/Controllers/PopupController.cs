using Castle.MicroKernel.Registration;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.GB;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.DTOs.PM.PmProjects;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services.ACC;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.GB;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Packaging;

namespace Logix.MVC.Controllers
{
    public class PopupController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPMServiceManager pmServiceManager;
        private readonly IOPMServiceManager opmServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly IScreenPropertiesHelper screenPropertiesHelper;
        private readonly IGbServiceManager gbServiceManager;
        private readonly ISessionHelper session;
        public PopupController(
            IMainServiceManager mainServiceManager,
            IHrServiceManager hrServiceManager,
            IAccServiceManager accServiceManager,
            IPMServiceManager pmServiceManager,
            IOPMServiceManager opmServiceManager,
            IPermissionHelper permission,
            ISessionHelper session,
            IDDListHelper listHelper,
            ISysConfigurationHelper configurationHelper,
            IScreenPropertiesHelper screenPropertiesHelper,
            IGbServiceManager gbServiceManager

            )
        {
            this.mainServiceManager = mainServiceManager;
            this.hrServiceManager = hrServiceManager;
            this.accServiceManager = accServiceManager;
            this.pmServiceManager = pmServiceManager;
            this.opmServiceManager = opmServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.configurationHelper = configurationHelper;
            this.screenPropertiesHelper = screenPropertiesHelper;
            this.gbServiceManager = gbServiceManager;
            this.session = session;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDl()
        {
            int lang = session.GetData<int>("language");
            var ddlvm = new DDLViewModel();
            var allDepts = await mainServiceManager.SysDepartmentService.GetAll();
            var depts = allDepts.Data.Where(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1);
            //  var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Id }));
            var ddDeptsList = listHelper.GetFromList<long>(depts.Select(s => new DDListItem<long> { Name = s.Name, Value = s.Id }));
            ddlvm.AddList(nameof(ddDeptsList), ddDeptsList);



            var ddStatusList = await listHelper.GetList(6); // types
            ddlvm.AddList(nameof(ddStatusList), ddStatusList);

            var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
            var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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
            var allGroup = await accServiceManager.AccGroupService.GetAll(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == session.FacilityId);
            var deGroup = allGroup.Data.Where(d => d.IsDeleted == false && AccGroupId != null && AccGroupId.Contains(d.AccGroupId.ToString()) && d.FacilityId == session.FacilityId);
            var ddGroupList = listHelper.GetFromList<long>(deGroup.Select(s => new DDListItem<long> { Name = lang == 1 ? s.AccGroupName : s.AccGroupName2 ?? s.AccGroupName, Value = s.AccGroupId }));
            ddlvm.AddList(nameof(ddGroupList), ddGroupList);
            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SearchScreens(string term)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                var screens = new List<ScreenSearchDto>();
                if (string.IsNullOrEmpty(term))
                {
                    return Ok(screens);
                }

                var getScreens = await mainServiceManager.SysSystemService.SearchScreens(term);
                if (getScreens.Succeeded && getScreens.Data != null)
                {
                    if (getScreens.Data.Count() > 0)
                    {
                        foreach (var item in getScreens.Data)
                        {
                            if (!string.IsNullOrEmpty(item.ScreenUrl))
                            {
                                item.ScreenUrl = item.ScreenUrl.StartsWith("/") ? item.ScreenUrl : item.Folder + "/" + item.ScreenUrl;
                                item.ScreenUrl = $"{session.OldBaseUrl}{item.ScreenUrl}";
                            }
                            if (!item.IsCore)
                            {
                                item.Url = item.ScreenUrl;
                            }

                            item.ScreenName = session.Language == 1 ? item.ScreenName : item.ScreenName2;
                            screens.Add(item);
                        }
                        return Ok(screens);

                    }
                }

                //return Ok("");
                return Ok(screens);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeesPopUp(HrEmployeeDto filter)
        {
            await GetDDl();
            if (filter != null)
            {
                var list = new List<HrEmployeeDto>();
                var screens = await hrServiceManager.HrEmployeeService.GetAll(e => e.IsDeleted == false);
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
                if (filter.StatusId != null && filter.StatusId > 0)
                {
                    list = list.Where(e => e.StatusId == filter.StatusId).ToList();
                }

                return PartialView("PopUps/Employees/_EmployeesPopUp", list);
            }
            else
            {
                var screens = await hrServiceManager.HrEmployeeService.GetAll();
                if (screens.Succeeded && screens.Data != null)
                {
                    return PartialView("PopUps/Employees/_EmployeesPopUp", screens.Data);
                }
            }

            return PartialView("PopUps/Employees/_EmployeesPopUp");

        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeNameById(string Id)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(Id))
                {
                    return Ok("");
                }
                var getEmp = await hrServiceManager.HrEmployeeService.GetOne(a => a.EmpId == Id && a.IsDeleted == false && a.StatusId == 1); ;
                if (getEmp.Succeeded && getEmp.Data != null)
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
            catch (Exception)
            {

                return Ok("");
            }

        }

        public async Task<IActionResult> GetAccountNameById(string code)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                var getAcc = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.AccAccountCode == code);
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    if (getAcc.Data.Any())
                    {
                        if (session.Language == 1)
                        {
                            return Ok(getAcc.Data.Single().AccAccountName);
                        }
                        else
                        {
                            return Ok(getAcc.Data.Single().AccAccountName2);
                        }

                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAccountsPopUp(AccAccountDto filter)
        {
            if (filter != null)
            {
                var list = new List<AccAccountsSubHelpeVw>();
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.Isdel == false));
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.AccAccountCode))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.StartsWith(filter.AccAccountCode)).ToList();
                }

                return PartialView("PopUps/Accounts/_AccountsPopUp", list);
            }
            else
            {
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("PopUps/Accounts/_AccountsPopUp", accounts.Data.Where(a => a.IsDeleted == false));
                }
            }

            return PartialView("PopUps/Accounts/_AccountsPopUp");

        }

        [HttpGet]
        public async Task<IActionResult> GetAccountsPopUpWithClass(AccAccountDto filter)
        {
            if (filter != null)
            {
                var list = new List<AccAccountDto>();
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.AccAccountCode))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.StartsWith(filter.AccAccountCode)).ToList();
                }

                return PartialView("PopUps/Accounts/_AccountsPopUpWithClass", list);
            }
            else
            {
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("PopUps/Accounts/_AccountsPopUpWithClass", accounts.Data.Where(a => a.IsDeleted == false));
                }
            }

            return PartialView("PopUps/Accounts/_AccountsPopUpWithClass");

        }




        public async Task<IActionResult> GetCostCenterNameById(string code)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                var getAcc = await accServiceManager.AccCostCenteHelpVwService.GetAll(a => a.CostCenterCode == code && a.Isdel == false);
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    if (getAcc.Data.Any())
                    {
                        if (session.Language == 1)
                        {
                            return Ok(getAcc.Data.Single().CostCenterName);
                        }
                        else
                        {
                            return Ok(getAcc.Data.Single().CostCenterName2 ?? getAcc.Data.Single().CostCenterName);
                        }

                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCostCentersPopUp(AccCostCenterDto filter)
        {
            if (filter != null)
            {
                var list = new List<AccCostCenteHelpVw>();
                var accounts = await accServiceManager.AccCostCenteHelpVwService.GetAll(a => a.Isdel == false);
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.Isdel == false));
                }

                if (!string.IsNullOrEmpty(filter.CostCenterName))
                {
                    list = list.Where(e => e.CostCenterName != null && e.CostCenterName.ToLower().Contains(filter.CostCenterName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.CostCenterCode))
                {
                    list = list.Where(e => e.CostCenterCode != null && e.CostCenterCode.StartsWith(filter.CostCenterCode)).ToList();
                }

                return PartialView("PopUps/CostCenters/_CostCentersPopUp", list);
            }
            else
            {
                var costCenters = await accServiceManager.AccCostCenterService.GetAll();
                if (costCenters.Succeeded && costCenters.Data != null)
                {
                    return PartialView("PopUps/CostCenters/_CostCentersPopUp", costCenters.Data.Where(a => a.IsDeleted == false));
                }
            }

            return PartialView("PopUps/CostCenters/_CostCentersPopUp");

        }



        public async Task<IActionResult> GetContractNameById(string code)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }

                var getContract = await opmServiceManager.OpmContractService.GetAll(a => a.Code != null && a.Code.Equals(code) && a.IsDeleted == false  && a.TransTypeId == 1);
                if (getContract.Succeeded && getContract.Data != null)
                {
                    if (getContract.Data.Any())
                    {
                        return Ok(getContract.Data.Single().Name);
                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetContractsPopUp(OpmContractDto filter)
        {
            if (filter != null)
            {
                var list = new List<OpmContractDto>();
                var contracts = await opmServiceManager.OpmContractService.GetAll(c => c.IsDeleted == false &&  c.TransTypeId == filter.TransTypeId);
                if (contracts.Succeeded && contracts.Data != null)
                {
                    list.AddRange(contracts.Data.Where(c => c.IsDeleted == false && c.FacilityId == session.FacilityId));
                }

                if (!string.IsNullOrEmpty(filter.Name))
                {
                    list = list.Where(e => e.Name != null && e.Name.ToLower().Contains(filter.Name.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Code))
                {
                    list = list.Where(e => e.Code != null && e.Code.StartsWith(filter.Code)).ToList();
                }

                return PartialView("PopUps/Contracts/_ContractsPopUp", list);
            }
            else
            {
                var contracts = await opmServiceManager.OpmContractService.GetAll();
                if (contracts.Succeeded && contracts.Data != null)
                {
                    return PartialView("PopUps/Contracts/_ContractsPopUp", contracts.Data.Where(c => c.IsDeleted == false && c.FacilityId == session.FacilityId));
                }
            }

            return PartialView("PopUps/Contracts/_ContractsPopUp");
        }


        public async Task<IActionResult> GetprojectNameById(string code)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                var getProject = await pmServiceManager.PMProjectsService.GetAll(a => a.Code == Convert.ToInt64(code));
                if (getProject.Succeeded && getProject.Data != null)
                {
                    if (getProject.Data.Any())
                    {
                        if (session.Language == 1)
                        {
                            return Ok(getProject.Data.Single().Name);
                        }
                        else
                        {
                            return Ok(getProject.Data.Single().Name2 ?? getProject.Data.Single().Name);
                        }

                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetprojectsPopUp(PMProjectsDto filter)
        {
            if (filter != null)
            {
                var list = new List<PMProjectsDto>();
                var projects = await pmServiceManager.PMProjectsService.GetAll();
                if (projects.Succeeded && projects.Data != null)
                {
                    list.AddRange(projects.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(filter.Name))
                {
                    list = list.Where(e => e.Name != null && e.Name.ToLower().Contains(filter.Name.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Code.ToString()))
                {
                    list = list.Where(e => e.Code != null && e.Code.ToString().StartsWith(filter.Code.ToString())).ToList();
                }

                return PartialView("PopUps/Projects/_ProjectsPopUp", list);
            }
            else
            {
                var projects = await pmServiceManager.PMProjectsService.GetAll();
                if (projects.Succeeded && projects.Data != null)
                {
                    return PartialView("PopUps/Projects/_ProjectsPopUp", projects.Data.Where(a => a.IsDeleted == false));
                }
            }
            return PartialView("PopUps/Projects/_ProjectsPopUp");
        }




        public async Task<IActionResult> GetCustomersById(string code, int? idType)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                var getAcc = await mainServiceManager.SysCustomerService.GetAll(a => a.Code == code && a.CusTypeId == idType && a.IsDeleted==false);
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    if (getAcc.Data.Any())
                    {
                        if (session.Language == 1)
                        {
                            return Ok(getAcc.Data.Single().Name);
                        }
                        else
                        {
                            return Ok(getAcc.Data.Single().Name2 ?? getAcc.Data.Single().Name);
                        }

                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetCustomersPopUp(SysCustomerDto filter)
        {
            if (filter != null)
            {
                var list = new List<SysCustomerDto>();
                var accounts = await mainServiceManager.SysCustomerService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.IsDeleted == false));
                }

                if (!string.IsNullOrEmpty(filter.Name))
                {
                    list = list.Where(e => e.Name.ToLower().Contains(filter.Name.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Code))
                {
                    list = list.Where(e => e.Code != null && e.Code.Equals(filter.Code)).ToList();
                }

                if (filter.IdType != null && filter.IdType != 0)
                {
                    list = list.Where(e => e.CusTypeId != null && e.CusTypeId.Equals(filter.IdType)).ToList();
                }

                return PartialView("PopUps/Customer/_CustomerPopUp", list);
            }
            else
            {
                var accounts = await mainServiceManager.SysCustomerService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("PopUps/Customer/_CustomerPopUp", accounts.Data.Where(a => a.IsDeleted == false));
                }
            }

            return PartialView("PopUps/Customer/_CustomerPopUp");

        }
        public async Task<IActionResult> GetSubitemsNameById(string code,long? accGroupId)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                //var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId ==session.FacilityId);
                //var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

                //string GetGroupId = null;
                //if (itemsExpenses.Succeeded)
                //{
                //    GetGroupId += itemsExpenses.Data + ",";

                //}
                //if (itemsIncome.Succeeded)
                //{
                //    GetGroupId += itemsIncome.Data + ",";
                //}
                //var AccGroupId = GetGroupId.Split(',');
                
                var getAcc = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.AccAccountCode == code && a.Isdel == false && a.AccGroupId == accGroupId);
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    if (getAcc.Data.Any())
                    {
                        if (session.GetData<int>("language") == 1)
                        {
                            return Ok(getAcc.Data.Single().AccAccountName);
                        }
                        else
                        {
                            return Ok(getAcc.Data.Single().AccAccountName2);
                        }

                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSubitemsPopUp(AccAccountDto filter)
        {
            await GetDDl();

            if (filter != null)
            {

                var list = new List<AccAccountsSubHelpeVw>();
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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
                 
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString()));
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString())));
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.AccAccountCode))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.StartsWith(filter.AccAccountCode)).ToList();
                }
                if (filter.AccGroupId != null && filter.AccGroupId != 0)
                {
                    list = list.Where(e => e.AccGroupId != null && e.AccGroupId.Equals(filter.AccGroupId)).ToList();
                }
                return PartialView("PopUps/Accounts/_SubitemsPopUp", list);
            }
            else
            {
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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
              
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString()));
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("PopUps/Accounts/_SubitemsPopUp", accounts.Data.Where(a => a.Isdel == false));
                }
            }

            return PartialView("PopUps/Accounts/_SubitemsPopUp");

        }
        public async Task<JsonResult> GetItemsValue(string Code)
        {
            var itemsNameResponse = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountName, x => x.AccAccountCode == Code && x.IsDeleted == false);
            var itemsIdResponse = await gbServiceManager.SubitemsService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == Code && x.IsDeleted == false);
            var itemsId = itemsIdResponse.Data;

            var dataResponse = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.AccAccountId == itemsId && x.Finyear == session.FinYear && x.IsDeleted == false);
            var data = dataResponse.Data;

            decimal AmountInitial = 0;
            decimal AmountTransfersFrom = 0;
            decimal AmountTransfersTo = 0;
            decimal AmountReinforcements = 0;
            decimal AmountLinks = 0;
            decimal LinksFinal = 0;

            decimal InitialLinks = 0;
            decimal AmountTotal = 0;
            decimal AmountDiscounts = 0;
            string additionalValue = itemsNameResponse.Data;

            foreach (var item in data)
            {
                if (item.DocTypeId == 1)
                {
                    AmountInitial += item.Credit;
                }
                else if (item.DocTypeId == 2)
                {
                    AmountTransfersFrom += item.Debit ;
                    AmountTransfersTo += item.Credit ;
                }
                else if (item.DocTypeId == 3)
                {
                    AmountReinforcements += item.Credit ;
                }
                else if (item.DocTypeId == 4)
                {
                    AmountDiscounts += item.Debit ;
                }

                else if (item.DocTypeId == 5)
                {
                    LinksFinal += item.Debit ;
                }
                else if (item.DocTypeId == 8 && item.StatusId==2)
                {
                    InitialLinks += item.Debit;
                }
            }
            AmountLinks = (LinksFinal + InitialLinks);
            AmountTotal = (AmountInitial + AmountTransfersTo + AmountReinforcements) - (AmountDiscounts + AmountTransfersFrom + AmountLinks);
            var result = new { amountInitial = AmountInitial, amountTransfersFrom = AmountTransfersFrom, amountTransfersTo = AmountTransfersTo, amountReinforcements = AmountReinforcements, amountLinks = AmountLinks, amountDiscounts = AmountDiscounts, amountTotal = AmountTotal, additionalValue = additionalValue };
            return Json(result);
        }
        public async Task<IActionResult> LinkById(string code)
        {
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }

                var getAcc = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.FacilityId == session.FacilityId && x.Finyear == session.FinYear && x.IsDeleted == false && x.DocTypeId == 5 && x.MCode == code);
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    if (getAcc.Data.Any())
                    {
                        return Ok(getAcc.Data.Single().Debit);


                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }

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

        [HttpGet]
        public async Task<IActionResult> LinkPopUp(BudgTransactionDetailesVw filter)
        {
            if (filter != null)
            {

                var list = new List<BudgTransactionDetailesVw>();
                var items = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(x => x.FacilityId == session.FacilityId && x.Finyear == session.FinYear && x.IsDeleted == false && x.DocTypeId == 5);
                //var items = await gbServiceManager.BudgTransactionDetaileService.GetAllVW();
                if (items.Succeeded && items.Data != null)
                {
                    list.AddRange(items.Data);


                    if (!string.IsNullOrEmpty(filter.MCode))
                    {
                        list = list.Where(e => e.MCode != null && e.MCode.StartsWith(filter.MCode)).ToList();
                    }

                    return PartialView("PopUps/Links/_LinksPopUp", list);
                }
            }
            else
            {
                var items = await gbServiceManager.BudgTransactionDetaileService.GetAllVW(a => a.IsDeleted == false);
                if (items.Succeeded && items.Data != null)
                {
                    return PartialView("PopUps/Links/_LinksPopUp", items.Data.Where(a => a.IsDeleted == false));
                }
            }

            return PartialView("PopUps/Links/_LinksPopUp");

        }
        public async Task<JsonResult> GetExpensesAmount(string Code)
        {
            try
            {
                decimal? Amount = 0;
                decimal? ExpensesAmount = 0;
                decimal AmountTotal = 0;
                var itemsResponse = await gbServiceManager.BudgTransactionDetaileService.GetOneVW(s => s.MCode == Code && s.IsDeleted == false && s.Finyear == session.FinYear && s.DocTypeId == 8 && s.FacilityId==session.FacilityId);
                if (itemsResponse.Succeeded)
                {
                    var result1 = await gbServiceManager.BudgExpensesLinksService.GetAll(x => x.LinkID == itemsResponse.Data.TId && x.IsDeleted == false);

                    if (result1.Succeeded)
                    {
                        ExpensesAmount = result1.Data.Sum(x => x.Amount);
                    }


                    Amount = itemsResponse.Data.Debit;

                }
                AmountTotal = Amount - ExpensesAmount ?? 0;
                var result = new { amountTotal = AmountTotal, expensesAmount = ExpensesAmount };
                return Json(result);

            }
            catch (Exception)
            {
                var result = new { amountTotal = 0, expensesAmount = 0 };

                return Json(result);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetSubitemsNameById2(string code,long? accGroupId)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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

                var getAcc = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.AccAccountCode == code && a.Isdel == false && a.AccGroupId==accGroupId); if (getAcc.Succeeded && getAcc.Data != null)
                {
                    if (getAcc.Data.Any())
                    {
                        if (session.GetData<int>("language") == 1)
                        {
                            return Ok(getAcc.Data.Single().AccAccountName);
                        }
                        else
                        {
                            return Ok(getAcc.Data.Single().AccAccountName2);
                        }

                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSubitemsPopUp2(AccAccountDto filter)
        {
            if (filter != null)
            {

                var list = new List<AccAccountsSubHelpeVw>();
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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

                 
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.Isdel == false);
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString())));
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.AccAccountCode))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.StartsWith(filter.AccAccountCode)).ToList();
                }

                if (filter.AccGroupId != null && filter.AccGroupId != 0)
                {
                    list = list.Where(e => e.AccGroupId != null && e.AccGroupId.Equals(filter.AccGroupId)).ToList();
                }

                return PartialView("PopUps/Accounts/_SubitemsPopUp2", list);
            }
            else
            {
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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
                
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString()));
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("PopUps/Accounts/_SubitemsPopUp2", accounts.Data.Where(a => a.Isdel == false));
                }
            }

            return PartialView("PopUps/Accounts/_SubitemsPopUp2");

        }


        public async Task<IActionResult> GetSubitemsNameByIdSearch(string code)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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

                var getAcc = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.AccAccountCode == code && a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString()));
                if (getAcc.Succeeded && getAcc.Data != null)
                {
                    if (getAcc.Data.Any())
                    {
                        if (session.GetData<int>("language") == 1)
                        {
                            return Ok(getAcc.Data.Single().AccAccountName);
                        }
                        else
                        {
                            return Ok(getAcc.Data.Single().AccAccountName2);
                        }

                    }
                }

                return Ok("");
            }
            catch (Exception)
            {
                return Ok("");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSubitemsPopUpSearch(AccAccountDto filter)
        {
            await GetDDl();

            if (filter != null)
            {

                var list = new List<AccAccountsSubHelpeVw>();
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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

                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString()));
                if (accounts.Succeeded && accounts.Data != null)
                {
                    list.AddRange(accounts.Data.Where(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString())));
                }

                if (!string.IsNullOrEmpty(filter.AccAccountName))
                {
                    list = list.Where(e => e.AccAccountName != null && e.AccAccountName.ToLower().Contains(filter.AccAccountName.ToLower())).ToList();
                }

                if (!string.IsNullOrEmpty(filter.AccAccountCode))
                {
                    list = list.Where(e => e.AccAccountCode != null && e.AccAccountCode.StartsWith(filter.AccAccountCode)).ToList();
                }
                if (filter.AccGroupId != null && filter.AccGroupId != 0)
                {
                    list = list.Where(e => e.AccGroupId != null && e.AccGroupId.Equals(filter.AccGroupId)).ToList();
                }
                return PartialView("PopUps/Accounts/_SubitemsPopUpSearch", list);
            }
            else
            {
                var itemsExpenses = await accServiceManager.AccFacilityService.Find(s => s.GroupExpenses, x => x.FacilityId == session.FacilityId);
                var itemsIncome = await accServiceManager.AccFacilityService.Find(s => s.GroupIncame, x => x.FacilityId == session.FacilityId);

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

                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll(a => a.Isdel == false && AccGroupId != null && AccGroupId.Contains(a.AccGroupId.ToString()));
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("PopUps/Accounts/_SubitemsPopUpSearch", accounts.Data.Where(a => a.Isdel == false));
                }
            }

            return PartialView("PopUps/Accounts/_SubitemsPopUpSearch");

        }
    }
}
