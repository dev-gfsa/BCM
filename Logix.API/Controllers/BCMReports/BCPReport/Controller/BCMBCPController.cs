using Logix.API.Controllers.BCM.BCP;
using Logix.API.Controllers.BCMReports.BCAReport.DevReport;
using Logix.API.Controllers.BCMReports.BCPReport.DevReport;
using Logix.API.Controllers.BCMReports.BCPReport.ViewModel;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.BCP;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.BCPReport.Controller
{
	public class BCMBCPController : BaseBCMBCPApiController
	{
		private readonly string[] _includes = { nameof(BcmBcpPlanDto.BcmDepartment), nameof(BcmBcpPlanDto.BcmEmployee), nameof(BcmBcpPlanDto.ApprovalState), nameof(BcmBcpPlanDto.BCPLead) };
		private readonly IBCMBCPServiceManager _BCPServiceManager;
		private readonly string _includesBcmBcpPlanReviewer = nameof(BcmBcpPlanReviewerDto.BcmEmployee);
		private readonly string _includesBcpPlanAuthor = nameof(BcmBcpPlanAuthorDto.BcmEmployee);
		private readonly string[] _includesBcpPlanLocation = { nameof(BcmBcpPlanLocationDto.BcmBcpPlan), nameof(BcmBcpPlanLocationDto.BcmLocation), nameof(BcmBcpPlanLocationDto.LocationType) };
		private readonly string _includesCommunicationplan = nameof(BcmBcpCommunicationplanDto.Owner);
		private readonly string[] _includesBcmBcpRole = { nameof(BcmBcpRoleDto.BcmBcpPlan), nameof(BcmBcpRoleDto.BcmEmployee), nameof(BcmBcpRoleDto.Alternative) };
		private readonly string[] _includesBcpCommunicationplan = { nameof(BcmBcpCommunicationplanDto.PlanId), nameof(BcmBcpCommunicationplanDto.Owner) };

		private readonly string[] _PlanDocumenincludes = { nameof(BcmBcpPlanDocumentDto.BcmBcpPlan), nameof(BcmBcpPlanDocumentDto.BcmDocument) };

		public BCMBCPController(IBCMBCPServiceManager BCPServiceManager)
		{
			this._BCPServiceManager = BCPServiceManager;
		}
		[HttpGet("Index")]
		public async Task<IActionResult> Index(long Id)
		{

			try
			{


				var Plan = await _BCPServiceManager.BcmBcpPlanService.GetOne(x => x.Id == Id && x.IsDeleted == false, _includes);
				if (!Plan.Succeeded)
				{
					return Ok("Internal server error");
				}
				var plans = Plan.Data;

				var PlanAuthor = await _BCPServiceManager.BcmBcpPlanAuthorService.GetAll(x => x.BcmBcpPlanId == Id && x.IsDeleted == false, _includesBcpPlanAuthor);
				var PlanAuthors = PlanAuthor.Data.ToList() ?? new List<BcmBcpPlanAuthorDto>();

				var Reviewer = await _BCPServiceManager.BcmBcpPlanReviewerService.GetAll(x => x.BcmBcpPlanId == Id && x.IsDeleted == false, _includesBcmBcpPlanReviewer);
				var Reviewers = Reviewer.Data.ToList() ?? new List<BcmBcpPlanReviewerDto>();

				var PlanRole = await _BCPServiceManager.BcmBcpRoleService.GetAll(x => x.BcmBcpPlanId == Id && x.IsDeleted == false, _includesBcmBcpRole);
				var PlanRoles = PlanRole.Data.ToList() ?? new List<BcmBcpRoleDto>();

				var Applaction = await _BCPServiceManager.BcmBcpScopeAppService.GetAllVW(x => x.PlanId == Id && x.IsDeleted == false);
				var Applactions = Applaction.Data.ToList() ?? new List<BcmBcpScopeAppVw>();

				var Pro = await _BCPServiceManager.BcmBcpScopeProService.GetAllVW(x => x.PlanId == Id && x.IsDeleted == false);
				var Pros = Pro.Data.ToList() ?? new List<BcmBcpScopeProVw>();

				var Service = await _BCPServiceManager.BcmBcpScopeServService.GetAllVW(x => x.PlanId == Id && x.IsDeleted == false);
				var Services = Service.Data.ToList() ?? new List<BcmBcpScopeServVw>();

				var Vendor = await _BCPServiceManager.BcmBcpScopeVendorService.GetAllVW(x => x.PlanId == Id && x.IsDeleted == false);
				var Vendors = Vendor.Data.ToList() ?? new List<BcmBcpScopeVendorVw>();

				var Loction = await _BCPServiceManager.BcmBcpPlanLocationService.GetAll(x => x.BcmBcpPlanId == Id && x.IsDeleted == false, _includesBcpPlanLocation);
				var Loctions = Loction.Data.ToList() ?? new List<BcmBcpPlanLocationDto>();

				var InternalBcmcontact = await _BCPServiceManager.BcmBcpInternalBcmcontactService.GetAllVW(x => x.PlanId == Id && x.IsDeleted == false);
				var InternalBcmcontacts = InternalBcmcontact.Data.ToList() ?? new List<BcmBcpInternalBcmcontactVw>();

				var OtherContact = await _BCPServiceManager.BcmBcpBcpotherContactService.GetAll(x => x.PlanId == Id && x.IsDeleted == false);
				var OtherContacts = OtherContact.Data.ToList() ?? new List<BcmBcpBcpotherContactDto>();

				var EmergencyContact = await _BCPServiceManager.BcmBcpEmergencyContactService.GetAll(x => x.PlanId == Id && x.IsDeleted == false);
				var EmergencyContacts = EmergencyContact.Data.ToList() ?? new List<BcmBcpEmergencyContactDto>();
				var initi= await _BCPServiceManager.BcmBcpInitialResponseService.GetAll(i=>i.IsDeleted == false && i.PlanId==Id);
				var Initial = initi.Data.ToList() ?? new List<BcmBcpInitialResponseDto>();


                var RelatedPlan = await _BCPServiceManager.BcmBcpRelatedPlanService.GetAllVW(x => x.PlanId == Id && x.IsDeleted == false);
				var RelatedPlans = RelatedPlan.Data.ToList() ?? new List<BcmBcpRelatedPlansVw>();

				var RecoveryActivity = await _BCPServiceManager.BcmBcpRecoveryActivityPlanService.GetAllVW(x => x.BcmBcpPlanId == Id && x.IsDeleted == false);
				var RecoveryActivitys = RecoveryActivity.Data.ToList() ?? new List<BcmBcpRecoveryActivityPlansVw>();
				var vendorcontact = await _BCPServiceManager.BcmBcpVendorContactService.GetAllVW(c=>c.IsDeleted==false && c.PlanId==Id);
				var vendorcontacts = vendorcontact.Data.ToList() ?? new List<BcmBcpVendorContactVw>();


                var RelatedExcersise = await _BCPServiceManager.BcmBcpRelatedExcersiseService.GetAllVW(x => x.PlanId == Id && x.IsDeleted == false);
				var RelatedExcersises = RelatedExcersise.Data.ToList() ?? new List<BcmBcpRelatedExcersiseVw>();
				BCMBCPReport report = new BCMBCPReport();

				var BCP = new BCMBCPVM()
				{
					bcmBcpPlan = plans,
					PlanReviewer = Reviewers,
					BcpPlanAuthor = PlanAuthors,
					RelatedPlans = RelatedPlans,
					RelatedExcersises = RelatedExcersises,
					BcpRoles = PlanRoles,
					BcpBcpotherContactDtos = OtherContacts,
					BcpInternalBcmcontacts = InternalBcmcontacts,
					BcpScopeVendors = Vendors,
					PlanLocation = Loctions,
					ScopePros = Pros,
					ScopeServ = Services,
					scopeApps = Applactions,
					BcpEmergencyContactDtos = EmergencyContacts,
					RecoveryActivityPlans = RecoveryActivitys,
					InitialResponse= Initial,
					BcpVendorContacts= vendorcontacts


                };
				BCMBCPReport bcpReport = new BCMBCPReport();
				bcpReport.DataSource = new List<object>() { BCP };

				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				bcpReport.ExportToPdf(reportStream);
				reportStream.Position = 0;

				// إرجاع الملف كـ PDF
				return File(reportStream, "application/pdf", $"Report_{Id}.pdf");
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return StatusCode(500, "Internal server error");
			}
		}
	}

}