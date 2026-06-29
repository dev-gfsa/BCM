using Logix.Domain.BCM.CDI;

namespace Logix.API.Controllers.BCMReports.CDIReport.ViewModel
{
	public class BCMCDIVM
	{
		public BcmCdiMasterListDocumentsVw MasterListDocument { get; set; }
		public List<BcmCdiReviewingAuthorityVw> ReviewingAuthority { get; set; }
		public List<BcmCdiApprovingAuthorityVw> ApprovingAuthority { get; set; }

		public BcmCdiMasterListofRecordsItVw CdiMasterListofRecordsIt { get; set; }
	}
	public class BCMChangeRequestVM
	{
		public BcmCdiDocumentChangeRequestVw DocumentChangeRequest { get; set; }
		public List<BcmCdiActionTakenbyQualityTeamVw> ActionTakenbyQualityTeam { get; set; }
		public List<BcmCdiEffectedDocumentsWithChangeVw> EffectedDocumentsWithChange { get; set; }
	}
}
