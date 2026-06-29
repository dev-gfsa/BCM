using Logix.Application.DTOs.BCM.COP;
using Logix.Domain.BCM.COP;
using Logix.Domain.BCM.OCP;

namespace MVCReport.Reports.COP.ViewModels
{
	public class COPViewModels
	{
		public BcmCopOutsourcingproposalVw Outsourcingproposal { get; set; }
		public List<BcmCopProposalParticularDto> ProposalParticular { get; set; }
		public List<BcmCopOthersParticularDto> OthersParticular { get; set; }
		public List<BcmCopProposalParticularsDocVw> ProposalParticularsDoc { get; set; }

		public BcmCopExternalServiceProvidersVw ExternalServiceProvider { get; set; }

	}

	public class ProviderAssessmentVM
	{
		public BcmCopServiceProviderAssessmentChecklistVw ServiceProviderAssessmentChecklist { get; set; }
		public List<BcmCopServiceProviderBcpassessmentChecklistDto> ServiceProviderBcpassessmentChecklist { get; set; }


	}
}
