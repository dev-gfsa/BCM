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
using Microsoft.IdentityModel.Tokens;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class SysVatGroupApiController : BaseAccApiController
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

        public SysVatGroupApiController(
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

        #region "transactions_load"

        #endregion "transactions_load"

        #region "transactions"


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(765, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await mainServiceManager.SysVatGroupService.GetAll(x=>x.IsDeleted==false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.VatId);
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
        public async Task<IActionResult> Search(SysVatGroupFilterDto filter)
        {
            var chk = await permission.HasPermission(765, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await mainServiceManager.SysVatGroupService.GetAllVW(c => c.IsDeleted == false && c.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                  

                    if (!string.IsNullOrEmpty(filter.VatName))
                    {
                        res = res.Where(s => s.VatName != null && s.VatName.Contains(filter.VatName));
                    }
                    if (filter.VatRate != null && filter.VatRate > 0)
                    {
                        res = res.Where(s => s.VatRate.Equals(filter.VatRate));
                    }

                    var final = res.ToList();
                    return Ok(await Result<List<SysVatGroupVw>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysVatGroupVw>.FailAsync($"======= Exp in Search SysVATGroupVW, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("Add")]
        public async Task<IActionResult> Add(SysVatGroupDto obj)
        {
            var chk = await permission.HasPermission(765, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<SysVatGroupDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
               
                long SalesVATAccountID = 0;
                long PurchasesVATAccountID = 0;
                if (!string.IsNullOrEmpty(obj.SalesVatAccountCode))
                {
                    var SalesVatAccount = await accServiceManager.AccAccountService.GetOne(x=>x.AccAccountId,s=>s.AccAccountCode== obj.SalesVatAccountCode);

                    SalesVATAccountID = SalesVatAccount.Data;

                 }

                if (!string.IsNullOrEmpty(obj.PurchasesVatAccountCode))
                {
                    var PurchasesVAT = await accServiceManager.AccAccountService.GetOne(x => x.AccAccountId, s => s.AccAccountCode == obj.PurchasesVatAccountCode);

                    PurchasesVATAccountID = PurchasesVAT.Data;
                    
                }
                obj.SalesVatAccountId = SalesVATAccountID;
                obj.PurchasesVatAccountId = PurchasesVATAccountID;
                obj.FacilityId = _session.FacilityId;
                var add = await mainServiceManager.SysVatGroupService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysVatGroupDto>.FailAsync($"======= Exp in Acc SysVatGroupDto  add: {ex.Message}"));
            }
        }
        #endregion "transactions_Add"

        #region "transactions_Update"

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(SysVatGroupEditDto obj)
        {
            var chk = await permission.HasPermission(765, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<SysVatGroupEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                long SalesVATAccountID = 0;
                long PurchasesVATAccountID = 0;
                if (!string.IsNullOrEmpty(obj.SalesVatAccountCode))
                {
                    var SalesVatAccount = await accServiceManager.AccAccountService.GetOne(x => x.AccAccountId, s => s.AccAccountCode == obj.SalesVatAccountCode);

                    SalesVATAccountID = SalesVatAccount.Data;

                }

                if (!string.IsNullOrEmpty(obj.PurchasesVatAccountCode))
                {
                    var PurchasesVAT = await accServiceManager.AccAccountService.GetOne(x => x.AccAccountId, s => s.AccAccountCode == obj.PurchasesVatAccountCode);

                    PurchasesVATAccountID = PurchasesVAT.Data;

                }
                obj.SalesVatAccountId = SalesVATAccountID;
                obj.PurchasesVatAccountId = PurchasesVATAccountID;

                var Edit = await mainServiceManager.SysVatGroupService.Update(obj);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysVatGroupEditDto>.FailAsync($"======= Exp in Acc Group  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"


        #region "transactions_Delete"
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(765, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await mainServiceManager.SysVatGroupService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysVatGroupDto>.FailAsync($"======= Exp in Acc VatGroup  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"

        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(765, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<SysVatGroupEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await mainServiceManager.SysVatGroupService.GetForUpdate<SysVatGroupEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<SysVatGroupEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysVatGroupEditDto>.FailAsync($"====== Exp in GetByIdForEdit  Sys VatGroup, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(765, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AcessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<SysVatGroupDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await mainServiceManager.SysVatGroupService.GetOne(s => s.VatId == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;
                    return Ok(await Result<SysVatGroupDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysVatGroupDto>.FailAsync($"====== Exp in GetById Sys VatGroup, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions_GetById"

    }
}
