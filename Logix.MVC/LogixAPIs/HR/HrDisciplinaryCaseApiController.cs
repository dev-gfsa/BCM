using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Logix.MVC.LogixAPIs.HR
{
    public class HrDisciplinaryCaseApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly IDDListHelper listHelper;
        public HrDisciplinaryCaseApiController(IHrServiceManager hrServiceManager, IDDListHelper listHelper, IMainServiceManager mainServiceManager, ISessionHelper session, IPermissionHelper permission)
        {
            this.mainServiceManager = mainServiceManager;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
        }
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        
        [HttpPost("SearchDisciplinaryCase")]
        public async Task<IActionResult> GetAllSearch(HrDisciplinaryFilterVM filter)
        {
            var lang = session.Language;
            var chk = await permission.HasPermission(567, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrDisciplinaryFilterVM> DisciplinaryFilterVMs = new List<HrDisciplinaryFilterVM>();
                var getAllDisciplinaryCases = await hrServiceManager.HrDisciplinaryCaseService.GetAll(e => e.IsDeleted == false);
                var getAllDisciplinaryRules = await hrServiceManager.HrDisciplinaryRuleService.GetAll(r =>r.DisciplinaryCaseId.HasValue);
                if (!string.IsNullOrEmpty(filter.CaseName))
                {
                    getAllDisciplinaryCases = await hrServiceManager.HrDisciplinaryCaseService.GetAll(e => e.IsDeleted == false&& ((e.CaseName != null && e.CaseName.ToLower().Contains(filter.CaseName.ToLower()) || (e.CaseName2 != null && e.CaseName2.ToLower().Contains(filter.CaseName.ToLower())))));
                }
                if (getAllDisciplinaryCases.Succeeded && getAllDisciplinaryRules.Succeeded)
                {
                    var disciplinaryCases = getAllDisciplinaryCases.Data.ToList();
                    var disciplinaryRules = getAllDisciplinaryRules.Data.ToList();
                    foreach (var disciplinaryCase in disciplinaryCases)
                    {
                        var caseId = disciplinaryCase.Id;
                        var firstRepeat = disciplinaryRules.FirstOrDefault(r => r.DisciplinaryCaseId == caseId && r.ReptFrom == 1);
                        var secondRepeat = disciplinaryRules.FirstOrDefault(r => r.DisciplinaryCaseId == caseId && r.ReptFrom == 2);
                        var thirdRepeat = disciplinaryRules.FirstOrDefault(r => r.DisciplinaryCaseId == caseId && r.ReptFrom == 3);
                        var fourthRepeat = disciplinaryRules.FirstOrDefault(r => r.DisciplinaryCaseId == caseId && r.ReptFrom == 4);
                        var disciplinaryFilterVM = new HrDisciplinaryFilterVM
                        {
                            Id = disciplinaryCase.Id,
                            CaseName = (lang == 1) ? disciplinaryCase.CaseName : disciplinaryCase.CaseName2,
                            FirstRepeat = (lang == 1) ? firstRepeat?.Name : firstRepeat?.Name2,
                            SecondRepeat = (lang == 1) ? secondRepeat?.Name : secondRepeat?.Name2,
                            ThirdRepeat = (lang == 1) ? thirdRepeat?.Name : thirdRepeat?.Name2,
                            FourthRepeat = (lang == 1) ? fourthRepeat?.Name : fourthRepeat?.Name2,
                        };
                        DisciplinaryFilterVMs.Add(disciplinaryFilterVM);
                    }
                }
                return Ok(await Result<List<HrDisciplinaryFilterVM>>.SuccessAsync(DisciplinaryFilterVMs, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrDisciplinaryCaseDto obj)
        {
            var chk = await permission.HasPermission(567, PermissionType.Add);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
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
                var addRes = await hrServiceManager.HrDisciplinaryCaseService.Add(obj);
                    return Ok(addRes);
              
            }

            catch (Exception ex)
            {
               return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            setErrors();
            var chk = await permission.HasPermission(567, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id.Equals(null))
            {
                return Ok(await Result.FailAsync("You do not Enter Any Value"));
            }

            try
            {
                var getItem = await hrServiceManager.HrDisciplinaryCaseService.GetForUpdate<HrDisciplinaryCaseEditDto>(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    return Ok(getItem);
                }
                return Ok(await Result.FailAsync(getItem.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message)); ;
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrDisciplinaryCaseEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(567, PermissionType.Edit);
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
                var addRes = await hrServiceManager.HrDisciplinaryCaseService.Update(obj);
                    return Ok(addRes);
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(567, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id == 0)
            {
                return Ok(await Result.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var del = await hrServiceManager.HrDisciplinaryCaseService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result.FailAsync("Item deleted successfully"));
                }
                return Ok(await Result.FailAsync($"{del.Status.message}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLDisciplinaryType")]
        public async Task<IActionResult> DDLDisciplinaryType()
        {
            var lang = session.Language;
            try
            {
                var allDisciplinaryTypes = await mainServiceManager.SysLookupDataService.GetDataByCategory(477);            
                
                if (allDisciplinaryTypes.Succeeded && allDisciplinaryTypes.Data != null)
                {
                    return Ok(await Result<object>.SuccessAsync(allDisciplinaryTypes, ""));

                }
                return Ok(allDisciplinaryTypes);

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

    }

}