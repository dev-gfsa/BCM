using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{

    //تكاليف الموظفين خلال فترة العقد
    public class HRRepStaffSalariesContractPeriodController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        public HRRepStaffSalariesContractPeriodController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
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
        public async Task<IActionResult> Search(HrEmployeeCostReportFilterDto filter)
        {
            var chk = await permission.HasPermission(1249, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                if (string.IsNullOrEmpty(filter.EmpName))
                {
                    filter.EmpName = null;
                }
                if (string.IsNullOrEmpty(filter.EmpCode))
                {
                    filter.EmpCode = "0";
                }
                if (string.IsNullOrEmpty(filter.Location))
                {
                    filter.Location = "0";
                }

                if (string.IsNullOrEmpty(filter.Department))
                {
                    filter.Department = "0";
                }

                if (string.IsNullOrEmpty(filter.Nationality))
                {
                    filter.Nationality = "0";
                }

                if (string.IsNullOrEmpty(filter.BranchsId))
                {
                    filter.BranchsId = session.Branches;
                }  
                if (string.IsNullOrEmpty(filter.StatusId))
                {
                    filter.StatusId="0";
                }
                var items = await hrServiceManager.HrEmployeeCostService.GetRPEmployeeContract(filter.EmpCode, filter.EmpName, filter.Nationality, filter.fromDate, filter.ToDate, filter.Department, filter.Location, session.Language,filter.BranchId, filter.BranchsId,filter.StatusId);
                if (items.Succeeded)
                {
                    if (items.Data.Any())
                        return Ok(await Result<IEnumerable<HrEmployeeContractReportDto>>.SuccessAsync(items.Data));
                    return Ok(await Result<IEnumerable<HrEmployeeContractReportDto>>.SuccessAsync(items.Data, localization.GetResource1("NosearchResult")));


                }

                return Ok(await Result<HrEmployeeContractReportDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrEmployeeContractReportDto>.FailAsync(ex.Message));
            }
        }
    }
}