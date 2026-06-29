using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class AccTypesExpensesApiController : BaseAccApiController
    {

        private readonly IAccServiceManager accServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper _session;

        public AccTypesExpensesApiController(
            IAccServiceManager accServiceManager,
              IMainServiceManager mainServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
             ILocalizationService localization
            , ISessionHelper session
            )
        {
            this.accServiceManager = accServiceManager;
            this.mainServiceManager = mainServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            this.localization = localization;
            this._session = session;
        }



        #region "transactions"


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(1715, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccPettyCashExpensesTypeService.GetAllVW(x => x.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.Id);
                    return Ok(items);
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(AccPettyCashExpensesTypeFilterDto filter)
        {
            var chk = await permission.HasPermission(1715, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccPettyCashExpensesTypeService.GetAllVW(x => x.IsDeleted == false && x.FacilityId== _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                   

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(s => s.Name != null && s.Name.Contains(filter.Name));
                    }

                    if (!string.IsNullOrEmpty(filter.Name2))
                    {
                        res = res.Where(s => s.Name2 != null && s.Name2.Contains(filter.Name2));
                    }

                    var final = res.ToList();
                    return Ok(await Result<List<AccPettyCashExpensesTypeVw>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccPettyCashExpensesTypeVw>.FailAsync($"======= Exp in Search AccBankVw, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("Add")]
        public async Task<IActionResult> Add(AccPettyCashExpensesTypeDto obj)
        {
            var chk = await permission.HasPermission(1715, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccPettyCashExpensesTypeDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                long AccountID = 0;
                if (obj.LinkAccounting==true)
                {
                    var getAccount = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.AccAccountId, s => s.AccAccountCode == obj.AccAccountCode && s.FacilityId==_session.FacilityId && s.IsSub==false &&s.IsActive==true) ;

                    AccountID = getAccount.Data;

                }

                obj.AccAccountId = AccountID;   


                obj.FacilityId =(int)_session.FacilityId;
                var add = await accServiceManager.AccPettyCashExpensesTypeService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccPettyCashExpensesTypeDto>.FailAsync($"======= Exp in Acc Acc PettyCash ExpensesType   add: {ex.Message}"));
            }
        }
        #endregion "transactions_Add"

        #region "transactions_Update"

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(AccPettyCashExpensesTypeEditDto obj)
        {
            var chk = await permission.HasPermission(1715, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccPettyCashExpensesTypeEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                long AccountID = 0;
                if (obj.LinkAccounting == true)
                {
                    var getAccount = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.AccAccountId, s => s.AccAccountCode == obj.AccAccountCode && s.FacilityId == _session.FacilityId && s.IsSub == false && s.IsActive == true);

                    AccountID = getAccount.Data;

                }

                obj.AccAccountId = AccountID;


                obj.FacilityId = (int)_session.FacilityId;

                var Edit = await accServiceManager.AccPettyCashExpensesTypeService.Update(obj);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccPettyCashExpensesTypeEditDto>.FailAsync($"======= Exp in Acc PettyCash ExpensesType  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"

        #region "transactions_Delete"

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(1715, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await accServiceManager.AccPettyCashExpensesTypeService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccPettyCashExpensesTypeDto>.FailAsync($"======= Exp in Acc PettyCash Expenses Type Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"


        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1715, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccPettyCashExpensesTypeEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccPettyCashExpensesTypeService.GetForUpdate<AccPettyCashExpensesTypeEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<AccPettyCashExpensesTypeEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccPettyCashExpensesTypeEditDto>.FailAsync($"====== Exp in GetByIdForEdit  Acc PettyCash ExpensesType , MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1715, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AcessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccPettyCashExpensesTypeDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccPettyCashExpensesTypeService.GetOne(s => s.Id == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;
                    return Ok(await Result<AccPettyCashExpensesTypeDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccPettyCashExpensesTypeDto>.FailAsync($"====== Exp in GetById Acc PettyCash ExpensesType, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions_GetById"
    }
}