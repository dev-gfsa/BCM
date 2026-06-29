using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.MVC.Helpers;
using Logix.MVC.Services.ExportService;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class AccRequestApiController : BaseAccApiController
    {

        private readonly IAccServiceManager accServiceManager;
        private readonly IExportService _exportService;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IFilesHelper filesHelper;
        private readonly IDDListHelper listHelper;
        private readonly ILocalizationService localization;
        private readonly ISysConfigurationHelper configurationHelper;
        private readonly ISessionHelper _session;

        public AccRequestApiController(
            IAccServiceManager accServiceManager,
            IExportService exportService,
            IPermissionHelper permission,
             IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            IFilesHelper filesHelper,
            IDDListHelper listHelper,
             ILocalizationService localization
             , ISysConfigurationHelper configurationHelper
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
            this.configurationHelper = configurationHelper;
            this._session = session;
        }
        #region "transactions"


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(641, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccRequestService.GetAllVW(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.TransTypeId==1);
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
        public async Task<IActionResult> Search(AccRequestFilterDto filter)
        {
            var chk = await permission.HasPermission(641, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccRequestService.GetAllVW(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.TransTypeId == 1);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    if (filter.AppCode != null && filter.AppCode > 0)
                    {
                        res = res.Where(s => s.AppCode != null && s.AppCode.Equals(filter.AppCode));

                    }
                    if (filter.Amount != null && filter.Amount > 0)
                    {
                        res = res.Where(s => s.Amount != null && s.Amount.Equals(filter.Amount));

                    }
                      if (filter.BranchId != null && filter.BranchId > 0)
                    {
                        res = res.Where(s => s.BranchId != null && s.BranchId.Equals(filter.BranchId));

                    }



                    if (!string.IsNullOrEmpty(filter.AccAccountCode))
                    {
                        if (filter.ReferenceTypeId==1)
                        {
                            res = res.Where(s => s.AccountCode != null && s.AccountCode.Equals(filter.AccAccountCode));


                        }
                        else
                        {
                            res = res.Where(s => s.RefraneCode != null && s.RefraneCode.Equals(filter.AccAccountCode));

                        }
                    }

                    if (!string.IsNullOrEmpty(filter.AccAccountName))
                    {
                        res = res.Where(s => s.AccountName != null && s.AccountName.Contains(filter.AccAccountName)|| s.AccountName != null && s.AccountName.Contains(filter.AccAccountName));
                    }

            
                    if (filter.StartDate != null)
                    {
                        DateTime startDate = DateTime.ParseExact(filter.StartDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.AppDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                    }

                    if (filter.EndDate != null)
                    {
                        DateTime endDate = DateTime.ParseExact(filter.EndDate, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.AppDate, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
                    }

                    if (filter.TypeId != null && filter.TypeId > 0)
                    {
                        res = res.Where(s => s.TypeId != null && s.TypeId.Equals(filter.TypeId));

                    }
                    if (filter.StatusId != null && filter.StatusId > 0)
                    {
                        res = res.Where(s => s.StatusId != null && s.StatusId.Equals(filter.StatusId));

                    }
                    var final = res.ToList();
                    return Ok(await Result<List<AccRequestVw>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccRequestVw>.FailAsync($"======= Exp in Search AccAccountsVw, MESSAGE: {ex.Message}"));
            }
        }


        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("Add")]
        public async Task<IActionResult> Add(AccRequestPaymentDto obj)
        {
            var chk = await permission.HasPermission(641, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccRequestPaymentDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
          

                var add = await accServiceManager.AccRequestService.AddPaymentDecision(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccRequestPaymentDto>.FailAsync($"======= Exp in Acc Request  add: {ex.Message}"));
            }
        }

        #endregion "transactions_Add"

        #region "transactions_Update"
        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(AccRequestEditDto obj)
        {
            var chk = await permission.HasPermission(641, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccRequestEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }


              
                var Edit = await accServiceManager.AccRequestService.Update(obj);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccRequestEditDto>.FailAsync($"======= Exp in Acc Request edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"

        #region "transactions_Delete"
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(641, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await accServiceManager.AccRequestService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccRequestPaymentDto>.FailAsync($"======= Exp in Acc Request  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"

        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(641, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccRequestPaymentEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccRequestService.GetForUpdate<AccRequestPaymentEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<AccRequestPaymentEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccRequestPaymentEditDto>.FailAsync($"====== Exp in GetByIdForEdit Acc Request, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(641, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AcessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccRequestDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccRequestService.GetOne(s => s.Id == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;
                    return Ok(await Result<AccRequestDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccRequestDto>.FailAsync($"====== Exp in GetById Acc Request, MESSAGE: {ex.Message}"));
            }
        }

    
        #endregion "transactions_GetById"
    }
}
