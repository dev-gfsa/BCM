using Logix.Application.Interfaces.IServices.BCM.COP;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface ICopServiceManager
    {
        IBcmCopOutsourcingproposalService BcmCopOutsourcingproposalService { get; }
        IBcmCopServiceProviderAssessmentChecklistService BcmCopServiceProviderAssessmentChecklistService { get; }
        IBcmCopServiceProviderBcpassessmentChecklistService BcmCopServiceProviderBcpassessmentChecklistService { get; }
        IBcmCopExternalServiceProviderService BcmCopExternalServiceProviderService { get; }
        IBcmCopProposalParticularService BcmCopProposalParticularService { get; }
        IBcmCopOthersParticularService BcmCopOthersParticularService { get; }
        IBcmCopProposalParticularsDocService BcmCopProposalParticularsDocService { get; }
    }
}
