using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.DTOs.BCA;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.DTOs.BCM.CM;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCA;
using Logix.Domain.BCM.BCM_CR;
using Logix.Domain.BCM.BCP;
using Logix.Domain.BCM.BIA;
using Logix.Domain.BCM.CM;
using Logix.Domain.BCM.Crises;
using Logix.Domain.BCM.Exercises;
using Logix.Domain.BCM.Framework;
using Logix.Domain.BCM.ITDRP;
using Logix.Domain.BCM.Main;
using Logix.Domain.BCM.Pro;
using Logix.Domain.BCM.WCP;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Logix.API.Controllers
{
    [Route($"api/{ApiConfig.ApiVersion}/[controller]")]
    [ApiController]
    public class DDLApiController : ControllerBase
    {
        private readonly IApiDDLHelper ddlHelper;
        private readonly ILocalizationService localization;
        private readonly ISessionHelper session;
        private readonly ISysConfigurationHelper configHelper;
        private readonly IDDListHelper listHelper;
        private readonly IPermissionHelper permission;

        public DDLApiController(IApiDDLHelper ddlHelper, ISessionHelper session, ISysConfigurationHelper configHelper, IDDListHelper listHelper, ILocalizationService localization, IPermissionHelper permission)
        {
            this.ddlHelper = ddlHelper;
            this.session = session;
            this.configHelper = configHelper;
            this.listHelper = listHelper;
            this.localization = localization;
            this.permission = permission;
        }
        #region Mian

        #region DDLBcmEmployees

        [HttpGet("DDLBcmEmployeesAll")]
        public async Task<IActionResult> DDLBcmEmployeesAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmEmployeeDto>>());
                list = await ddlHelper.GetAnyLis<BcmEmployee, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLEmployee
        [HttpGet("DDLEmployee")]
        public async Task<IActionResult> DDLEmployee()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmEmployeeDto>>());
                list = await ddlHelper.GetAnyLis<BcmEmployee, long>((a => a.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmDepartments

        [HttpGet("DDLBcmDepartmentsAll")]
        public async Task<IActionResult> DDLBcmDepartmentsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmDepartmentDto>>());
                list = await ddlHelper.GetAnyLis<BcmDepartment, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLBcmDepartmentsParents")]
        public async Task<IActionResult> DDLBcmDepartmentsParents()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmDepartmentDto>>());
                list = await ddlHelper.GetAnyLis<BcmDepartment, long>(d => d.IsDeleted == false && d.ParentId == null, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLBcmDepartmentsSubs")]
        public async Task<IActionResult> DDLBcmDepartmentsSubs()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmDepartmentDto>>());
                list = await ddlHelper.GetAnyLis<BcmDepartment, long>(d => d.IsDeleted == false && d.ParentId != null, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLBcmDepartmentsSubsByParent")]
        public async Task<IActionResult> DDLBcmDepartmentsSubsByParent(long id)
        {
            try
            {
                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var list = new SelectList(new List<DDListItem<BcmDepartmentDto>>());
                list = await ddlHelper.GetAnyLis<BcmDepartment, long>(d => d.IsDeleted == false && d.ParentId == id, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmPositions

        [HttpGet("DDLBcmPositionsAll")]
        public async Task<IActionResult> DDLBcmPositionsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmPositionDto>>());
                list = await ddlHelper.GetAnyLis<BcmPosition, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        [HttpGet("DDLBcmPositionsParents")]
        public async Task<IActionResult> DDLBcmPositionsParents()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmPositionDto>>());
                list = await ddlHelper.GetAnyLis<BcmPosition, long>(d => d.IsDeleted == false && d.ParentId == null, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLBcmPositionsSubs")]
        public async Task<IActionResult> DDLBcmPositionsSubs()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmPositionDto>>());
                list = await ddlHelper.GetAnyLis<BcmPosition, long>(d => d.IsDeleted == false && d.ParentId != null, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        [HttpGet("DDLBcmPositionsSubsByParent")]
        public async Task<IActionResult> DDLBcmPositionsSubsByParent(long id)
        {
            try
            {
                if (id <= 0)
                    return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

                var list = new SelectList(new List<DDListItem<BcmPositionDto>>());
                list = await ddlHelper.GetAnyLis<BcmPosition, long>(d => d.IsDeleted == false && d.ParentId == id, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmApplications

        [HttpGet("DDLBcmApplicationsAll")]
        public async Task<IActionResult> DDLBcmApplicationsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmApplicationDto>>());
                list = await ddlHelper.GetAnyLis<BcmApplication, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        //[HttpGet("DDLBcmApplicationsParents")]
        //public async Task<IActionResult> DDLBcmApplicationsParents()
        //{
        //    try
        //    {
        //        var list = new SelectList(new List<DDListItem<BcmApplicationDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmApplication, long>(d => d.IsDeleted == false && d.ParentId == null, "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}

        //[HttpGet("DDLBcmApplicationsSubs")]
        //public async Task<IActionResult> DDLBcmApplicationsSubs()
        //{
        //    try
        //    {
        //        var list = new SelectList(new List<DDListItem<BcmApplicationDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmApplication, long>(d => d.IsDeleted == false && d.ParentId != null, "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}

        //[HttpGet("DDLBcmApplicationsSubsByParent")]
        //public async Task<IActionResult> DDLBcmApplicationsSubsByParent(long id)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //            return Ok(await Result.FailAsync($"{localization.GetMessagesResource("dataRequire")}"));

        //        var list = new SelectList(new List<DDListItem<BcmApplicationDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmApplication, long>(d => d.IsDeleted == false && d.ParentId == id, "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}
        #endregion

        #region DDLBcmLocationAll
        [HttpGet("DDLBcmLocationAll")]
        public async Task<IActionResult> DDLBcmLocationAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLocationDto>>());
                list = await ddlHelper.GetAnyLis<BcmLocation, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmContacts
        [HttpGet("DDLBcmContactsAll")]
        public async Task<IActionResult> DDLBcmContactsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmContactDto>>());
                list = await ddlHelper.GetAnyLis<BcmContact, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmVendors

        [HttpGet("DDLBcmVendorsAll")]
        public async Task<IActionResult> DDLBcmVendorsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmVendorDto>>());
                list = await ddlHelper.GetAnyLis<BcmVendor, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmDocuments

        [HttpGet("DDLBcmDocuments")]
        public async Task<IActionResult> DDLBcmDocuments()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmDocumentDto>>());
                list = await ddlHelper.GetAnyLis<BcmDocument, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmVendorServicings

        [HttpGet("DDLBcmVendorServicingsAll")]
        public async Task<IActionResult> DDLBcmVendorServicingsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmVendorServicingDto>>());
                list = await ddlHelper.GetAnyLis<BcmVendorServicing, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmSkills

        [HttpGet("DDLBcmSkillsAll")]
        public async Task<IActionResult> DDLBcmSkillsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmSkillDto>>());
                list = await ddlHelper.GetAnyLis<BcmSkill, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLTimeLines
        [HttpGet("DDLTimeLines")]
        public async Task<IActionResult> DDLTimeLines() //LookupCategory 27
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 27), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLCountries
        [HttpGet("DDLCountries")]
        public async Task<IActionResult> DDLCountries() //LookupCategory 1
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 1), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLLocationTypes
        [HttpGet("DDLLocationTypes")]
        public async Task<IActionResult> DDLLocationTypes() //LookupCategory 2
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 2), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLDocumentTypes
        [HttpGet("DDLDocumentTypes")]
        public async Task<IActionResult> DDLDocumentTypes() //LookupCategory 3
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 3), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLProcessActivityClassificationTypes
        [HttpGet("DDLProcessActivityClassificationTypes")]
        public async Task<IActionResult> DDLProcessActivityClassificationTypes() //LookupCategory 4
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 4), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLProActivity
        [HttpGet("DDLProActivity")]
        public async Task<IActionResult> DDLProActivity() //DDLProActivity 
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmProActivityDto>>());
                list = await ddlHelper.GetAnyLis<BcmProActivity, long>((d => d.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLAttendanceTypes
        [HttpGet("DDLAttendanceTypes")]
        public async Task<IActionResult> DDLAttendanceTypes() //LookupCategory 5
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 5), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLTeamTypes
        [HttpGet("DDLTeamTypes")]
        public async Task<IActionResult> DDLTeamTypes() //LookupCategory 20
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 20), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLTeamAlls
        [HttpGet("DDLTeamAlls")]
        public async Task<IActionResult> DDLTeamAlls() //DDLTeamAlls 
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmTeamDto>>());
                list = await ddlHelper.GetAnyLis<BcmTeam, long>((d => d.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLApplication
        [HttpGet("DDLApplication")]
        public async Task<IActionResult> DDLApplication() //Application 
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmApplicationDto>>());
                list = await ddlHelper.GetAnyLis<BcmApplication, long>((d => d.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLResolutionStates
        [HttpGet("DDLResolutionStates")]
        public async Task<IActionResult> DDLResolutionStates() //LookupCategory 21
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 21), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLActivityClassifications
        [HttpGet("DDLActivityClassifications")]
        public async Task<IActionResult> DDLActivityClassifications() //LookupCategory 22
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 22), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLAssessmentClassifications
        [HttpGet("DDLAssessmentClassifications")]
        public async Task<IActionResult> DDLAssessmentClassifications() //LookupCategory 23
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 23), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLStageRequirements
        [HttpGet("DDLStageRequirements")]
        public async Task<IActionResult> DDLStageRequirements() //LookupCategory 24
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 24), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #endregion

        #region DDLCrisesState
        [HttpGet("DDLAllCrisesState")]
        public async Task<IActionResult> DDLAllCrisesState() //LookupCategory 25
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 60), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmCmpCriseEvent
        [HttpGet("DDLBcmCmpCriseEvent")]
        public async Task<IActionResult> DDLBcmCmpCriseEvent() // CruseEvent
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpCriseEventDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpCriseEvent, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion
        #region DDLBcmCmpCrisisManagementPlans
        [HttpGet("DDLBcmCmpCrisisManagementPlan")]
        public async Task<IActionResult> DDLBcmCmpCrisisManagementPlan() //  ListBcmCmpCrisisManagementPlan
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpCrisisManagementPlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpCrisisManagementPlan, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));



            }
        }
        #endregion

        #region DDLImprovementActionPlan
        [HttpGet("DDLImprovementActionPlan")]
        public async Task<IActionResult> DDLImprovementActionPlan() // CruseEvent
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBcaImprovementActionPlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmBcaImprovementActionPlanVw, long>((c => c.IsDeleted == false), "Id", "ImprovementPlanName");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLBcmExternalCommunicationChannel
        [HttpGet("DDLBcmExternalCommunicationChannel")]
        public async Task<IActionResult> DDLBcmExternalCommunicationChannel() // 
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmExternalCommunicationChannelDto>>());
                list = await ddlHelper.GetAnyLis<BcmExternalCommunicationChannel, long>((c => c.IsDeleted == false), "Id", "ExtCommunicationChannelName");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLITServiceApp
        [HttpGet("DDLITServiceApp")]
        public async Task<IActionResult> DDLITServiceApp() // ITServiceApp
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmITServiceAppDto>>());
                list = await ddlHelper.GetAnyLis<BcmITServiceApp, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLBcmCmpAssetTypes
        [HttpGet("DDLBcmCmpAssetTypes")]
        public async Task<IActionResult> DDLBcmCmpAssetTypes() //  DDLBcmCmpAssetType
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpAssetTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpAssetType, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }

        #endregion

        #region DDLBcmCmpCasues

        [HttpGet("DDLBcmCmpCasues")]
        public async Task<IActionResult> DDLBcmCmpCasues()  //  DDLBcmCmpCasue

        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpCasueDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpCasue, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion
        #region DDLBcmCmpCommandCenters
        [HttpGet("DDLBcmCmpCommandCenters")]
        public async Task<IActionResult> DDLBcmCmpCommandCenters()  //  BcmCmpCommandCenters

        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpCommandCenterDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpCommandCenter, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLCrisisClassification
        [HttpGet("DDLCrisisClassification")]
        public async Task<IActionResult> DDLCrisisClassification()  //  BcmCmpCriseType

        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpCriseTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpCriseType, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLBcmCmpManagmentPlan
        [HttpGet("DDLBcmCmpManagmentPlan")]
        public async Task<IActionResult> DDLBcmCmpManagmentPlan()  // Crises Managment plan 

        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpCrisisManagementPlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpCrisisManagementPlan, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLBcmCmpEventManagmentPlan
        [HttpGet("DDLBcmCmpEventManagmentPlan")]
        public async Task<IActionResult> DDLBcmCmpEventManagmentPlan()  // CrisesEvent Managment plan 

        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpCrisisEventManagementPlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpCrisisEventManagementPlan, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLPlanType
        [HttpGet("DDLPlanType")]
        public async Task<IActionResult> DDLPlanType() //DDLPlanType 61
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 61), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmCrImpactsLookUp
        [HttpGet("DDLBcmCrImpactsLookUp")]
        public async Task<IActionResult> DDLBcmCrImpactsLookUp()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCrImpactsLookUpDto>>());
                list = await ddlHelper.GetAnyLis<BcmCrImpactsLookUp, long>((c => c.IsDeleted == false), "Value", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion


        #region DDLBcmCrLikelyHoodLookUp
        [HttpGet("BcmCrLikelyHoodLookUp")]
        public async Task<IActionResult> BcmCrLikelyHoodLookUp()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCrLikelyHoodLookUpDto>>());
                list = await ddlHelper.GetAnyLis<BcmCrLikelyHoodLookUp, long>((c => c.IsDeleted == false), "Value", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLAllBcmEtExercise
        [HttpGet("DDLAllBcmEtExercise")]
        public async Task<IActionResult> DDLAllBcmEtExercise()  //  BcmEtExercise

        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmEtExerciseDto>>());
                list = await ddlHelper.GetAnyLis<BcmEtExercise, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLExercisesState
        [HttpGet("DDLExercisesState")]
        public async Task<IActionResult> DDLExercisesState() //DDLExercisesState 62
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 62), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLTestFrequency
        [HttpGet("DDLTestFrequency")]
        public async Task<IActionResult> DDLTestFrequency() //DDLTestFrequency 63
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 63), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmPlanType
        [HttpGet("DDLBcmPlanType")]
        public async Task<IActionResult> DDLBcmPlanType() //BcmPlanType
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmPlansTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmPlansType, long>((d => d.IsDeleted == false), "Id", "PlansTypesName");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmWcpWcplan
        [HttpGet("DDLBcmWcpWcplan")]
        public async Task<IActionResult> DDLBcmWcpWcplan()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmWcpWcplanDto>>());
                list = await ddlHelper.GetAnyLis<BcmWcpWcplan, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmPlan
        [HttpGet("DDLBcmPlan")]
        public async Task<IActionResult> DDLBcmPlan() //BcmPlanType
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmPlansDto>>());
                list = await ddlHelper.GetAnyLis<BcmPlans, long>((d => d.IsDeleted == false), "Id", "PlanName");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion


        #region BIA
        #region DDLBcmBiaApprovals

        [HttpGet("DDLBcmBiaApprovalsAll")]
        public async Task<IActionResult> DDLBcmBiaApprovalsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaApprovalDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaApproval, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaAssessments

        [HttpGet("DDLBcmBiaAssessmentsAll")]
        public async Task<IActionResult> DDLBcmBiaAssessmentsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaAssessmentDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaAssessment, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaBFCategories

        [HttpGet("DDLBcmBiaBFCategoriesAll")]
        public async Task<IActionResult> DDLBcmBiaBFCategoriesAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaBFCategoryDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaBFCategory, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLBFOOptionList

        [HttpGet("DDLBFOOptionList")]
        public async Task<IActionResult> DDLBFOOptionList()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 26), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmCRPlanMapAll
        [HttpGet("DDLBcmCRPlanMapAll")]
        public async Task<IActionResult> DDLBcmCRPlanMapAll() // BcmCrCrisisResponsePlan
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCrCrisisResponsePlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmCrCrisisResponsePlan, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmBiaBFOptions

        [HttpGet("DDLBcmBiaBFOptionsAll")]
        public async Task<IActionResult> DDLBcmBiaBFOptionsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaBFOptionDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaBFOption, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaBFOptionDetails

        [HttpGet("DDLBcmBiaBFOptionDetailsAll")]
        public async Task<IActionResult> DDLBcmBiaBFOptionDetailsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaBFOptionDetailDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaBFOptionDetail, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaCompletionHistories

        [HttpGet("DDLBcmBiaCompletionHistoriesAll")]
        public async Task<IActionResult> DDLBcmBiaCompletionHistoriesAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaCompletionHistoryDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaCompletionHistory, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaDependencies

        [HttpGet("DDLBcmBiaDependenciesAll")]
        public async Task<IActionResult> DDLBcmBiaDependenciesAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaDependencyDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaDependency, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion


        #region DDLBIAStates
        [HttpGet("DDLBIAStates")]
        public async Task<IActionResult> DDLBIAStates() //LookupCategory 28
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 28), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBIAClasses
        [HttpGet("DDLBIAClasses")]
        public async Task<IActionResult> DDLBIAClasses() //LookupCategory 29
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 29), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion


        #region DDLBIACategories
        [HttpGet("DDLBIACategories")]
        public async Task<IActionResult> DDLBIACategories() //LookupCategory 28
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 30), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLDependencyCategories
        [HttpGet("DDLDependencyCategories")]
        public async Task<IActionResult> DDLDependencyCategories() //LookupCategory 28
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 31), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion


        //#region DDLBcmCRTeamMember
        //[HttpGet("DDLBcmCRTeamMemberAll")]
        //public async Task<IActionResult> DDLBcmCRTeamMemberAll() // CR-TeamMember
        //{
        //    try
        //    {
        //        var list = new SelectList(new List<DDListItem<BcmCrCrisesResponeTeamDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmCrCrisesResponeTeam, long>((c => c.IsDeleted == false), "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));


        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}
        //#endregion
        #region DDLBcmBiaDependencyOwners

        [HttpGet("DDLBcmBiaDependencyOwnersAll")]
        public async Task<IActionResult> DDLBcmBiaDependencyOwnersAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaDependencyOwnerDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaDependencyOwner, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaImpacts

        [HttpGet("DDLBcmBiaImpactsAll")]
        public async Task<IActionResult> DDLBcmBiaImpactsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaImpactDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaImpact, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaImpactCriterias

        [HttpGet("DDLBcmBiaImpactCriteriasAll")]
        public async Task<IActionResult> DDLBcmBiaImpactCriteriasAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaImpactCriteriaDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaImpactCriteria, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaImpactPeriods

        [HttpGet("DDLBcmBiaImpactPeriodsAll")]
        public async Task<IActionResult> DDLBcmBiaImpactPeriodsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaImpactPeriodDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaImpactPeriod, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaInterRelatedActivities

        [HttpGet("DDLBcmBiaInterRelatedActivitiesAll")]
        public async Task<IActionResult> DDLBcmBiaInterRelatedActivitiesAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaInterRelatedActivityDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaInterRelatedActivity, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion


        #region DDLBcmTeamMemberRole

        [HttpGet("DDLBcmTeamMembersRole")]
        public async Task<IActionResult> DDLBcmTeamMembersRole()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmTeamMembersRoleDto>>());
                list = await ddlHelper.GetAnyLis<BcmTeamMembersRole, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));


            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion


        #region DDLBcmBiaMMRs

        [HttpGet("DDLBcmBiaMMRsAll")]
        public async Task<IActionResult> DDLBcmBiaMMRsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaMMRDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaMMR, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaPeriodImpacts

        [HttpGet("DDLBcmBiaPeriodImpactsAll")]
        public async Task<IActionResult> DDLBcmBiaPeriodImpactsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaPeriodImpactDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaPeriodImpact, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaReferences

        [HttpGet("DDLBcmBiaReferencesAll")]
        public async Task<IActionResult> DDLBcmBiaReferencesAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaReferenceDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaReference, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaResourcesRequireds

        [HttpGet("DDLBcmBiaResourcesRequiredsAll")]
        public async Task<IActionResult> DDLBcmBiaResourcesRequiredsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaResourcesRequiredDto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaResourcesRequired, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmBiaRPOs

        [HttpGet("DDLBcmBiaRPOsAll")]
        public async Task<IActionResult> DDLBcmBiaRPOsAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBiaRPODto>>());
                list = await ddlHelper.GetAnyLis<BcmBiaRPO, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion



        #endregion

        #region BCP
        #region DDLBcmBcpPlansAll

        [HttpGet("DDLBcmBcpPlansAll")]
        public async Task<IActionResult> DDLBcmBcpPlansAll()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBcpPlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmBcpPlan, long>(d => d.IsDeleted == false, "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion


        #endregion

        #region DDLContactLevels
        [HttpGet("DDLContactLevels")]
        public async Task<IActionResult> DDLContactLevels() //LookupCategory 25 change it to 52
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 52), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {


                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLProActivities
        [HttpGet("DDLProActivities")]
        public async Task<IActionResult> DDLProActivities()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmProActivityDto>>());
                list = await ddlHelper.GetAnyLis<BcmProActivity, long>((a => a.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLDocuments

        [HttpGet("DDLDocuments")]
        public async Task<IActionResult> DDLDocuments()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmDocumentDto>>());
                list = await ddlHelper.GetAnyLis<BcmDocument, long>((a => a.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLLocations

        [HttpGet("DDLLocations")]
        public async Task<IActionResult> DDLLocations()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLocationDto>>());
                list = await ddlHelper.GetAnyLis<BcmLocation, long>((a => a.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLVendor

        [HttpGet("DDLVendor")]
        public async Task<IActionResult> DDLVendor()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmVendorDto>>());
                list = await ddlHelper.GetAnyLis<BcmVendor, long>((a => a.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLBcmItdrpPlan

        [HttpGet("DDLBcmItdrpPlan")]
        public async Task<IActionResult> DDLBcmItdrpPlan()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmItdrpPlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmItdrpPlan, long>((a => a.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }

            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmPeriodicRecoverTestsType

        [HttpGet("DDLBcmPeriodicRecoverTestsType")]
        public async Task<IActionResult> DDLBcmPeriodicRecoverTestsType()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmItdrpPeriodicRecoverTestsTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmItdrpPeriodicRecoverTestsType, long>((a => a.IsDeleted == false), "Id", "RecoveryTestTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmItdrpServicesandApp

        [HttpGet("DDLBcmItdrpServicesandApp")]
        public async Task<IActionResult> DDLBcmItdrpServicesandApp()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmItdrpServicesandAppDto>>());
                list = await ddlHelper.GetAnyLis<BcmItdrpServicesandApp, long>((a => a.IsDeleted == false), "Id", "ItServiceName");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLWcpInformationType

        [HttpGet("DDLWcpInformationType")]
        public async Task<IActionResult> DDLWcpInformationType()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmWcpInformationTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmWcpInformationType, long>((a => a.IsDeleted == false), "Id", "InformationType");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLBcmCmpTargetAudianceType
        [HttpGet("DDLBcmCmpTargetAudianceType")]
        public async Task<IActionResult> DDLBcmCmpTargetAudianceType() //  list cmpTargetAudianceType
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmpTargetAudianceTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmpTargetAudianceType, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        //#region DDLBcmCmpTargetAudianceType
        //[HttpGet("DDLBcmCmpTargetAudianceType")]
        //public async Task<IActionResult> DDLBcmCmpTargetAudianceType() //  list TargetAudianceType
        //{
        //    try
        //    {
        //        var list = new SelectList(new List<DDListItem<BcmCmpTargetAudianceTypeDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmCmpTargetAudianceType, long>((c => c.IsDeleted == false), "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));

        //    }
        //}
        //#endregion


        #region DDLBcmCRResponseTeam
        [HttpGet("DDLBcmCRResponseTeam")]
        public async Task<IActionResult> DDLBcmCRResponseTeam() // Cr_CRTeam
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmTeamDto>>());
                list = await ddlHelper.GetAnyLis<BcmTeam, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLApprovalStateITPlan
        [HttpGet("DDLApprovalStateITPlan")]
        public async Task<IActionResult> DDLApprovalStateITPlan() //LookupCategory 26 change number 26 to number 50
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 50), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLActionIsEffective
        [HttpGet("DDLActionIsEffective")]
        public async Task<IActionResult> DDLActionIsEffective() //LookupCategory 27 change it to 53
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 53), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion 

        #region DDLExternalOrInternal
        [HttpGet("DDLExternalOrInternal")]
        public async Task<IActionResult> DDLExternalOrInternal() //LookupCategory 28 change it to 54
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 54), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmItdrpPeriodicRecoverTestsType
        [HttpGet("DDLBcmItdrpPeriodicRecoverTestsType")]
        public async Task<IActionResult> DDLBcmItdrpPeriodicRecoverTestsType() // ITServiceApp
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmItdrpPeriodicRecoverTestsTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmItdrpPeriodicRecoverTestsType, long>((c => c.IsDeleted == false), "Id", "RecoveryTestTypeName");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLLocationTypesITPlan
        [HttpGet("DDLLocationTypesITPlan")]
        public async Task<IActionResult> DDLLocationTypesITPlan() //LookupCategory 2
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 51), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmBcpCommunicationChannelType
        [HttpGet("DDLBcmBcpCommunicationChannelType")]
        public async Task<IActionResult> DDLBcmBcpCommunicationChannelType() // ITServiceApp
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmBcpCommunicationChannelTypeDto>>());
                list = await ddlHelper.GetAnyLis<BcmBcpCommunicationChannelType, long>((c => c.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion

        #region DDLCommunicationState
        [HttpGet("DDLCommunicationState")]
        public async Task<IActionResult> DDLCommunicationState() //LookupCategory 25
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 64), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion 

        #region DDLStorageType
        [HttpGet("DDLStorageType")]
        public async Task<IActionResult> DDLStorageType() //LookupCategory 25
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 65), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLInternalAuditStatus
        [HttpGet("DDLInternalAuditStatus")]
        public async Task<IActionResult> DDLInternalAuditStatus() //LookupCategory 27 change it to 53
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 55), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion



        #region DDLApprovalState
        [HttpGet("DDLApprovalState")]
        public async Task<IActionResult> DDLApprovalState() //LookupCategory 26
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 26), "Id", "Name");

                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 29), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
        #region DDLAuidtFor
        [HttpGet("DDLAuidtFor")]
        public async Task<IActionResult> DDLAuidtFor() //LookupCategory 29//id=39,40

        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 64), "Id", "Name");

                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLBcmCrCrisisResponsePlan
        [HttpGet("DDLBcmCrCrisisResponsePlan")]
        public async Task<IActionResult> DDLBcmCrCrisisResponsePlan()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCrCrisisResponsePlanDto>>());
                list = await ddlHelper.GetAnyLis<BcmCrCrisisResponsePlan, long>((d => d.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLFuncOrDepart
        [HttpGet("DDLFuncOrDepart")]
        public async Task<IActionResult> DDLFuncOrDepart(long typeId) //LookupCategory 29//id=39,40
        {
            try
            {
                if (typeId == 1)
                {
                    var depList = new SelectList(new List<DDListItem<BcmFunctionDto>>());
                    depList = await ddlHelper.GetAnyLis<BcmFunction, long>((d => d.IsDeleted == false), "Id", "Name");
                    return Ok(await Result<SelectList>.SuccessAsync(depList, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
                }
                else if (typeId == 2)
                {
                    var funList = new SelectList(new List<DDListItem<BcmDepartmentDto>>());
                    funList = await ddlHelper.GetAnyLis<BcmDepartment, long>((d => d.IsDeleted == false), "Id", "Name");
                    return Ok(await Result<SelectList>.SuccessAsync(funList, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
                }

                return Ok(await Result<SelectList>.FailAsync($"الرقم غير صحيح"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));

            }
        }
        #endregion



        //#region DDLApprovalStateITPlan
        //[HttpGet("DDLApprovalStateITPlan")]
        //public async Task<IActionResult> DDLApprovalStateITPlan() //LookupCategory 26
        //{
        //    try
        //    {
        //        var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 26), "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}
        //#endregion

        //#region DDLBcmItdrpPeriodicRecoverTestsType
        //[HttpGet("DDLBcmItdrpPeriodicRecoverTestsType")]
        //public async Task<IActionResult> DDLBcmItdrpPeriodicRecoverTestsType() // ITServiceApp
        //{
        //    try
        //    {
        //        var list = new SelectList(new List<DDListItem<BcmItdrpPeriodicRecoverTestsTypeDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmItdrpPeriodicRecoverTestsType, long>((c => c.IsDeleted == false), "Id", "RecoveryTestTypeName");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));

        //    }
        //}
        //#endregion

        //#region DDLActionIsEffective
        //[HttpGet("DDLActionIsEffective")]
        //public async Task<IActionResult> DDLActionIsEffective() //LookupCategory 27
        //{
        //    try
        //    {
        //        var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
        //        list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 27), "Id", "Name");
        //        return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(await Result.FailAsync(ex.Message));
        //    }
        //}
        //#endregion

        #region DDLApprovalStates
        [HttpGet("DDLApprovalStates")]
        public async Task<IActionResult> DDLApprovalStates() //LookupCategory 25
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 25), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLFrpStatus
        [HttpGet("DDLFrpStatus")]
        public async Task<IActionResult> DDLFrpStatus() //LookupCategory 66
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 66), "Id", "Name");

                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLWrittenAgreement
        [HttpGet("DDLWrittenAgreement")]
        public async Task<IActionResult> DDLWrittenAgreement() //LookupCategory 67
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 67), "Id", "Name");

                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion



        #region DDLImpact
        [HttpGet("DDLImpact")]
        public async Task<IActionResult> DDLImpact() //LookupCategory 9
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 9), "Value", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLLiklyHood
        [HttpGet("DDLLiklyHood")]
        public async Task<IActionResult> DDLLiklyHood() //LookupCategory 10
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 10), "Value", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region Type of Disruption
        [HttpGet("DDLTypeDisruption")]
        public async Task<IActionResult> DDLTypeDisruption()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((t => t.IsDeleted == false && t.IsActive == true &&  t.BcmLookupCategoryId == 68), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));

            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }

        }
        #endregion

        #region allThreadClass
        [HttpGet("allThreadClass")]
        public async Task<IActionResult> allThreadClass() //ThreadClass 
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCrThreatsScenarioDto>>());
                list = await ddlHelper.GetAnyLis<BcmCrThreatsScenario, long>((d => d.IsDeleted == false), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        #endregion

        #region DDRequestApprovalStatus
        [HttpGet("DDRequestApprovalStatus")]
        public async Task<IActionResult> DDRequestApprovalStatus() //Request Approval Status 
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmCmApprovalSateDto>>());
                list = await ddlHelper.GetAnyLis<BcmCmApprovalSate, long>((d => d.IsDeleted == false), "Value", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }

        #endregion

        #region DDLSkillCategory
        [HttpGet("DDLSkillCategory")]
        public async Task<IActionResult> DDLSkillCategory()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 69), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion

        #region DDLResourcesCategory
        [HttpGet("DDLResourcesCategory")]
        public async Task<IActionResult> DDLResourcesCategory()
        {
            try
            {
                var list = new SelectList(new List<DDListItem<BcmLookupDataDto>>());
                list = await ddlHelper.GetAnyLis<BcmLookupData, long>((d => d.IsDeleted == false && d.IsActive == true && d.BcmLookupCategoryId == 70), "Id", "Name");
                return Ok(await Result<SelectList>.SuccessAsync(list, $"{localization.GetMessagesResource("RetrieveDDLSuccessfully")}"));
            }
            catch (Exception ex)
            {
                return Ok(await Result.FailAsync(ex.Message));
            }
        }
        #endregion
    }

}