using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class ACCFinancialYearApiController : BaseAccApiController
    {
        private readonly IAccServiceManager accServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper _session;
        private readonly ILocalizationService localization;
        public ACCFinancialYearApiController(
            IAccServiceManager accServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
              ISessionHelper session,

             ILocalizationService localization
            )
        {
            this.accServiceManager = accServiceManager;
            this._exportService = exportService;
            this.permission = permission;
            this.env = env;
            this.filesHelper = filesHelper;
            this.listHelper = listHelper;
            _session = session;
            this.localization = localization;
        }
        #region "transactions"


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(65, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccFinancialYearService.GetAll(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.FinYear);
                    return Ok(items);
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("AccFinancialYearAdd")]
        public async Task<IActionResult> Add(AccFinancialYearDto obj)
        {
            var chk = await permission.HasPermission(65, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFinancialYearDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                obj.FacilityId = _session.FacilityId;
                var add = await accServiceManager.AccFinancialYearService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFinancialYearDto>.FailAsync($"======= Exp in Acc Financial Year  add: {ex.Message}"));
            }
        }
        #endregion "transactions_Add"

        #region "transactions_Update"
        [HttpPost("AccFinancialYearEdit")]
        public async Task<IActionResult> Edit(AccFinancialYearEditDto obj)
        {
            var chk = await permission.HasPermission(65, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFinancialYearEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                var Edit = await accServiceManager.AccFinancialYearService.Update(obj);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFinancialYearEditDto>.FailAsync($"======= Exp in Acc Financial Year  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"
        #region "transactions_Delete"
        [HttpPost("AccFinancialYearDelete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(65, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await accServiceManager.AccFinancialYearService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFinancialYearDto>.FailAsync($"======= Exp in Acc Financial Year  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"
        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(65, PermissionType.Show);
                if (!chk)
                {
                    return BadRequest(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccFinancialYearEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccFinancialYearService.GetForUpdate<AccFinancialYearEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<AccFinancialYearEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFinancialYearEditDto>.FailAsync($"====== Exp in GetByIdForEdit AccFinancialYearEditDto, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(65, PermissionType.Show);
                if (!chk)
                {
                    return BadRequest(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccFinancialYearDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccFinancialYearService.GetOne(s => s.FinYear == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;

                   

                    return Ok(await Result<AccFinancialYearDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFinancialYearDto>.FailAsync($"====== Exp in GetById AccFinancialYearEditDto, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions_GetById"
    }
}
