using Logix.Application.DTOs.BCM.BIA;

namespace Logix.API.Controllers.BCMReports.BIAReport.ViewModel
{
	public class BCMBIABiaAssessmentVW
	{
		public BcmBiaAssessmentDto Assessment { get; set; }

		public List<BcmBiaAuthorDto> Authors { get; set; }
		public List<BcmBiaMMRDto> MMRs { get; set; }

		public List<BcmBiaReviewerDto?> Reviewers { get; set; }

		public List<BcmBiaResourcesRequiredDto?> ResourcesRequired { get; set; }

		public List<BcmBiaRPODto?> RPO { get; set; }

		public List<BcmBiaApprovalDto?> Approvals { get; set; }

		public List<BcmBiaInterRelatedActivityDto?> RecoveriesActivities { get; set; }
		public List<BcmBiaDependencyDto?> Dependencys { get; set; }

		public List<BcmBiaBFCategoryVW?> BFCategories { get; set; }

		
	}
}
