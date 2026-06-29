using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    public class HRPoliciesApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        public HRPoliciesApiController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, IPermissionHelper permission, ISessionHelper session)
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(1246, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrPoliciesTypeService.GetAll();
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    return Ok(await Result<List<HrPoliciesTypeDto>>.SuccessAsync(res.ToList(), items.Status.message));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        
        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long TypeId)
        {
            setErrors();
            var chk = await permission.HasPermission(1246, PermissionType.Edit);
            if (!chk)
            {
                return Ok(Result<HrPolicyEditDto>.FailAsync($"Access Denied"));
            }
            if (TypeId.Equals(null))
            {
                return Ok(Result<HrPolicyEditDto>.FailAsync($"There is No Id"));
            }

            try
            {
                var getItem = await hrServiceManager.HrPolicyService.GetOneVW(x=>x.IsDeleted==false&&x.PolicieId== TypeId);
                if (getItem.Succeeded)
                {
                    if (getItem.Data != null)
                    {
                        var resultData = new HrPolicyEditDto
                        {
                            RateType = getItem.Data.RateType,
                            Id = getItem.Data.Id,
                            Salary = getItem.Data.Salary,
                            PolicieId = getItem.Data.PolicieId,
                            TotalRate = getItem.Data.TotalRate,
                            Allawance = getItem.Data.Allawance,
                            Deductions = getItem.Data.Deductions,
                            SalaryRate = getItem.Data.SalaryRate,
                            FacilityId = getItem.Data.FacilityId,
                            TypeName = getItem.Data.TypeName,
                            TypeName2 = getItem.Data.TypeName2,
                        };

                        return Ok(await Result <HrPolicyEditDto>.SuccessAsync(resultData));

                    }

                    return Ok(await Result<HrPolicyEditDto>.SuccessAsync((HrPolicyEditDto)getItem));
                }
                return Ok(await Result<HrPolicyEditDto>.FailAsync(getItem.Status.message));
            }
            catch (Exception exp)
            {
                return Ok(await Result<HrPolicyEditDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exp.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrPolicyEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(1246, PermissionType.Edit);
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
                var user = session.GetData<Domain.Main.SysUser>("user");
                if (user == null)
                {
                    return Ok(obj);
                }
                var addRes = await hrServiceManager.HrPolicyService.Update(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result.FailAsync($"{addRes.Status.message}"));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrPolicyEditDto>.FailAsync($"{ex.Message}"));
            }
        }
    }

}