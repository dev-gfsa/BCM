using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.COP;

namespace Logix.Application.Services.BCM
{
    public class CopServiceManager : ICopServiceManager
    {
        private readonly IBcmCopOutsourcingproposalService bcmCopOutsourcingproposalService;
        private readonly IBcmCopServiceProviderAssessmentChecklistService bcmCopServiceProviderAssessmentChecklistService;
        private readonly IBcmCopExternalServiceProviderService bcmCopExternalServiceProviderService;
        private readonly IBcmCopServiceProviderBcpassessmentChecklistService bcmCopServiceProviderBcpassessmentChecklistService;
        private readonly IBcmCopProposalParticularService bcmCopProposalParticularService;
        private readonly IBcmCopOthersParticularService bcmCopOthersParticularService;
        private readonly IBcmCopProposalParticularsDocService bcmCopProposalParticularsDocService;

        public CopServiceManager(
           IBcmCopOutsourcingproposalService bcmCopOutsourcingproposalService,
           IBcmCopServiceProviderAssessmentChecklistService bcmCopServiceProviderAssessmentChecklistService,
           IBcmCopExternalServiceProviderService bcmCopExternalServiceProviderService,
           IBcmCopServiceProviderBcpassessmentChecklistService bcmCopServiceProviderBcpassessmentChecklistService,
           IBcmCopProposalParticularService bcmCopProposalParticularService,
           IBcmCopOthersParticularService bcmCopOthersParticularService,
           IBcmCopProposalParticularsDocService bcmCopProposalParticularsDocService

         )
        {
            this.bcmCopOutsourcingproposalService = bcmCopOutsourcingproposalService;
            this.bcmCopExternalServiceProviderService = bcmCopExternalServiceProviderService;
            this.bcmCopServiceProviderAssessmentChecklistService = bcmCopServiceProviderAssessmentChecklistService;
            this.bcmCopServiceProviderBcpassessmentChecklistService = bcmCopServiceProviderBcpassessmentChecklistService;
            this.bcmCopProposalParticularService = bcmCopProposalParticularService;
            this.bcmCopOthersParticularService = bcmCopOthersParticularService;
            this.bcmCopProposalParticularsDocService = bcmCopProposalParticularsDocService;

        }
        public IBcmCopOutsourcingproposalService BcmCopOutsourcingproposalService => bcmCopOutsourcingproposalService;
        public IBcmCopExternalServiceProviderService BcmCopExternalServiceProviderService => bcmCopExternalServiceProviderService;
        public IBcmCopServiceProviderBcpassessmentChecklistService BcmCopServiceProviderBcpassessmentChecklistService => bcmCopServiceProviderBcpassessmentChecklistService;
        public IBcmCopServiceProviderAssessmentChecklistService BcmCopServiceProviderAssessmentChecklistService => bcmCopServiceProviderAssessmentChecklistService;
        public IBcmCopProposalParticularService BcmCopProposalParticularService => bcmCopProposalParticularService;
        public IBcmCopOthersParticularService BcmCopOthersParticularService => bcmCopOthersParticularService;
        public IBcmCopProposalParticularsDocService BcmCopProposalParticularsDocService => bcmCopProposalParticularsDocService;
    }
}
