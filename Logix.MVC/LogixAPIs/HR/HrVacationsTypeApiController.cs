using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.MVC.Helpers;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Logix.MVC.LogixAPIs.HR
{
    public class HrVacationsTypeApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IHrServiceManager hrServiceManager;
        private readonly IPermissionHelper permission;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        public HrVacationsTypeApiController(IHrServiceManager hrServiceManager, IMainServiceManager mainServiceManager, ISessionHelper session, IPermissionHelper permission, ILocalizationService localization)
        {
            this.mainServiceManager = mainServiceManager;
            this.session = session;
            this.hrServiceManager = hrServiceManager;
            this.permission = permission;
            this.localization = localization;   
        }
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(554, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await hrServiceManager.HrVacationsTypeService.GetAll(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    return Ok(items);
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("SearchVacationsType")]
        public async Task<IActionResult> GetAllSearch(HrVacationsTypeFilterVM filter)
        {
            var chk = await permission.HasPermission(554, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var items = await hrServiceManager.HrVacationsTypeService.GetAll(e => e.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }
                    if (!string.IsNullOrEmpty(filter.VacationTypeName))
                    {
                        res = res.Where(c => (c.VacationTypeName != null && c.VacationTypeName.ToLower().Contains(filter.VacationTypeName.ToLower()) || (c.VacationTypeName2 != null && c.VacationTypeName2.ToLower().Contains(filter.VacationTypeName.ToLower()))));
                    }

                    res = res.OrderBy(e => e.VacationTypeId);
                    var final = res.ToList();
                    return Ok(await Result<List<HrVacationsTypeDto>>.SuccessAsync(final, ""));
                }

                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(HrVacationsTypeDto obj)
        {
            var chk = await permission.HasPermission(554, PermissionType.Add);
            if (!chk)
            {

                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            setErrors();
           
            if (!ModelState.IsValid)
            {
                return Ok(await Result<HrVacationsTypeDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));

            }

            try
            {

                var addRes = await hrServiceManager.HrVacationsTypeService.Add(obj);
                if (addRes.Succeeded)
                {
                    return Ok(addRes);
                }

                else
                {
                    return Ok(await Result<HrVacationsTypeDto>.FailAsync(addRes.Status.message));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrVacationsTypeDto>.FailAsync($"======= Exp in Add HrVacationsTypeDto, MESSAGE: {ex.Message}"));
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> Edit(int Id)
        {
            setErrors();
            var chk = await permission.HasPermission(554, PermissionType.Edit);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id <= 0)
            {
                return Ok(await Result<HrVacationsTypeDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
            }

            try
            {
                var getItem = await hrServiceManager.HrVacationsTypeService.GetForUpdate<HrVacationsTypeEditDto>(Id);
                if (getItem.Succeeded && getItem.Data != null)
                {
                    return Ok(getItem);
                }
                return Ok(await Result<HrVacationsTypeDto>.FailAsync("NoIdInUpdate"));
            }
            catch (Exception ex)
            {
                return Ok(await Result<HrVacationsTypeDto>.FailAsync(ex.Message));
            }
        }

        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(HrVacationsTypeEditDto obj)
        {
            setErrors();
            var chk = await permission.HasPermission(554, PermissionType.Edit);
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
                var addRes = await hrServiceManager.HrVacationsTypeService.Update(obj);
                if (addRes.Succeeded)
                {
                    return Ok( await Result< HrVacationsTypeEditDto>.SuccessAsync(addRes.Data));
                }

                else
                {
                    return Ok(await Result<HrVacationsTypeEditDto>.FailAsync($"{addRes.Status.message}"));
                }
            }

            catch (Exception ex)
            {
                return Ok(await Result<HrVacationsTypeEditDto>.FailAsync(ex.Message));
            }
        }

        [HttpGet("Delete")]
        public async Task<IActionResult> Delete(int Id = 0)
        {
            setErrors();
            var chk = await permission.HasPermission(554, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            if (Id == 0)
            {
                return Ok(await Result<object>.FailAsync("Please choose an entity to delete it, there is no id passed"));
            }

            try
            {
                var del = await hrServiceManager.HrVacationsTypeService.Remove(Id);
                if (del.Succeeded)
                {

                    return Ok(await Result<object>.SuccessAsync("Item deleted successfully"));
                }
                return Ok(await Result<object>.FailAsync($"{del.Status.message}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result<object>.FailAsync(ex.Message));
            }
        }

    }


}