using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.API.Controllers.BCMReports.WCPReport.ViewModel
{
	public class BCMWCPVM
	{
		public BcmWcpWcplanDto Wcplan { get; set; }
		public List<BcmWcpRelatedPlansVw> RelatedPlan { get; set; }
		public List<BcmWcpRelatedDocuementsVw> RelatedDocuement { get; set; }
		public List<BcmWcpCommunicationMapsVw> CommunicationMap { get; set; }
		public List<BcmWcpCommMapsFactsVw> CommMapsFact { get; set; }
		public List<BcmWcpCommMapsSubFactsVw> CommMapsSubFact { get; set; }
		public List<BcmWcpExternalCommunicationVw> ExternalCommunication { get; set; }
		public List<BcmWcpRecordsDocsVw> RecordsDoc { get; set; }
		public List<BcmWcpCommunicationStructureVw> CommunicationStructure { get; set; }
		public List<BcmWcpEmployeeCommunicationDuringCrisesVw> EmployeeCommunicationDuringCrise { get; set; }
		public List<BcmWcpMediaCommunicationDuringCrisesVw> MediaCommunicationDuringCrise { get; set; }
		public List<BcmWcpSocialMediaCommunicationDuringCrisesVw> SocialMediaCommunicationDuringCrise { get; set; }
		public List<BcmWcpExternalStakeholdersCommDuringCrisesVw> ExternalStakeholdersCommDuringCrise { get; set; }
		public List<BcmWcpExternalStakeholdersCommAfterCrisesVw> ExternalStakeholdersCommAfterCrise { get; set; }
	}
}
