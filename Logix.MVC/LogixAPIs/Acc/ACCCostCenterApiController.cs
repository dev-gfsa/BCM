using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class ACCCostCenterApiController : BaseAccApiController
    {

        private readonly IAccServiceManager accServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper _session;

        public ACCCostCenterApiController(
            IAccServiceManager accServiceManager,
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
            var chk = await permission.HasPermission(658, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccCostCenterService.GetAllVW(x => x.FlagDelete == false && x.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.CcId);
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
        public async Task<IActionResult> Search(AccCostCenterFilterDto filter)
        {
            var chk = await permission.HasPermission(658, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccCostCenterService.GetAllVW(c => c.FlagDelete == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }
                    if (!string.IsNullOrEmpty(filter.CostCenterCode))
                    {
                        res = res.Where(s => s.CostCenterCode != null && s.CostCenterCode.Equals(filter.CostCenterCode));
                    }

                    if (!string.IsNullOrEmpty(filter.CostCenterName))
                    {
                        res = res.Where(s => s.CostCenterName != null && s.CostCenterName.Contains(filter.CostCenterName) || s.CostCenterName2 != null && s.CostCenterName2.Contains(filter.CostCenterName));
                    }
                    if (!string.IsNullOrEmpty(filter.CostCenterCodeParent))
                    {
                        res = res.Where(s => s.CostCenterCodeParent != null && s.CostCenterCodeParent.Equals(filter.CostCenterCodeParent));
                    }
                    if (!string.IsNullOrEmpty(filter.CostCenterNameParent))
                    {
                        res = res.Where(s => s.CostCenterNameParent != null && s.CostCenterNameParent.Contains(filter.CostCenterNameParent) || s.CostCenterNameParent2 != null && s.CostCenterNameParent2.Contains(filter.CostCenterNameParent));
                    }

                    var final = res.ToList();
                    return Ok(await Result<List<AccCostCenterVws>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccCostCenterVws>.FailAsync($"======= Exp in Search AccCostCenterVws, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("Add")]
        public async Task<IActionResult> Add(AccCostCenterDto obj)
        {
            var chk = await permission.HasPermission(658, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccCostCenterDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                if (!string.IsNullOrEmpty(obj.CostCenterCode))
                {
                    var CostCenterCode = await accServiceManager.AccCostCenterService.GetAll(s => s.CostCenterCode == obj.CostCenterCode && s.FacilityId == _session.FacilityId);
                    if (CostCenterCode.Succeeded)
                    {
                        if (CostCenterCode.Data.Count() > 0)
                        {


                            return Ok(await Result<AccCostCenterDto>.FailAsync(localization.GetMessagesResource("AccountNumberAlready")));

                        }

                    }

                }
                var AccCostCenteritems = await accServiceManager.AccCostCenterService.GetAll();

                long codeAut = 0;
                if (AccCostCenteritems.Succeeded)
                {
                    var filteredItems = AccCostCenteritems.Data.Where(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                    codeAut = filteredItems.Select(t =>
                    {
                        if (!string.IsNullOrEmpty(t.CostCenterCode) && long.TryParse(t.CostCenterCode, out long code))
                        {
                            return code;

                        }
                        else
                        {
                            return 0;
                        }
                    }).DefaultIfEmpty().Max() + 1;
                }

                string code = codeAut.ToString().PadLeft(5, '0');
                obj.CostCenterCode = code;
                obj.FacilityId = _session.FacilityId;
                obj.FinYear = _session.FinYear;

                var add = await accServiceManager.AccCostCenterService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccCostCenterDto>.FailAsync($"======= Exp in Acc AccCostCenter add: {ex.Message}"));
            }
        }
        #endregion "transactions_Add"

        #region "transactions_Update"
        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(AccCostCenterEditDto obj)
        {
            var chk = await permission.HasPermission(658, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccCostCenterEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                obj.FinYear = _session.FinYear;
                var Edit = await accServiceManager.AccCostCenterService.Update(obj);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccCostCenterEditDto>.FailAsync($"======= Exp in Acc Group  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"

        #region "transactions_Delete"
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(658, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await accServiceManager.AccCostCenterService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccCostCenterDto>.FailAsync($"======= Exp in Acc CostCenter  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"

        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(658, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccCostCenterEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccCostCenterService.GetForUpdate<AccCostCenterEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<AccCostCenterEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccCostCenterEditDto>.FailAsync($"====== Exp in GetByIdForEdit Acc CostCenter, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(658, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AcessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccCostCenterDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccCostCenterService.GetOne(s => s.CcId == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;
                    return Ok(await Result<AccCostCenterDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccCostCenterDto>.FailAsync($"====== Exp in GetById Acc CostCenter MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions_GetById"


    }
}
