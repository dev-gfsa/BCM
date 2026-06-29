using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace Logix.API.Controllers.BCMReports.COPReport.ViewModel
{
	public class BCMCOPVM
	{
		public BcmCopOutsourcingproposalVw Outsourcingproposal { get; set; }
		public List<BcmCopProposalParticularDto> ProposalParticular { get; set; }
		public List<BcmCopOthersParticularDto> OthersParticular { get; set; }
		public List<BcmCopProposalParticularsDocVw> ProposalParticularsDoc { get; set; }

		public BcmCopExternalServiceProvidersVw ExternalServiceProvider { get; set; }
	}
	public class BCMProviderAssessmentVM
	{
		public BcmCopServiceProviderAssessmentChecklistVw ServiceProviderAssessmentChecklist { get; set; }
		public List<BcmCopServiceProviderBcpassessmentChecklistDto> ServiceProviderBcpassessmentChecklist { get; set; }


	}
}
