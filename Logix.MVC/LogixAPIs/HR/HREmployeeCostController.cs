using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Result = Logix.Application.Wrapper.Result;

namespace Logix.MVC.LogixAPIs.HR
{
    // تكاليف الموظفين
    public class HREmployeeCostController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ILocalizationService localization;


        public HREmployeeCostController(IHrServiceManager hrServiceManager, IPermissionHelper permission, ILocalizationService localization, IMainServiceManager mainServiceManager)
        {
            this.permission = permission;
            this.hrServiceManager = hrServiceManager;
            this.localization = localization;
            this.mainServiceManager = mainServiceManager;   
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpPost("Search")]
        public async Task<IActionResult> Search(HrEmployeeCostFilterDto filter)
        {
            var chk = await permission.HasPermission(1146, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrEmployeeCostFilterDto> resultList = new List<HrEmployeeCostFilterDto>();

                var lookupData = await mainServiceManager.SysLookupDataService.GetAll(ld => ld.CatagoriesId == 341);
                var lookupDictionary = lookupData.Data.ToDictionary(ld => ld.Code, ld => ld.Name);
                var employeeCosts = await hrServiceManager.HrEmployeeCostService.GetAllVW(ec => ec.IsDeleted == false); 
                {
                    if (employeeCosts.Data.Any())
                    {
                        var res = employeeCosts.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.EmpName))
                        {
                            res = res.Where(r => r.EmpName != null && r.EmpName.ToLower().Contains(filter.EmpName.ToLower()));
                        }
                        if (!string.IsNullOrEmpty(filter.EmpCode))
                        {
                            res = res.Where(r => r.EmpCode != null && r.EmpCode == filter.EmpCode);
                        }
                        if (filter.Location > 0)
                        {
                            res = res.Where(r => r.Location == filter.Location);
                        }
                        if (filter.NationalityId > 0)
                        {
                            res = res.Where(r => r.NationalityId == filter.NationalityId);
                        }
                        if (filter.DeptId > 0)
                        {
                            res = res.Where(r => r.DeptId == filter.DeptId);
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new HrEmployeeCostFilterDto
                            {
                                Id = item.Id,
                                EmpCode = item.EmpCode,
                                EmpName = item.EmpName,
                                TypeName = item.TypeName,
                                CostValue = item.CostValue, 
                                Type_Calculation_Name= lookupDictionary.GetValueOrDefault(item.TypeCalculation)
                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrEmployeeCostFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrEmployeeCostFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrEmployeeCostFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrEmployeeCostFilterDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1146, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrEmployeeCostService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HR Employee Cost Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("EmpIdChanged")]
        public async Task<IActionResult> EmpIdChanged(string? EmpCode)
        {
            setErrors();
            var chk = await permission.HasPermission(1146, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (string.IsNullOrEmpty(EmpCode))
            {
                return Ok(await Result.SuccessAsync(""));

            }
            try
            {
                var empData = await hrServiceManager.HrEmployeeCostService.GetEmpDataByEmpId(EmpCode);
                return Ok(empData);


            }
            catch (Exception exp)
            {
                return Ok(await Result<object>.FailAsync($"{exp.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(1146, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (Id <= 0)
                {
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var item = await hrServiceManager.HrCostTypeService.GetForUpdate<HrCostTypeEditDto>(Id);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrCostTypeEditDto>.FailAsync($"====== Exp in cost type getById, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(HrCostTypeEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1146, PermissionType.Edit);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrCostTypeEditDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));



                var update = await hrServiceManager.HrCostTypeService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrCostTypeEditDto>.FailAsync($"====== Exp in Edit HR  Cost Type  Controller, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(HrCostTypeDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1146, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid)
                    return Ok(await Result<HrCostTypeDto>.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));
                var add = await hrServiceManager.HrCostTypeService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrCostTypeDto>.FailAsync($"====== Exp in Add HR  Cost Type Controller  Add Method, MESSAGE: {ex.Message}"));
            }
        }

    }
}