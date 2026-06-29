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
    public class AccProfileApiController : BaseAccApiController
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

        public AccProfileApiController(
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
            var chk = await permission.HasPermission(66, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await accServiceManager.AccFacilityService.GetAllVW();
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    res = res.OrderBy(e => e.FacilityId);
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

        #region "transactions_Update"
        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(AccFacilityProfileDto obj)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateProfileEdit(obj);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Facility  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Update"


        #region "transactions_UpdateCash"
        [HttpPost("EditCash")]
        public async Task<IActionResult> EditCash(long ID, string AccountCash)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountCashId = 0;
                if (string.IsNullOrEmpty(AccountCash))
                {
                    var AccountCashdata = await accServiceManager.AccAccountsGroupsFinalVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCash);

                    AccountCashId = AccountCashdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountCashId, 1);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateCash"

        #region "transactions_UpdateChequ"
        [HttpPost("EditChequ")]
        public async Task<IActionResult> EditChequ(long ID, string AccountChequ)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountChequId = 0;
                if (string.IsNullOrEmpty(AccountChequ))
                {
                    var AccountChequdata = await accServiceManager.AccAccountsGroupsFinalVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountChequ);

                    AccountChequId = AccountChequdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountChequId, 2);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateChequ"

        #region "transactions_UpdateSupplier"
        [HttpPost("EditSupplier")]
        public async Task<IActionResult> EditSupplier(long ID, string SupplierCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long SupplierId = 0;
                if (string.IsNullOrEmpty(SupplierCode))
                {
                    var Supplierdata = await accServiceManager.AccAccountsGroupsFinalVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == SupplierCode);

                    SupplierId = Supplierdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, SupplierId, 3);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateSupplier"

        #region "transactions_UpdateChqunderco"
        [HttpPost("EditChqunderco")]
        public async Task<IActionResult> EditChqunderco(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive==true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 4);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateSupplier"

        #region "transactions_UpdateCostsales"
        [HttpPost("EditCostsales")]
        public async Task<IActionResult> EditCostsales(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 5);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateCostsales"

        #region "transactions_UpdateSalesprofits"
        [HttpPost("EditSalesprofits")]
        public async Task<IActionResult> EditSalesprofits(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 6);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateSalesprofits"

        #region "transactions_UpdateSales"

        [HttpPost("EditSales")]
        public async Task<IActionResult> EditSales(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 7);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateSales"


        #region "transactions_UpdateAccountMerchandise"

        [HttpPost("EditAccountMerchandise")]
        public async Task<IActionResult> EditAccountMerchandise(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 8);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateAccountMerchandise"



        #region "transactions_UpdateAccountCostGoods"

        [HttpPost("EditAccountCostGoods")]
        public async Task<IActionResult> EditAccountCostGoods(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 9);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateAccountCostGoods"


        #region "transactions_UpdateCashsales"

        [HttpPost("EditCashsales")]
        public async Task<IActionResult> EditCashsales(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 10);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateCashsales"



        #region "transactions_UpdateReceivablesSales"

        [HttpPost("EditReceivablesSales")]
        public async Task<IActionResult> EditReceivablesSales(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsGroupsFinalVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 11);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateReceivablesSales"


        #region "transactions_UpdateInventoryTransit"

        [HttpPost("EditInventoryTransit")]
        public async Task<IActionResult> EditInventoryTransit(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 12);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateInventoryTransit"


        #region "transactions_UpdateBranches"

        [HttpPost("EditBranches")]
        public async Task<IActionResult> EditBranches(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 13);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateBranches"

        #region "transactions_UpdateGroupIncame"

        [HttpPost("EditGroupIncame")]
        public async Task<IActionResult> EditGroupIncame(long ID, string AccGroupCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccGroupId = 0;
                if (string.IsNullOrEmpty(AccGroupCode))
                {
                    var AccGroupdata = await accServiceManager.AccGroupService.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.AccGroupCode == AccGroupCode);

                    AccGroupId = AccGroupdata.Data.AccGroupId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccGroupId, 14);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateGroupIncame"


        #region "transactions_UpdateGroupExpenses"

        [HttpPost("EditGroupExpenses")]
        public async Task<IActionResult> EditGroupExpenses(long ID, string AccGroupCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccGroupId = 0;
                if (string.IsNullOrEmpty(AccGroupCode))
                {
                    var AccGroupdata = await accServiceManager.AccGroupService.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.AccGroupCode == AccGroupCode);

                    AccGroupId = AccGroupdata.Data.AccGroupId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccGroupId, 15);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateGroupExpenses"




        #region "transactions_UpdateGroupAssets"

        [HttpPost("EditGroupAssets")]
        public async Task<IActionResult> EditGroupAssets(long ID, string AccGroupCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccGroupId = 0;
                if (string.IsNullOrEmpty(AccGroupCode))
                {
                    var AccGroupdata = await accServiceManager.AccGroupService.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.AccGroupCode == AccGroupCode);

                    AccGroupId = AccGroupdata.Data.AccGroupId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccGroupId, 16);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateGroupAssets"


        #region "transactions_UpdateGroupLiabilities"

        [HttpPost("EditGroupLiabilities")]
        public async Task<IActionResult> EditGroupLiabilities(long ID, string AccGroupCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccGroupId = 0;
                if (string.IsNullOrEmpty(AccGroupCode))
                {
                    var AccGroupdata = await accServiceManager.AccGroupService.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.AccGroupCode == AccGroupCode);

                    AccGroupId = AccGroupdata.Data.AccGroupId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccGroupId, 17);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateGroupLiabilities"


        #region "transactions_UpdateGroupCopyrights"

        [HttpPost("EditGroupCopyrights")]
        public async Task<IActionResult> EditGroupCopyrights(long ID, string AccGroupCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccGroupId = 0;
                if (string.IsNullOrEmpty(AccGroupCode))
                {
                    var AccGroupdata = await accServiceManager.AccGroupService.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.AccGroupCode == AccGroupCode);

                    AccGroupId = AccGroupdata.Data.AccGroupId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccGroupId, 18);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateGroupCopyrights"


        #region "transactions_UpdateContractors"

        [HttpPost("EditContractors")]
        public async Task<IActionResult> EditContractors(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsGroupsFinalVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 19);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateContractors"


        #region "transactions_UpdateCCIDProjectsProfile"

        [HttpPost("EditCCIDProjectsProfile")]
        public async Task<IActionResult> EditCCIDProjectsProfile(long ID, string CostCenterCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long CostCenterId = 0;
                if (string.IsNullOrEmpty(CostCenterCode))
                {
                    var CostCenterdata = await accServiceManager.AccCostCenterService.GetOne(x => x.IsDeleted == false && x.FacilityId == _session.FacilityId && x.CostCenterCode == CostCenterCode && x.IsActive == true);

                    CostCenterId = CostCenterdata.Data.CcId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, CostCenterId, 20);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateCCIDProjectsProfile"

        #region "transactions_UpdateLnkInoviceInventory"

        [HttpPost("EditInoviceInventory")]
        public async Task<IActionResult> EditLnkInoviceInventory(long ID, int LnkInoviceInventory)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
              

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, LnkInoviceInventory, 21);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateLnkInoviceInventory"


        #region "transactions_UpdateLnkBillInventroy"

        [HttpPost("EditInoviceInventory")]
        public async Task<IActionResult> EditLnkBillInventroy(long ID, int LnkBillInventroy)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }


                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, LnkBillInventroy, 22);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_UpdateLnkBillInventroy"

        #region "transactions_UpdateDiscountAccount"

        [HttpPost("EditDiscountAccount")]
        public async Task<IActionResult> EditDiscountAccount(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 23);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateDiscountAccount"

        #region "transactions_UpdateLnkDiscountCredit"


        [HttpPost("EditDiscountCredit")]
        public async Task<IActionResult> EditDiscountCredit(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))   
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 24);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateDiscountCredit"

        #region "transactions_UpdatePosting"

        [HttpPost("EditPosting")]
        public async Task<IActionResult> EditPosting(long ID, int Posting)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }


                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, Posting, 25);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_UpdatePosting"

        #region "transactions_UpdateSalesAcountsType"

        [HttpPost("EditSalesAcountsType")]
        public async Task<IActionResult> EditSalesAcountsType(long ID, int SalesAcountsType)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }


                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, SalesAcountsType, 26);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_UpdateSalesAcountsType"

        #region "transactions_UpdateProfitandLoss"

        [HttpPost("EditProfitandLoss")]
        public async Task<IActionResult> EditProfitandLoss(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 27);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateProfitandLoss"



        #region "transactions_UpdatePurchaseAccount"

        [HttpPost("EditPurchaseAccount")]
        public async Task<IActionResult> EditPurchaseAccount(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 28);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdatePurchaseAccount"




        #region "transactions_UpdateVATAccount"

        [HttpPost("EditVATAccount")]
        
        public async Task<IActionResult> EditVATAccount(long ID, string AccountSalesCode, string AccountPurchasesCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountSalesId = 0;
                if (string.IsNullOrEmpty(AccountSalesCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountSalesCode && x.IsActive == true);

                    AccountSalesId = Accountdata.Data.AccAccountId;
                }
                //----------------------------------------
                long AccountPurchasesId = 0;
                if (string.IsNullOrEmpty(AccountPurchasesCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountPurchasesCode && x.IsActive == true);

                    AccountPurchasesId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValueVAT(ID, AccountSalesId, AccountPurchasesId);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateVATAccount"


        #region "transactions_UpdateMemberAcc"

        [HttpPost("EditMemberAcc")]
        public async Task<IActionResult> EditMemberAcc(long ID, string AccountCode)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }
                long AccountId = 0;
                if (string.IsNullOrEmpty(AccountCode))
                {
                    var Accountdata = await accServiceManager.AccAccountsSubHelpeVwService.GetOne(x => x.Isdel == false && x.FacilityId == _session.FacilityId && x.AccAccountCode == AccountCode && x.IsActive == true);

                    AccountId = Accountdata.Data.AccAccountId;
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, AccountId, 29);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }
        #endregion "transactions_UpdateMemberAcc"

        #region "transactions_UpdateIdentityType"

        [HttpPost("EditIdentityType")]
        public async Task<IActionResult> EditIdentityType(long ID, int IdentityType)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }


                var Edit = await accServiceManager.AccFacilityService.UpdateValue(ID, IdentityType, 30);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_UpdateIdentityType"

        #region "transactions_UpdateFacilityLogo"

        [HttpPost("EditFacilityLogo")]
        public async Task<IActionResult> EditFacilityLogo(long ID, string FacilityLogo)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }


                var Edit = await accServiceManager.AccFacilityService.UpdateLogo(ID, FacilityLogo, 1);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_UpdateFacilityLogo"


        #region "transactions_UpdateLogoPrint"

        [HttpPost("EditLogoPrint")]
        public async Task<IActionResult> EditLogoPrint(long ID, string LogoPrint)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateLogo(ID, LogoPrint, 2);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_UpdateLogoPrint"

        #region "transactions_Updatefooter"

        [HttpPost("Editfooter")]
        public async Task<IActionResult> Editfooter(long ID, string footer)
        {
            var chk = await permission.HasPermission(66, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<AccFacilityProfileDto>.FailAsync(localization.GetMessagesResource("dataRequire")));
                }

                var Edit = await accServiceManager.AccFacilityService.UpdateLogo(ID, footer, 3);
                return Ok(Edit);
            }
            catch (Exception ex)
            {
                return Ok(await Result<AccFacilityProfileDto>.FailAsync($"======= Exp in Acc Profile  edit: {ex.Message}"));
            }
        }

        #endregion "transactions_Updatefooter"

    }
}