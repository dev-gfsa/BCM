using Logix.Domain.BCM.CDI;

namespace MVCReport.Reports.CDI.ViewModels
{
	public class CDIViewModel
	{
		public BcmCdiMasterListDocumentsVw MasterListDocument { get; set; }
		public List<BcmCdiReviewingAuthorityVw> ReviewingAuthority { get; set; }
		public List<BcmCdiApprovingAuthorityVw> ApprovingAuthority { get; set; }

		public BcmCdiMasterListofRecordsItVw CdiMasterListofRecordsIt { get; set; }



	}
	public class ChangeRequestVM
	{
		public BcmCdiDocumentChangeRequestVw DocumentChangeRequest { get; set; }
		public List<BcmCdiActionTakenbyQualityTeamVw> ActionTakenbyQualityTeam { get; set; }
		public List<BcmCdiEffectedDocumentsWithChangeVw> EffectedDocumentsWithChange { get; set; }
	}
}
