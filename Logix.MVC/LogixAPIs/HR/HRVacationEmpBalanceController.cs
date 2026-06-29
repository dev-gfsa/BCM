using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{

    //  رصيد إجازة موظف
    public class HRVacationEmpBalanceController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRVacationEmpBalanceController(IHrServiceManager hrServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrVacationEmpBalanceDto filter)
        {
            var chk = await permission.HasPermission(235, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                if (string.IsNullOrEmpty(filter.Emp_Code))
                {
                    return Ok(await Result<HrVacationEmpBalanceDto>.FailAsync(" يجب اختيار موظف "));

                }
                var items = await hrServiceManager.HrVacationBalanceService.HR_Vacation_Balance(filter);
                if (items.Succeeded)
                {
                    if (items.Data !=null)
                    {
                        return Ok(await Result<HrVacationEmpBalanceDto>.SuccessAsync(items.Data, ""));
                    }
                    return Ok(await Result<HrVacationEmpBalanceDto>.SuccessAsync(localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrVacationEmpBalanceDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationEmpBalanceDto>.FailAsync(ex.Message));
            }
        }
    }
}