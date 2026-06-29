using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.OPM;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Domain.ACC;
using Logix.Domain.OPM;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    
    public class OpmServicesTypesController : Controller
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IOPMServiceManager opmServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly IAccServiceManager accServiceManager;

        public OpmServicesTypesController(IMainServiceManager mainServiceManager,
            IOPMServiceManager opmServiceManager,
            IPermissionHelper permission,
            ISessionHelper session,
            IDDListHelper listHelper,
            ILocalizationService localization,
            IAccServiceManager accServiceManager
            )
        {
            this.mainServiceManager = mainServiceManager;
            this.opmServiceManager = opmServiceManager;
            this.permission = permission;
            this.session = session;
            this.listHelper = listHelper;
            this.localization = localization;
            this.accServiceManager = accServiceManager;
        }
        #region "transactions_load"

        public async Task<IActionResult> GetExpenseAccountNameById(string code)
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
        public async Task<IActionResult> GetExpenseAccountsPopUp(AccAccountDto filter)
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

                return PartialView("_ExpenseAccountsPopUp", list);
            }
            else
            {
                var accounts = await accServiceManager.AccAccountService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("_ExpenseAccountsPopUp", accounts.Data.Where(a => a.IsDeleted == false));
                }
            }

            return PartialView("_ExpenseAccountsPopUp");

        }

        public async Task<IActionResult> GetDiscountAccountNameById(string code)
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
        public async Task<IActionResult> GetDiscountAccountsPopUp(AccAccountDto filter)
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

                return PartialView("_DiscountAccountsPopUp", list);
            }
            else
            {
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("_DiscountAccountsPopUp", accounts.Data.Where(a => a.Isdel == false));
                }
            }

            return PartialView("_DiscountAccountsPopUp");

        }

        public async Task<IActionResult> GetDiscountCreditAccountNameById(string code)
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
        public async Task<IActionResult> GetDiscountCreditAccountsPopUp(AccAccountDto filter)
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

                return PartialView("_DiscountCreditAccountsPopUp", list);
            }
            else
            {
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("_DiscountCreditAccountsPopUp", accounts.Data.Where(a => a.Isdel == false));
                }
            }

            return PartialView("_DiscountCreditAccountsPopUp");

        }
        [HttpGet]
        public async Task<IActionResult> GetSalesAccountsPopUp(AccAccountDto filter)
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

                return PartialView("_SalesAccountsPopUp", list);
            }
            else
            {
                var accounts = await accServiceManager.AccAccountsSubHelpeVwService.GetAll();
                if (accounts.Succeeded && accounts.Data != null)
                {
                    return PartialView("_SalesAccountsPopUp", accounts.Data.Where(a => a.Isdel == false));
                }
            }

            return PartialView("_SalesAccountsPopUp");

        }
        
        public async Task<IActionResult> GetSalesAccountNameById(string code)
        {
            try
            {
                //await Task.Delay(TimeSpan.FromMilliseconds(50));
                if (string.IsNullOrEmpty(code))
                {
                    return Ok("");
                }
                var getAcc = await accServiceManager.AccAccountService.GetAll(a => a.AccAccountCode == code);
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
        [NonAction]
        public async Task<DDLViewModel> GetDDl(bool hasDefault = true, string defaultText = "all")
        {
            var ddlvm = new DDLViewModel();
            int lang = session.Language;
            string ParentID = null;

            var service = await opmServiceManager.OpmServicesTypesService.GetAll(x => x.IsDeleted==false &&x.FacilityId==session.FacilityId);
            if (service.Succeeded)
            {
                foreach (var item in service.Data)
                {
                    ParentID += item.ParentId + ",";
                }


            }
            if (ParentID != null)
            {
                var ParentIDAr = ParentID.Split(',');
                var allParentID = await mainServiceManager.SysLookupDataService.GetAll(x => x.CatagoriesId == 565 && x.Isdel == false && !ParentIDAr.Contains(x.Code.ToString()));
                var deParentID = allParentID.Data;
                var DDLParentID = listHelper.GetFromList<long>(deParentID.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Code ?? 0 }), defaultText: defaultText);
                ddlvm.AddList(nameof(DDLParentID), DDLParentID);
            }
          

            ViewData["DDL"] = ddlvm;

            return ddlvm;
        }
        [NonAction]
        public async Task<DDLViewModel> GetDDlWithDefault(OpmServicesTypesEditDto model, bool hasDefault = true, string defaultText ="all")
        {

            try
            {
                if (model == null)
                {
                    return await GetDDl();
                }
                int lang = session.Language;
                var ddlvm = new DDLViewModel();

                var allParentID = await mainServiceManager.SysLookupDataService.GetAll(x => x.CatagoriesId == 565 && x.Isdel == false);
                var deParentID = allParentID.Data;
                var DDLParentID = listHelper.GetFromList<long>(deParentID.Select(s => new DDListItem<long> { Name = lang == 1 ? s.Name : s.Name2 ?? s.Name, Value = s.Code ?? 0 }), selectedValue: model.ParentId ?? 0, defaultText: defaultText);
                ddlvm.AddList(nameof(DDLParentID), DDLParentID);
                ViewData["DDL"] = ddlvm;

                return ddlvm;
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");

                throw;
            }
        }
        [HttpGet]
        public async Task<ActionResult> Index(OpmServicesTypesDto filter)
        {
            var chk = await permission.HasPermission(2010, PermissionType.Show);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(hasDefault: true, defaultText: "choose");

            var model = new SearchVM<OpmServicesTypesDto, OpmServicesTypesVW>(filter, new List<OpmServicesTypesVW>());

            try
            {
                var items = await opmServiceManager.OpmServicesTypesService.GetAllVW();
                if (items.Succeeded)
                {
                    var res = items.Data.Where(p => p.IsDeleted == false && p.FacilityId == session.FacilityId).OrderBy(s => s.Id).AsQueryable();

                 
                    if (!string.IsNullOrEmpty(filter.ServiceName))
                        res = res.Where(r => (r.ServiceName != null && r.ServiceName.Contains(filter.ServiceName) || (r.ServiceName2 != null && r.ServiceName2.ToLower().Contains(filter.ServiceName.ToLower()))));

                    model.ListModel = res.ToList();
                    if (!model.ListModel.Any())
                        TempData.AddSuccessMessage($"{localization.GetResource1("NosearchResult")}");
                    return View("Index", model);
                }
                TempData.AddErrorMessage($"{items.Status.message}");
                return View("Index", model);
            }
            catch (Exception ex)
            {
                TempData.AddErrorMessage($"{ex.Message}");
                return View("Index", model);
            }
        }
        #endregion "transactions_load"

        #region "transactions"

        #region "transactions_ADD"
        public async Task<ActionResult> Add()
        {
            var chk = await permission.HasPermission(2010, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }
            await GetDDl(hasDefault: true, defaultText: "choose");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Add(OpmServicesTypesDto obj)
        {
           
            if (!ModelState.IsValid)
                return View(obj);
            await GetDDl(hasDefault: true, defaultText: "choose");
            try
            {
                //------------------------------------------------حساب الايراد
                var RevenueAccountId = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.RevenueAccountCode && x.IsDeleted == false);
                if (RevenueAccountId.Succeeded)
                {
                    obj.RevenueAccountId = RevenueAccountId.Data;
                }
                //--------------------------حساب المصروف
                var ExpenseAccountid = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.ExpenseAccountCode && x.IsDeleted == false);
                if (ExpenseAccountid.Succeeded)
                {
                    obj.ExpenseAccountId = ExpenseAccountid.Data;
                }
                //------------------------------------------------حساب الخصم المسموح به
                var DiscountAccountid = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.DiscountAccountCode && x.IsDeleted == false);
                if (DiscountAccountid.Succeeded)
                {
                    obj.DiscountAccountId = DiscountAccountid.Data;
                }
                //------------------------------------------------حساب الخصم المكتسب
                var DiscountCreditAccountId = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.DiscountCreditAccountCode && x.IsDeleted == false);
                if (DiscountCreditAccountId.Succeeded)
                {
                    obj.DiscountCreditAccountId = DiscountCreditAccountId.Data;
                }
                //------------------------------------------------حساب مردود المبيعات
                var SalesReturnsAccountId = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.SalesReturnsAccountCode && x.IsDeleted == false );
                if (SalesReturnsAccountId.Succeeded)
                {
                    obj.SalesReturnsAccountId = SalesReturnsAccountId.Data;
                }
                //var items = await opmServiceManager.OpmServicesTypesService.GetAll(x => x.FacilityId == session.FacilityId && x.IsDeleted == false && x.ParentId==obj.ParentId);
                var items = await opmServiceManager.OpmServicesTypesService.GetAll(x => x.FacilityId == session.FacilityId && x.IsDeleted == false);

                long? codeAut = 0;
                if (items.Succeeded)
                {
                    var filteredItems = items.Data;
                    var maxCode = filteredItems.MaxBy(t => t.Code);
                    codeAut = (maxCode?.Code ?? 0) + 1;
                }

                obj.Code = codeAut;
                obj.ServiceName2 = obj.ServiceName;
                obj.StatusId = 1;
                var add = await opmServiceManager.OpmServicesTypesService.Add(obj);
                if (add.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction("Add");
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

        #endregion "transactions_Add"
        #region "transactions_Update"
        public async Task<ActionResult> Edit(string encId)
        {

            try
            {
                var chk = await permission.HasPermission(2010, PermissionType.Edit);
                if (!chk)
                {
                    return View("AccessDenied");
                }

                if (string.IsNullOrEmpty(encId))
                {
                    await GetDDl(hasDefault: true, defaultText: "choose");
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInUpdate")}");
                    return RedirectToAction(nameof(Index));
                }
                await GetDDl(hasDefault: true, defaultText: "choose");
                long Id = EncryptionHelper.Decrypt<long>(encId);
                int lang = session.Language;

                var getItem = await opmServiceManager.OpmServicesTypesService.GetForUpdate<OpmServicesTypesEditDto>(Id);
                if (getItem.Succeeded)
                {
                    var ExpenseAccount = await accServiceManager.AccAccountService.GetById(getItem.Data.ExpenseAccountId ?? 0);
                    if (ExpenseAccount.Succeeded)
                    {

                        getItem.Data.ExpenseAccountCode = ExpenseAccount.Data.AccAccountCode;
                        if (lang == 1)
                        {
                            getItem.Data.ExpenseAccountName = ExpenseAccount.Data.AccAccountName;
                        }
                        else
                        {
                            getItem.Data.ExpenseAccountName = ExpenseAccount.Data.AccAccountName2;
                        }

                    }
                    //-----------------------------------------
                    var RevenueAccount = await accServiceManager.AccAccountService.GetById(getItem.Data.RevenueAccountId ?? 0);
                    if (RevenueAccount.Succeeded)
                    {

                        getItem.Data.RevenueAccountCode = RevenueAccount.Data.AccAccountCode;
                        if (lang == 1)
                        {
                            getItem.Data.RevenueAccountName = RevenueAccount.Data.AccAccountName;
                        }
                        else
                        {
                            getItem.Data.RevenueAccountName = RevenueAccount.Data.AccAccountName2;
                        }

                    }
                    //-----------------------------------------
                    var DiscountAccount = await accServiceManager.AccAccountService.GetById(getItem.Data.DiscountAccountId ?? 0);
                    if (DiscountAccount.Succeeded)
                    {

                        getItem.Data.DiscountAccountCode = DiscountAccount.Data.AccAccountCode;
                        if (lang == 1)
                        {
                            getItem.Data.DiscountAccountName = DiscountAccount.Data.AccAccountName;
                        }
                        else
                        {
                            getItem.Data.DiscountAccountName = DiscountAccount.Data.AccAccountName2;
                        }

                    }
                    //-----------------------------------------
                    var DiscountCreditAccount = await accServiceManager.AccAccountService.GetById(getItem.Data.DiscountCreditAccountId ?? 0);
                    if (DiscountCreditAccount.Succeeded)
                    {

                        getItem.Data.DiscountCreditAccountCode = DiscountCreditAccount.Data.AccAccountCode;
                        if (lang == 1)
                        {
                            getItem.Data.DiscountCreditAccountName = DiscountCreditAccount.Data.AccAccountName;
                        }
                        else
                        {
                            getItem.Data.DiscountCreditAccountName = DiscountCreditAccount.Data.AccAccountName2;
                        }

                    }
                    //-----------------------------------------
                    var SalesReturnsAccount = await accServiceManager.AccAccountService.GetById(getItem.Data.SalesReturnsAccountId ?? 0);
                    if (SalesReturnsAccount.Succeeded)
                    {

                        getItem.Data.SalesReturnsAccountCode = SalesReturnsAccount.Data.AccAccountCode;
                        if (lang == 1)
                        {
                            getItem.Data.SalesReturnsAccountName = SalesReturnsAccount.Data.AccAccountName;
                        }
                        else
                        {
                            getItem.Data.SalesReturnsAccountName = SalesReturnsAccount.Data.AccAccountName2;
                        }

                    }
                    var ddl = await GetDDlWithDefault(getItem.Data);
                    return View(getItem.Data);
                }
                
                await GetDDl(hasDefault: true, defaultText: "choose");
                TempData.AddErrorMessage($"{getItem.Status.message}");
                return View(nameof(Index));
            }
            catch (Exception ex)
            {
                await GetDDl(hasDefault: true, defaultText: "choose");
                TempData.AddErrorMessage($"{ex.Message}");
                return View(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(OpmServicesTypesEditDto obj)
        {
            Console.WriteLine("in else of isValid --------------");
            ModelState.AsEnumerable().ToList().ForEach(
                x => Console.WriteLine("KEY: {0} , VALUE: {1}", x.Key, ModelState.GetValidationState(x.Key).ToString()));
           
            if (!ModelState.IsValid)
            {
                await GetDDl(hasDefault: true, defaultText: "choose");
                return View(obj);
            }


            //------------------------------------------------حساب الايراد
            var RevenueAccountId = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.RevenueAccountCode && x.IsDeleted == false);
            if (RevenueAccountId.Succeeded)
            {
                obj.RevenueAccountId = RevenueAccountId.Data;
            }
            //--------------------------حساب المصروف
            var ExpenseAccountid = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.ExpenseAccountCode && x.IsDeleted == false);
            if (ExpenseAccountid.Succeeded)
            {
                obj.ExpenseAccountId = ExpenseAccountid.Data;
            }
            //------------------------------------------------حساب الخصم المسموح به
            var DiscountAccountid = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.DiscountAccountCode && x.IsDeleted == false);
            if (DiscountAccountid.Succeeded)
            {
                obj.DiscountAccountId = DiscountAccountid.Data;
            }
            //------------------------------------------------حساب الخصم المكتسب
            var DiscountCreditAccountId = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.DiscountCreditAccountCode && x.IsDeleted == false);
            if (DiscountCreditAccountId.Succeeded)
            {
                obj.DiscountCreditAccountId = DiscountCreditAccountId.Data;
            }
            //------------------------------------------------حساب مردود المبيعات
            var SalesReturnsAccountId = await accServiceManager.AccAccountService.GetOne(s => s.AccAccountId, x => x.AccAccountCode == obj.SalesReturnsAccountCode && x.IsDeleted == false);
            if (SalesReturnsAccountId.Succeeded)
            {
                obj.SalesReturnsAccountId = SalesReturnsAccountId.Data;
            }
            try
            {
                obj.StatusId = 1;
                obj.FacilityId=session.FacilityId;
                obj.IsDeleted = false;
                var update = await opmServiceManager.OpmServicesTypesService.Update(obj);
                if (update.Succeeded)
                {
                    TempData.AddSuccessMessage("success");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    await GetDDl(hasDefault: true, defaultText: "choose");
                    TempData.AddErrorMessage($"{update.Status.message}");
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                await GetDDl(hasDefault: true, defaultText: "choose");
                TempData.AddErrorMessage($"{ex.Message}");
                return View(obj);
            }
        }
        #endregion "transactions_Update"

        #region "transactions_Delete"
        public async Task<IActionResult> Delete(int Id = 0)
        {
            try
            {
                var chk = await permission.HasPermission(2010, PermissionType.Delete);
                if (!chk)
                    return View("AccessDenied");

                if (Id == 0)
                {
                    TempData.AddErrorMessage($"{localization.GetMessagesResource("NoIdInDelete")}");
                    return RedirectToAction(nameof(Index));
                }

                var delete = await opmServiceManager.OpmServicesTypesService.Remove(Id);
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
        #endregion "transactions_Delete"

        #endregion "transactions"


    }
}
