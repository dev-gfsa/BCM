using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    //   تقرير بأرصدة الاجازات
    public class HRVacationBalanceALLController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRVacationBalanceALLController(IHrServiceManager hrServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
        {
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.localization = localization;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrVacationBalanceALLSendFilterDto filter)
        {
            var chk = await permission.HasPermission(557, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var BranchesList = session.Branches.Split(',');
                filter.BranchsId = session.Branches;

                if (filter.BranchId != null && filter.BranchId > 0)
                {
                    filter.BranchsId = "";

                }
                else
                {
                    filter.BranchId = 0;
                    filter.BranchsId = session.Branches;
                }
                if(string.IsNullOrEmpty(filter.EmpId))
                {
                    filter.EmpId = null;
                }
                if(string.IsNullOrEmpty(filter.EmpName))
                {
                    filter.EmpName = null;
                }
                var items = await hrServiceManager.HrVacationBalanceService.VacationBalanceALL(filter);
                if (items.Succeeded)
                {
                    if (items.Data.Count() > 0)
                    {
                        return Ok(await Result<List<HrVacationBalanceALLFilterDto>>.SuccessAsync(items.Data.ToList(), ""));
                    }
                    return Ok(await Result<List<HrVacationBalanceALLFilterDto>>.SuccessAsync(items.Data.ToList(), localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrVacationBalanceALLFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationBalanceALLFilterDto>.FailAsync(ex.Message));
            }
        }
    }
}