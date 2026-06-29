using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Logix.MVC.LogixAPIs.HR
{
    //   تحديث التأمينات
    public class HrInsuranceUpdateApiController : BaseHrApiController
    {
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IMainServiceManager mainServiceManager;


        public HrInsuranceUpdateApiController(IMainServiceManager mainServiceManager, ISessionHelper session, IPermissionHelper permission)
        {
            this.session = session;
            this.permission = permission;
            this.mainServiceManager= mainServiceManager;
        }
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }


        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(InsuranceUpdateVM obj)
        {
            setErrors();
            var chk = await permission.HasPermission(909, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (!ModelState.IsValid)
            {
                return Ok(obj);
            }
            try
            {
                var InsuranceDate = obj.Tdate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await mainServiceManager.InvestEmployeeService.InsuranceUpdate(InsuranceDate);
                return Ok(addRes);
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
    
    }

}