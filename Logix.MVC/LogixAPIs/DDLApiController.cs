using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Application.Wrapper;
using Logix.Domain.ACC;
using Logix.Domain.HR;
using Logix.Domain.Main;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ZXing;
using Result = Logix.Application.Wrapper.Result;
using Logix.MVC.LogixAPIs.HR.ViewModel;
using Logix.Domain.PM;


namespace Logix.MVC.LogixAPIs
{
    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class DDLApiController : ControllerBase
    {
        private readonly IApiDDLHelper ddlHelper;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper session;
        private readonly ISysConfigurationHelper configHelper;
        private readonly IMainServiceManager mainServiceManager;
        private readonly IDDListHelper listHelper;
        private readonly IAccServiceManager accServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IHrServiceManager hrServiceManager;

        public DDLApiController(IApiDDLHelper ddlHelper, ISessionHelper session, ISysConfigurationHelper configHelper, IMainServiceManager mainServiceManager, IDDListHelper listHelper, IAccServiceManager accServiceManager, ILocalizationService localization, IPermissionHelper permission, IHrServiceManager hrServiceManager)
        {
            this.ddlHelper = ddlHelper;
            this.session = session;
            this.configHelper = configHelper;
            this.mainServiceManager = mainServiceManager;
            this.listHelper = listHelper;
            this.accServiceManager = accServiceManager;
            this.localization = localization;
            this.permission = permission;
            this.hrServiceManager = hrServiceManager;
        }

        #region ========== Drop down list From main tables (Sys) =========

        [HttpGet("DDLSystems")]
        public async Task<IActionResult> DDLSystems()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysSystemDto>>());
                list = await ddlHelper.GetAnyLis<SysSystem, long>(s => s.Isdel == false, "SystemId", (session.Language == 1) ? "SystemName" : "SystemName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLScreens")]
        public async Task<IActionResult> DDLScreens()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysScreen>>());
                list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.Isdel == false, "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLParentScreens")]
        public async Task<IActionResult> DDLParentScreens(int systemId)
        {
            try
            {
                if (systemId > 0)
                {
                    var list = new SelectList(new List<DDListItem<SysScreen>>());
                    list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.SystemId == systemId && s.ParentId == s.ScreenId && s.Isdel == false, "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLChildScreens")]
        public async Task<IActionResult> DDLChildScreens(long parentId)
        {
            try
            {
                if (parentId > 0)
                {
                    var list = new SelectList(new List<DDListItem<SysScreen>>());
                    list = await ddlHelper.GetAnyLis<SysScreen, long>(s => s.ParentId != s.ScreenId && s.ParentId == parentId && s.Isdel == false, "ScreenId", (session.Language == 1) ? "ScreenName" : "ScreenName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLMainCategoriesBySysId")]
        public async Task<IActionResult> DDLMainCategoriesBySysId(string systemId)
        {
            try
            {
                if (systemId != "0")
                {
                    var list = new SelectList(new List<DDListItem<SysLookupCategory>>());
                    list = await ddlHelper.GetAnyLis<SysLookupCategory, long>(s => s.SystemId == systemId && s.Isdel == false, "CatagoriesId", (session.Language == 1) ? "CatagoriesName" : "CatagoriesName2");
                    return Ok(await Result<SelectList>.SuccessAsync(list));
                }

                return Ok(await Result.FailAsync("Invalid System Id"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLLookupCatagories")]
        public async Task<IActionResult> DDLLookupCatagories()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysLookupCategory>>());
                list = await ddlHelper.GetAnyLis<SysLookupCategory, long>(s => s.Isdel == false, "CatagoriesId", (session.Language == 1) ? "CatagoriesName" : "CatagoriesName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLCustomerTypes")]
        public async Task<IActionResult> DDLCustomerTypes()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysCustomerTypeDto>>());
                list = await ddlHelper.GetAnyLis<SysCustomerType, long>("TypeId", "CusTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLCurrency")]
        public async Task<IActionResult> DDLCurrency()
        {
            var lang = session.Language;

            try
            {
                var list = new SelectList(new List<DDListItem<SysCurrencyDto>>());
                list = await ddlHelper.GetAnyLis<SysCurrency, int>(d => d.IsDeleted == false, "Id", lang == 1 ? "Name" : "Name2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLAnnouncementLocations")]
        public async Task<IActionResult> DDLAnnouncementLocations()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<SysAnnouncementLocationVw>>());
                list = await ddlHelper.GetAnyLis<SysAnnouncementLocationVw, long>(s => s.Isdel == false, "Id", "LocationName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        #endregion ========== End lists From main tables (Sys)

        [HttpGet("GetDDLCatalog")]
        public async Task<IActionResult> GetDDLCatalog()
        {
            try
            {
                var getList = await mainServiceManager.SysLookupCategoryService.GetAll(d => d.Isdel == false);
                if (getList.Succeeded && getList.Data != null)
                {
                    var list = getList.Data.Select(s => new { Id = s.CatagoriesId, Name1 = s.CatagoriesName, Name2 = s.CatagoriesName2 });
                    return Ok(await Result<object>.SuccessAsync(list, "قائمة بجميع القوائم المنسدلة  بالنظام"));
                }

                return Ok(await Result<SysLookupCategoryDto>.SuccessAsync(getList.Status.message));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("GetDDLByCategoryId")]
        public async Task<IActionResult> DDLJobCategories(int id, int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(id, lang);
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLFacilities")]
        public async Task<IActionResult> DDLFacilities()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<AccFacility, int>(b => b.IsDeleted == false, "FacilityId", "FacilityName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLJobLevel")]
        public async Task<IActionResult> DDLJobLevel()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrJobLevel, long>(b => b.IsDeleted == false, "Id", "LevelName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLCities")]
        public async Task<IActionResult> DDLCities(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysCites, int>(b => b.IsDeleted == false, "CityID", lang == 2 ? "CityName2" : "CityName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLDepartmentCategories")]
        public async Task<IActionResult> DDLDepartmentCategories(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartmentCatagory, int>("Id", lang == 2 ? "CatName" : "CatName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLDepartmentsParent")]
        public async Task<IActionResult> DDLDepartmentsParent(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartment, int>(d => d.FacilityId == session.FacilityId && d.IsDeleted == false && d.Id != d.ParentId, "Id", lang == 2 ? "Name" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        /*
                [HttpGet("DDLDepartments")]
                public async Task<IActionResult> DDLDepartments(int lang = 1)
                {
                    try
                    {
                        var list = await ddlHelper.GetAnyLis<SysDepartment, int>(d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1, "Id", lang == 2 ? "CatName" : "CatName");
                        return Ok(list);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(ex.Message);
                    }
                }
        */


        [HttpGet("DDLBranches")]
        public async Task<IActionResult> DDLBranches(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysBranchVw, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId, "BranchId", lang == 2 ? "BraName2" : "BraName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLAllBranches")]
        public async Task<IActionResult> DDLAllBranches(int lang = 1)
        {
            //get all branches for all facilities
            try
            {
                var list = await ddlHelper.GetAnyLis<SysBranchVw, int>(b => b.Isdel == false, "BranchId", lang == 2 ? "BraName2" : "BraName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLBranchesPermission")]
        public async Task<IActionResult> DDLBranchesPermission(int lang = 1)
        {
            try
            {
                var branches = new List<int>();
                var braList = session.Branches.Split(",").ToList();
                if (braList != null && braList.Count > 0)
                {
                    foreach (var br in braList)
                    {
                        if (int.TryParse(br, out int braId))
                        {
                            branches.Add(braId);
                        }
                    }
                }
                var list = await ddlHelper.GetAnyLis<SysBranchVw, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId && branches.Contains(b.BranchId), "BranchId", lang == 2 ? "BraName2" : "BraName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        /*[HttpGet("DDLJobCategories")]
        public async Task<IActionResult> DDLJobCategories(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(5, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("DDLBanks")]
        public async Task<IActionResult> DDLBanks(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(24, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("DDLContractTypes")]
        public async Task<IActionResult> DDLContractTypes(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(15, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("DDLGenders")]
        public async Task<IActionResult> DDLGenders(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetByCategoryId(12, lang);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }*/


        [HttpGet("DDLSysGroups")]
        public async Task<IActionResult> DDLSysGroups(int lang = 1)
        {
            try
            {
                var groupIds = new List<int>();
                var getGroupIds = await configHelper.GetValue(105, session.FacilityId);
                if (!string.IsNullOrEmpty(getGroupIds))
                {
                    foreach (var group in getGroupIds.Split(","))
                    {
                        if (int.TryParse(group, out int gid))
                        {
                            groupIds.Add(gid);
                        }
                    }
                }
                var list = await ddlHelper.GetAnyLis<SysGroup, int>(b => b.Isdel == false && b.FacilityId == session.FacilityId && groupIds.Contains(b.GroupId), "GroupId", "GroupName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLDepartments")]
        public async Task<IActionResult> DDLDepartments()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartment, long>((d => d.TypeId == 1 && d.IsDeleted == false && d.StatusId == 1 && (d.IsShare == true || d.FacilityId == session.FacilityId)), "Id", (session.Language == 2) ? "Name2" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLLocations")]
        public async Task<IActionResult> DDLLocations(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysDepartment, long>(d => d.TypeId == 2 && d.IsDeleted == false && d.StatusId == 1 && (d.IsShare == true || d.FacilityId == session.FacilityId), "Id", lang == 2 ? "Name2" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLHrAttShifts")]
        public async Task<IActionResult> DDLHrAttShifts(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrAttShift, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLJobPrograms")]
        public async Task<IActionResult> DDLJobPrograms(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrJobProgramVw, long>("ProgramId", "ProgramName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLSalaryGroups")]
        public async Task<IActionResult> DDLSalaryGroups(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrSalaryGroup, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLJobs")]
        public async Task<IActionResult> DDLJobs(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrJobVw, long>(d => d.IsDeleted == false && d.StatusId == 1 || d.StatusId == 2, "Id", "JobName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        #region HR DDLists

        [HttpGet("DDLCompetencescatagories")]
        public async Task<IActionResult> DDLCompetencescatagories(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrCompetencesCatagory, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLMonthEndDay")]
        public async Task<IActionResult> DDLMonthEndDay(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<MonthDay, string>("DayCode", "DayCode");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLMonthStartDay")]
        public async Task<IActionResult> DDLMonthStartDay()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<MonthDay, string>("DayCode", "DayCode");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLVacationsCatagories")]
        public async Task<IActionResult> DDLVacationsCatagories()
        {
            var lang = session.Language;

            try
            {
                var list = await ddlHelper.GetAnyLis<HrVacationsCatagory, int>(b => b.IsDeleted == false, "CatId", lang == 2 ? "CatName2" : "CatName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLRateType")]
        public async Task<IActionResult> DDLRateType()
        {
            var lang = session.Language;
            try
            {
                var list = await ddlHelper.GetAnyLis<HrRateTypeVw, int>(b => b.IsDeleted == false, "Id", lang == 2 ? "RateName2" : "RateName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLIsActive")]
        public async Task<IActionResult> DDLIsActive()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "1", Text = localization.GetMainResource("Active") });
                lististItems.Insert(1, new SelectListItem
                { Value = "0", Text = localization.GetMainResource("Inactive") });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }

        [HttpGet("DDLIsActiveBoolean")]
        public async Task<IActionResult> DDLIsActiveBoolean()
        {
            try
            {
                List<DDLItem<bool>> resultList = new List<DDLItem<bool>>();
                var result = new DDLItem<bool>()
                {
                    
                    Name = localization.GetMainResource("Active"),
                    Value = true
                };
                resultList.Add(result);
                var result2 = new DDLItem<bool>()
                {
                    Name = localization.GetMainResource("Inactive"),
                    Value = false
                };
                resultList.Add(result2);

                return Ok(await Result<List<DDLItem<bool>>>.SuccessAsync(resultList, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync($"====== Exp in DDLIsActiveBoolean Function, MESSAGE: {ex.Message}"));
            }
        }

        [HttpGet("DDLJobType")]
        public async Task<IActionResult> DDLJobType()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "0", Text = localization.GetResource1("All") });
                lististItems.Insert(1, new SelectListItem
                { Value = "1", Text = localization.GetMainResource("Manager") });
                lististItems.Insert(2, new SelectListItem
                { Value = "2", Text = localization.GetHrResource("Emp") });

                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLApply")]
        public async Task<IActionResult> DDLApply()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "1", Text = localization.GetHrResource("Apply") });
                lististItems.Insert(1, new SelectListItem
                { Value = "2", Text = localization.GetHrResource("Unapply") });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }
        [HttpGet("DDLMethod")]
        public async Task<IActionResult> DDLMethod()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "0", Text = localization.GetResource1("All") });
                lististItems.Insert(1, new SelectListItem
                { Value = "1", Text = localization.GetHrResource("CumulativeCalculation") });
                lististItems.Insert(2, new SelectListItem
                { Value = "2", Text = localization.GetHrResource("DecreasingCalculation") });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }

        [HttpGet("DDlDisciplinaryCaseID")]
        public async Task<IActionResult> DDlDisciplinaryCaseID(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrDisciplinaryCase, long>(d => d.IsDeleted == false, "Id", lang == 2 ? "CaseName2" : "CaseName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDlActionType")]
        public async Task<IActionResult> DDlActionType(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrDisciplinaryActionType, long>("Id", lang == 2 ? "ActionName2" : "ActionName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLLocationsID")]
        public async Task<IActionResult> DDLLocationsID()
        {
            try
            {
                var lang = session.Language;
                var list = await ddlHelper.GetAnyLis<SysDepartment, int>(d => d.TypeId == 2 && d.IsDeleted == false, "Id", lang == 2 ? "Name2" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("EmpIdChanged")]
        public async Task<IActionResult> EmpIdChanged(string EmpId)
        {

            if (string.IsNullOrEmpty(EmpId))
            {
                return Ok(await Result<EmpIdChangedVM>.SuccessAsync("there is no id passed"));
            }

            try
            {
                var checkEmpId = await mainServiceManager.InvestEmployeeService.GetOne(i => i.EmpId == EmpId && i.Isdel == false);
                if (checkEmpId.Succeeded)
                {
                    if (checkEmpId.Data != null)
                    {
                        var item = new EmpIdChangedVM
                        {
                            EmpId = checkEmpId.Data.EmpId,
                            EmpName = checkEmpId.Data.EmpName,
                            BankId = checkEmpId.Data.BankId,
                            BranchId = checkEmpId.Data.BranchId,
                            Gender = checkEmpId.Data.Gender,
                            Iban = checkEmpId.Data.Iban,
                            IdNo = checkEmpId.Data.IdNo,
                            NationalityId = checkEmpId.Data.NationalityId,
                        };
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync(item));
                    }
                    else
                    {
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync($"There is No Employee with this Id:  {EmpId}"));

                    }
                }
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{checkEmpId.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }


        [HttpGet("DDLPolicyID")]
        public async Task<IActionResult> DDLPolicyID(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrInsurancePolicy, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("HRDependent")]
        public async Task<IActionResult> HrDependent(int lang = 1)
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrDependent, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("RadToDependents")]
        public async Task<IActionResult> RadToDependents()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "1", Text = localization.GetMainResource("تابع") });
                lististItems.Insert(1, new SelectListItem
                { Value = "0", Text = localization.GetMainResource("الموظف") });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }

        [HttpGet("DDLJobCity")]
        public async Task<IActionResult> DDLJobCity()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysCites, int>(b => b.IsDeleted == false && b.CountryID == 1, "CityID", session.Language == 2 ? "CityName2" : "CityName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLVacancy")]
        public async Task<IActionResult> DDLVacancy()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrRecruitmentVacancy, long>(d => d.StatusId == 2 && d.IsDeleted == false, "Id", "VacancyName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }



        [HttpGet("DDLJobCountry")]
        public async Task<IActionResult> DDLJobCountry()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<SysCountryVw, long>(d => d.Isdel == false, "CountryId", (session.Language == 2) ? "CountryName2" : "CountryName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }



        [HttpGet("DDLRadGender")]
        public async Task<IActionResult> DDLRadGender()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "1", Text = "ذكر " });
                lististItems.Insert(1, new SelectListItem
                { Value = "0", Text = "انثى" });
                lististItems.Insert(2, new SelectListItem
                { Value = "2", Text = "كلاهما" });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }


        [HttpGet("DDlStatusID")]
        public async Task<IActionResult> DDlStatusID()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrVacancyStatusVw, int>(b => b.Isdel == false, "StatusId", "StatusName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDlVacations")]
        public async Task<IActionResult> DDlVacations()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrVacationsTypeVw, int>(b => b.IsDeleted == false, "VacationTypeId", session.Language == 2 ? "VacationTypeName2" : "VacationTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLTemplateID")]
        public async Task<IActionResult> DDLTemplateID()
        {
            try
            {
                var list = await ddlHelper.GetAnyLis<HrKpiTemplate, long>(d => d.IsDeleted == false, "Id", session.Language == 2 ? "Name2" : "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("RBLApplicantType")]
        public async Task<IActionResult> RBLApplicantType()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(0, new SelectListItem
                { Value = "1", Text = localization.GetCommonResource("personal") });
                lististItems.Insert(1, new SelectListItem
                { Value = "2", Text = localization.GetCommonResource("administrative") });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }



        [HttpGet("HrClearance")]
        public async Task<IActionResult> HrClearance()
        {
            try
            {
                List<SelectListItem> lististItems = new List<SelectListItem>();
                lististItems.Insert(2, new SelectListItem
                { Value = "0", Text = localization.GetCommonResource("all") });
                lististItems.Insert(1, new SelectListItem
                { Value = "1", Text = localization.GetHrResource("VacCleared") });
                lististItems.Insert(2, new SelectListItem
                { Value = "2", Text = localization.GetHrResource("VacNotCleared") });
                return Ok(await Result<object>.SuccessAsync(lististItems, ""));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }




        [HttpGet("EmpNameChanged")]
        public async Task<IActionResult> EmpNameChanged(string EmpName)
        {

            if (string.IsNullOrEmpty(EmpName))
            {
                return Ok(await Result<EmpIdChangedVM>.SuccessAsync("there is No Name passed"));
            }

            try
            {
                var checkEmpName = await mainServiceManager.InvestEmployeeService.GetOne(i => i.EmpName == EmpName && i.Isdel == false);
                if (checkEmpName.Succeeded)
                {
                    if (checkEmpName.Data != null)
                    {
                        var item = new EmpIdChangedVM
                        {
                            EmpId = checkEmpName.Data.EmpId,
                            EmpName = checkEmpName.Data.EmpName,
                            BankId = checkEmpName.Data.BankId,
                            BranchId = checkEmpName.Data.BranchId,
                            Gender = checkEmpName.Data.Gender,
                            Iban = checkEmpName.Data.Iban,
                            IdNo = checkEmpName.Data.IdNo,
                            NationalityId = checkEmpName.Data.NationalityId,
                        };
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync(item));
                    }
                    else
                    {
                        return Ok(await Result<EmpIdChangedVM>.SuccessAsync($"There is No Employee with this Name:  {EmpName}"));

                    }
                }
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{checkEmpName.Status.message}"));
            }
            catch (Exception exp)
            {
                return Ok(await Result<EmpIdChangedVM>.FailAsync($"{exp.Message}"));
            }
        }


        #endregion


        #region  AccDDLists

        [HttpGet("DDLFinYear")]
        public async Task<IActionResult> DDLFinYear(int lang = 1)
        {
            try
            {
                var ddlvm = new DDLViewModel();

                var FinYear = await accServiceManager.AccFinancialYearService.GetAll(x => x.IsDeleted == false && x.FinState == 1 && x.FacilityId == session.FacilityId);
                var DrpFinYear = listHelper.GetFromList<long>(FinYear.Data.Select(s => new DDListItem<long> { Name = s.FinYearGregorian.ToString(), Value = s.FinYear }), hasDefault: false);
                ddlvm.AddList(nameof(DrpFinYear), DrpFinYear);
                return Ok(DrpFinYear);

            }
            catch (Exception ex)

            {
                return Ok(ex.Message);
                //return Ok(await Result<AccFinancialYearDto>.FailAsync($"======= Exp in Acc Periods  add: {ex.Message}"));

            }
        }



        [HttpGet("DDLAccountClose")]
        public async Task<IActionResult> DDLAccountClose()
        {
            var lang = session.Language;

            try
            {
                var list = await ddlHelper.GetAnyLis<AccAccountsCloseType, int>("AccountCloseTypeId", lang == 1 ? "AccountCloseTypeName" : "AccountCloseTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }


        [HttpGet("DDLAccountParent")]
        public async Task<IActionResult> DDLAccountParent()
        {
            var lang = session.Language;

            try
            {
                var list = await ddlHelper.GetAnyLis<AccAccount, int>(d => d.IsDeleted == false && d.IsSub == true && d.FacilityId == session.FacilityId, "AccAccountId", lang == 1 ? "AccAccountName" : "AccAccountName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLAccountGroup")]
        public async Task<IActionResult> DDLAccountGroup()
        {
            var lang = session.Language;

            try
            {
                var list = await ddlHelper.GetAnyLis<AccGroup, int>(d => d.IsDeleted == false && d.FacilityId == session.FacilityId, "AccGroupId", lang == 1 ? "AccGroupName" : "AccGroupName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLCostCenter")]
        public async Task<IActionResult> DDLCostCenter()
        {
            var lang = session.Language;

            try
            {
                var list = await ddlHelper.GetAnyLis<AccCostCenter, int>(d => d.IsDeleted == false && d.FacilityId == session.FacilityId, "CcId", lang == 1 ? "CostCenterName" : "CostCenterName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLAccIsActive")]
        public async Task<IActionResult> DDLAccIsActive()
        {
            try
            {
                List<SelectListItem> listItems = new List<SelectListItem>();

                SelectListItem activeItem = new SelectListItem
                {
                    Value = true.ToString(),
                    Text = localization.GetMainResource("Active")
                };

                SelectListItem inactiveItem = new SelectListItem
                {
                    Value = false.ToString(),
                    Text = localization.GetMainResource("Inactive")
                };

                listItems.Add(activeItem);
                listItems.Add(inactiveItem);

                return Ok(new { Success = true, Data = listItems, ErrorMessage = "" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Data = new List<SelectListItem>(), ErrorMessage = ex.Message });
            }
        }

        [HttpGet("DDLCostCenterParent")]
        public async Task<IActionResult> DDLCostCenterParent()
        {
            var lang = session.Language;

            try
            {
                var list = await ddlHelper.GetAnyLis<AccCostCenterVws, int>(d => d.IsParent == true && d.FacilityId == session.FacilityId, "CcId", lang == 1 ? "CostCenterName" : "CostCenterName2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLReferenceTypeForPM")]
        public async Task<IActionResult> DDLReferenceTypeForPM()
        {
            var lang = session.Language;

            try
            {
                List<int> parentIdList = new List<int>
                {
                    1,20,2,4
                };

                var items = await accServiceManager.AccReferenceTypeService.GetAllVW(x => x.FlagDelete == false && parentIdList.Contains(x.ParentId??0));
              var  res = items.Data.OrderBy(x=>x.ReferenceTypeId).ToList();
                var ddReferenceTypeList = listHelper.GetFromList<long>(items.Data.Select(s => new DDListItem<long> {
                    Name = lang == 1 ? ((s.ReferenceTypeName??"") +" - "+ (s.ParentName??"")) : ((s.ReferenceTypeName2) + " - " +( s.ParentName ?? "")) , Value = s.ReferenceTypeId }),hasDefault:false, defaultText: localization.GetResource1("Choose"));
          

                return Ok(await Result<SelectList>.SuccessAsync(ddReferenceTypeList));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        #endregion
        #region  ProjectsMangement

        [HttpGet("DDLProjectsType")]
        public async Task<IActionResult> DDLProjectsType()
        {
            try
            {
                var lang = session.Language;
                var list = await ddlHelper.GetAnyLis<PmProjectsTypeVw, long>(d => d.IsDeleted == false && d.Id == d.ParentId && d.SystemId == 5, "Id", lang == 2 ? "TypeName" : "TypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        
        [HttpGet("DDLProjectsStages")]
        public async Task<IActionResult> DDLProjectsStages()
        {
            try
            {
        
                var lang = session.Language;
                var list = await ddlHelper.GetAnyLis<PmProjectsStagesVw, long>(d => d.IsDeleted == false && (d.Id == d.ParentId || d.ParentId ==null || d.ParentId ==0) && d.FacilityId==session.FacilityId , "Id", lang == 2 ? "Name" : "Name2");
                return Ok(await Result<SelectList>.SuccessAsync(list));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
    }
}
