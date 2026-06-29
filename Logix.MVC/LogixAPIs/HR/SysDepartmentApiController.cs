using Logix.Application.Common;
using Logix.Application.DTOs.HR;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Wrapper;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Logix.MVC.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.LogixAPIs.HR
{
    public class SysDepartmentApiController : BaseHrApiController
    {
        private readonly IMainServiceManager mainServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;

        private readonly IAccServiceManager accServiceManager;
        private readonly IPMServiceManager pmServiceManager;
        private readonly IHrServiceManager hrServiceManager;

        public SysDepartmentApiController(IMainServiceManager mainServiceManager,
            IPermissionHelper permission,
            IDDListHelper listHelper,
            ILocalizationService localization,
            ISessionHelper session,
            IAccServiceManager accServiceManager,
            IPMServiceManager pmServiceManager,
            IHrServiceManager hrServiceManager
            )
        {
            this.mainServiceManager = mainServiceManager;
            this.permission = permission;
            this.listHelper = listHelper;
            this.session = session;
            this.localization = localization;

            this.accServiceManager = accServiceManager;
            this.pmServiceManager = pmServiceManager;
            this.hrServiceManager = hrServiceManager;
        }


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var chk = await permission.HasPermission(1959, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await mainServiceManager.SysDepartmentService.GetAllVW(c => c.IsDeleted == false);               
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<InvestEmployeeDto>.FailAsync($"======= Exp in Search SysDepartmentVw, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Search")]
        public async Task<IActionResult> Search(SysDepartmentFilterDto filter)
        {
            var chk = await permission.HasPermission(1959, PermissionType.Show);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }

            try
            {
                var items = await mainServiceManager.SysDepartmentService.GetAllVW(c => c.IsDeleted == false);
                if (items.Succeeded)
                {
                    var res = items.Data.AsQueryable();
                    if (filter == null)
                    {
                        return Ok(items);
                    }

                    if (filter.TypeId != null && filter.TypeId > 0)
                        res = res.Where(r => r.TypeId != null && r.TypeId.Equals(filter.TypeId));

                    if (!string.IsNullOrEmpty(filter.Name))
                    {
                        res = res.Where(c => (c.Name != null && c.Name.ToLower().Contains(filter.Name)) || (c.Name2 != null && c.Name2.ToLower().Contains(filter.Name.ToLower())));
                    }

                    if (filter.StatusId != null && filter.StatusId > 0)
                        res = res.Where(c => c.StatusId != null && c.StatusId.Equals(filter.StatusId));
                    var final = res.ToList();
                    return Ok(await Result<List<SysDepartmentVw>>.SuccessAsync(final, ""));
                }
                return Ok(items);
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysDepartmentVw>.FailAsync($"======= Exp in Search SysDepartmentVw, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(SysDepartmentDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1959, PermissionType.Add);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }
                if (!ModelState.IsValid)
                {
                    return Ok(await Result<SysDepartmentDto>.FailAsync($"يجب ادخال كل البيانات بشكل صحيح"));
                }
                obj.CatId = obj.CatId ?? 0;
                obj.CityId = obj.CityId ?? 0;
                obj.DepMangerId = obj.DepMangerId ?? 0;
                obj.CcId = obj.CcId ?? 0;
                obj.ProjectId = obj.ProjectId ?? 0;
                obj.CustomerID = obj.CustomerID ?? 0;
                obj.IsDeleted = false;
                var add = await mainServiceManager.SysDepartmentService.Add(obj);
                return Ok(add);
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysDepartmentDto>.FailAsync($"======= Exp in Add SysDepartmentDto, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetByIdForEdit")]
        public async Task<IActionResult> GetByIdForEdit(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1959, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<SysDepartmentEditDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await mainServiceManager.SysDepartmentService.GetForUpdate<SysDepartmentEditDto>(id);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;

                    //get costCenterCode & name if CcId not null
                    if (obj.CcId != null && obj.CcId != 0)
                    {
                        var costCenter = await accServiceManager.AccCostCenterService.GetOne(c => c.CcId == obj.CcId && c.IsDeleted == false && c.FacilityId == session.FacilityId);
                        if (costCenter.Succeeded && costCenter != null)
                        {
                            obj.CostCenterCode = costCenter.Data.CostCenterCode;
                            obj.CostCenterName = (session.Language == 1) ? costCenter.Data.CostCenterName : (costCenter.Data.CostCenterName ?? costCenter.Data.CostCenterName);
                        }
                    }

                    //العميل
                    if (obj.CustomerID != null && obj.CustomerID != 0)
                    {
                        var Customer = await mainServiceManager.SysCustomerService.GetOne(c => c.Id == obj.CustomerID && c.IsDeleted == false && c.FacilityId == session.FacilityId);
                        if (Customer.Succeeded && Customer != null)
                        {
                            obj.CustomerCode = Customer.Data.Code;
                            obj.CustomerName = (session.Language == 1) ? Customer.Data.CustomerName : (Customer.Data.CustomerName ?? Customer.Data.CustomerName);
                        }
                    }

                    //get EmpCode & name if DepMangerId not null
                    if (obj.DepMangerId != null && obj.DepMangerId != 0)
                    {
                        var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == obj.DepMangerId && e.FacilityId == session.FacilityId && e.IsDeleted == false);
                        if (employee.Succeeded && employee != null)
                        {
                            obj.EmpCode = employee.Data.EmpCode2;
                            obj.EmpName = (session.Language == 1) ? employee.Data.EmpName : (employee.Data.EmpName2 ?? employee.Data.EmpName);
                        }
                    }

                    //get ProjectCode & name if DepMangerId not null
                    if (obj.ProjectId != null && obj.ProjectId != 0)
                    {
                        var project = await pmServiceManager.PMProjectsService.GetOne(p => p.Id == obj.ProjectId && p.FacilityId == session.FacilityId && p.IsDeleted == false);
                        if (project.Succeeded && project != null)
                        {
                            obj.ProjectCode = project.Data.Code.ToString();
                            obj.ProjectName = (session.Language == 1) ? project.Data.Name : (project.Data.Name2 ?? project.Data.Name);
                        }
                    }

                    return Ok(await Result<SysDepartmentEditDto>.SuccessAsync(obj,$""));
                }
                else
                {                    
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
               return Ok(await Result<SysDepartmentEditDto>.FailAsync($"====== Exp in GetByIdForEdit SysDepartmentDto, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var chk = await permission.HasPermission(1959, PermissionType.Show);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }

                if (id <= 0)
                {
                    return Ok(await Result<SysDepartmentDto>.FailAsync($"{localization.GetMessagesResource("NoIdInUpdate")}"));
                }

                var getItem = await mainServiceManager.SysDepartmentService.GetOne(s=>s.Id == id && s.IsDeleted == false);
                if (getItem.Succeeded)
                {
                    var obj = getItem.Data;

                    //get costCenterCode & name if CcId not null
                    if (obj.CcId != null && obj.CcId != 0)
                    {
                        var costCenter = await accServiceManager.AccCostCenterService.GetOne(c => c.CcId == obj.CcId && c.IsDeleted == false && c.FacilityId == session.FacilityId);
                        if (costCenter.Succeeded && costCenter != null)
                        {
                            obj.CostCenterCode = costCenter.Data.CostCenterCode;
                            obj.CostCenterName = (session.Language == 1) ? costCenter.Data.CostCenterName : (costCenter.Data.CostCenterName ?? costCenter.Data.CostCenterName);
                        }
                    }

                    //العميل
                    if (obj.CustomerID != null && obj.CustomerID != 0)
                    {
                        var Customer = await mainServiceManager.SysCustomerService.GetOne(c => c.Id == obj.CustomerID && c.IsDeleted == false && c.FacilityId == session.FacilityId);
                        if (Customer.Succeeded && Customer != null)
                        {
                            obj.CustomerCode = Customer.Data.Code;
                            obj.CustomerName = (session.Language == 1) ? Customer.Data.CustomerName : (Customer.Data.CustomerName ?? Customer.Data.CustomerName);
                        }
                    }

                    //get EmpCode & name if DepMangerId not null
                    if (obj.DepMangerId != null && obj.DepMangerId != 0)
                    {
                        var employee = await hrServiceManager.HrEmployeeService.GetOne(e => e.Id == obj.DepMangerId && e.FacilityId == session.FacilityId && e.IsDeleted == false);
                        if (employee.Succeeded && employee != null)
                        {
                            obj.EmpCode = employee.Data.EmpCode2;
                            obj.EmpName = (session.Language == 1) ? employee.Data.EmpName : (employee.Data.EmpName2 ?? employee.Data.EmpName);
                        }
                    }

                    //get ProjectCode & name if DepMangerId not null
                    if (obj.ProjectId != null && obj.ProjectId != 0)
                    {
                        var project = await pmServiceManager.PMProjectsService.GetOne(p => p.Id == obj.ProjectId && p.FacilityId == session.FacilityId && p.IsDeleted == false);
                        if (project.Succeeded && project != null)
                        {
                            obj.ProjectCode = project.Data.Code.ToString();
                            obj.ProjectName = (session.Language == 1) ? project.Data.Name : (project.Data.Name2 ?? project.Data.Name);
                        }
                    }

                    return Ok(await Result<SysDepartmentDto>.SuccessAsync(obj, $""));
                }
                else
                {
                    return Ok(getItem);
                }
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysDepartmentEditDto>.FailAsync($"====== Exp in GetById SysDepartmentDto, MESSAGE: {ex.Message}"));
            }
        }


        [HttpPost("Edit")]
        public async Task<ActionResult> Edit(SysDepartmentEditDto obj)
        {
            try
            {
                var chk = await permission.HasPermission(1959, PermissionType.Edit);
                if (!chk)
                {
                    return Ok(await Result.AccessDenied("AccessDenied"));
                }
                obj.CatId = obj.CatId ?? 0;
                obj.CityId = obj.CityId ?? 0;
                obj.DepMangerId = obj.DepMangerId ?? 0;
                obj.CcId = obj.CcId ?? 0;
                obj.ProjectId = obj.ProjectId ?? 0;
                obj.CustomerID = obj.CustomerID ?? 0;
                var update = await mainServiceManager.SysDepartmentService.Update(obj);
                return Ok(update);
            }
            catch (Exception ex)
            {
                return Ok(await Result<SysDepartmentDto>.FailAsync($"======= Exp in Edit SysDepartmentDto, MESSAGE: {ex.Message}"));
            }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(long Id)
        {
            var chk = await permission.HasPermission(28, PermissionType.Delete);
            if (!chk)
            {
                return Ok(await Result.AccessDenied("AccessDenied"));
            }
            try
            {
                var delete = await mainServiceManager.SysDepartmentService.Remove(Id);
                return Ok(delete);
            }
            catch (Exception ex)
            {
                return Ok(await Result<EmployeeFastAddDto>.FailAsync($"======= Exp in Delete SysDepartmentDto, MESSAGE: {ex.Message}"));
            }
        }
    }

}
