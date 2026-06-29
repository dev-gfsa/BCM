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
using System.Globalization;

namespace Logix.MVC.LogixAPIs.Acc
{
    public class AccJournalApiController : BaseAccApiController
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

        public AccJournalApiController(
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
            var chk = await permission.HasPermission(69, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccJournalMasterService.GetAllVW(x => x.FlagDelete == false && x.FacilityId == _session.FacilityId &&x.DocTypeId==3 &&x.FinYear==_session.FinYear);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.JId);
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
        public async Task<IActionResult> Search(AccJournalMasterfilterDto filter)
        {
            var chk = await permission.HasPermission(69, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccJournalMasterService.GetAllVW(x =>  x.FacilityId == _session.FacilityId && x.DocTypeId == 3 && x.FinYear == _session.FinYear);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items.Data.Where(x=>x.FlagDelete==false));
                    }
                    
                    if (filter.CostCenterCode!=null || filter.Debit>0 || filter.Credit > 0 || filter.AccountCode != null || filter.AccountName!=null || filter.Description!=null)
                    {
                        var details = await accServiceManager.AccJournalDetaileService.GetAllVW(x=>x.FlagDelete==false);
                        if (filter.CostCenterCode != null)
                        {

                            res = res.Where(s => details.Data.Any(d => d.JId == s.JId && d.CostCenterCode!=null && d.CostCenterCode == filter.CostCenterCode));

                        }
                        if (filter.CostcenterName != null)
                        {
                            res = res.Where(s => details.Data.Any(d => d.JId == s.JId && d.CostCenterName != null && d.CostCenterName.Contains(filter.CostcenterName)));

                        }

                        if (filter.Debit > 0)
                        {
                            res = res.Where(s => details.Data.Any(d => d.JId == s.JId && d.Debit == filter.Debit));


                        }
                        if (filter.Credit > 0)
                        {
                            res = res.Where(s => details.Data.Any(d => d.JId == s.JId && d.Credit == filter.Credit));


                        }
                        if (filter.AccountCode != null)
                        {
                            res = res.Where(s => details.Data.Any(d => d.JId == s.JId && d.AccAccountCode!=null && d.AccAccountCode == filter.AccountCode));

                        }
                        if (filter.AccountName != null)
                        {
                            res = res.Where(s => details.Data.Any(d => d.JId == s.JId && d.AccAccountName != null && d.AccAccountName.Contains(filter.AccountName)));

                        }
                        if (filter.Description != null)
                        {
                            res = res.Where(s => details.Data.Any(d => d.JId == s.JId  && d.Description.Contains(filter.Description)));

                        }




                    }


                    if (filter.StatusId != null && filter.StatusId > 0)
                    {
                        if (filter.StatusId == 1)
                        {
                            res = res.Where(s => s.StatusId.Equals(2));

                        }
                        else if (filter.StatusId == 2)
                        {
                            res = res.Where(s => s.StatusId.Equals(1));
                        }
                        else if (filter.StatusId == 3)
                        {
                            res = res.Where(s => s.FlagDelete == true);
                        }
                        else if (filter.StatusId == 4)
                        {
                            string StatusId = "1,2";
                            res = res.Where(s => StatusId.Contains(s.StatusId.ToString()));
                        }
                        else if (filter.StatusId == 5)
                        {
                            res = res.Where(s => s.StatusId.Equals(0));
                        }
                    }

                    if (filter.PeriodId != null && filter.PeriodId > 0)
                    {
                        res = res.Where(s => s.PeriodId.Equals(filter.PeriodId));
                    }

                    if (filter.JCode != null)

                    {

                        res = res.Where(s => s.JCode != null && s.JCode.CompareTo(filter.JCode) >= 0 && s.JCode != null && s.JCode.CompareTo(filter.JCode2) <= 0);

                    }


                    

                    if (filter.JDateGregorian != null)
                    {
                        DateTime startDate = DateTime.ParseExact(filter.JDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.JDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) >= startDate);
                    }

                    if (filter.JDateGregorian2 != null)
                    {
                        DateTime endDate = DateTime.ParseExact(filter.JDateGregorian2, "yyyy/MM/dd", CultureInfo.InvariantCulture);
                        res = res.Where(s => DateTime.ParseExact(s.JDateGregorian, "yyyy/MM/dd", CultureInfo.InvariantCulture) <= endDate);
                    }

                    if (filter.CreatedBy != null && filter.CreatedBy > 0)
                    {
                        res = res.Where(s => s.InsertUserId.Equals(filter.CreatedBy));
                    }




                    var final = res.ToList();
                    return Ok(await Result<List<AccJournalMasterVw>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccJournalMasterVw>.FailAsync($"======= Exp in Search AccJournalMasterVw, MESSAGE: {ex.Message}"));
            }
        }
        #endregion "transactions"

        #region "transactions_ADD"
        [HttpPost("Add")]
        public async Task<IActionResult> Add(AccJournalMasterDtoVW obj)
        {
            var chk = await permission.HasPermission(69, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccJournalMasterDtoVW>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                obj.AccJournalMasterDto.FacilityId= _session.FacilityId;
                var add = await accServiceManager.AccJournalMasterService.AddDetaile(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccJournalMasterDtoVW>.FailAsync($"======= Exp in Acc Journal add: {ex.Message}"));
            }
        }
        #endregion "transactions_Add"

        //#region "transactions_Update"
        //[HttpPost("Edit")]
        //public async Task<IActionResult> Edit(AccBankEditDto obj)
        //{
        //    var chk = await permission.HasPermission(69, PermissionType.Edit);
        //    if (!chk)
        //    {
        //        return Ok(await Result.AccessDenied("AccessDenied"));
        //    }
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return Ok(await Result<AccBankEditDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
        //        }

        //        var Edit = await accServiceManager.AccBankService.Update(obj);
        //        return Ok(Edit);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result<AccBankEditDto>.FailAsync($"======= Exp in Acc AccBank  edit: {ex.Message}"));
        //    }
        //}

        //#endregion "transactions_Update"

        #region "transactions_Delete"
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(69, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var add = await accServiceManager.AccJournalMasterService.Remove(Id);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccJournalMasterDto>.FailAsync($"======= Exp in Acc Journal  Delete: {ex.Message}"));
            }
        }
        #endregion "transactions_Delete"

        #region "transactions_GetById"

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(69, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccJournalMasterEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccJournalMasterService.GetForUpdate<AccJournalMasterEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;



                    return Ok(await Result<AccJournalMasterEditDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccJournalMasterEditDto>.FailAsync($"====== Exp in GetByIdForEdit Acc Journal, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(69, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AcessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<AccJournalMasterDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await accServiceManager.AccJournalMasterService.GetOne(s => s.JId == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;
                    return Ok(await Result<AccJournalMasterDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccJournalMasterDto>.FailAsync($"====== Exp in GetById Acc Journal, MESSAGE: {ex.Message}"));
            }
        }
    


    

        #endregion "transactions_GetById"


    }
}

