using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.HR;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Result = Logix.Application.Wrapper.Result;

namespace Logix.MVC.LogixAPIs.HR
{
    // أنواع التكاليف للموظفين 
    public class HRCostTypeController : BaseHrApiController
    {
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;


        public HRCostTypeController(IHrServiceManager hrServiceManager, IPermissionHelper permission, ISessionHelper session, ILocalizationService localization)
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
        public async Task<IActionResult> Search(HrCostTypeFilterDto filter)
        {
            var chk = await permission.HasPermission(1145, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                List<HrCostTypeFilterDto> resultList = new List<HrCostTypeFilterDto>();
                var items = await hrServiceManager.HrCostTypeService.GetAllVW(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    if (items.Data.Any())
                    {
                        var res = items.Data.AsQueryable();

                        if (!string.IsNullOrEmpty(filter.TypeName))
                        {
                            res = res.Where(r => r.TypeName != null && r.TypeName.ToLower().Contains(filter.TypeName.ToLower()));
                        }
                        if (!string.IsNullOrEmpty(filter.TypeNameEn))
                        {
                            res = res.Where(r => r.TypeNameEn != null && r.TypeNameEn.ToLower().Contains(filter.TypeNameEn.ToLower()));
                        }
                        if (filter.TypeId>0)
                        {
                            res = res.Where(r => r.TypeId== filter.TypeId);
                        }
                        if (filter.TypeCalculation>0)
                        {
                            res = res.Where(r => r.TypeCalculation == filter.TypeCalculation);
                        }

                        foreach (var item in res)
                        {
                            var newRecord = new HrCostTypeFilterDto
                            {
                                Id = item.Id,
                                TypeName = item.TypeName,
                                ExpenseName = item.ExpenseName,
                                TypeCalculationName=item.TypeCalculationName,   
                                CalculationValue=item.CalculationValue,
                                CalculationRate=item.CalculationRate,   
                            };
                            resultList.Add(newRecord);
                        }
                        if (resultList.Any())
                            return Ok(await Result<List<HrCostTypeFilterDto>>.SuccessAsync(resultList, ""));
                        return Ok(await Result<List<HrCostTypeFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                    }
                    return Ok(await Result<List<HrCostTypeFilterDto>>.SuccessAsync(resultList, localization.GetResource1("NosearchResult")));
                }
                return Ok(await Result<HrCostTypeFilterDto>.FailAsync(items.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrCostTypeFilterDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1145, PermissionType.Delete);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("NoIdInDelete")}"));

                var delete = await hrServiceManager.HrCostTypeService.Remove(id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in Delete HR Attendance TimeTable Shift Controller, MESSAGE: {ex.Message}"));
            }
        }


        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(long Id)
        {
            try
            {
                var chk = await permission.HasPermission(1145, PermissionType.Edit);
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
                var chk = await permission.HasPermission(1145, PermissionType.Edit);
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
                var chk = await permission.HasPermission(1145, PermissionType.Add);
                if (!chk)
                    return Ok(await Result.AccessDenied("AccessDenied"));

                if (!ModelState.IsValid )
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