using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.COP;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface ICopRepositoryManager
    {
        IBcmCopOutsourcingproposalRepository BcmCopOutsourcingproposalRepository { get; }
        IBcmCopServiceProviderAssessmentChecklistRepository BcmCopServiceProviderAssessmentChecklistRepository { get; }
        IBcmCopServiceProviderBcpassessmentChecklistRepository BcmCopServiceProviderBcpassessmentChecklistRepository { get; }
        IBcmCopExternalServiceProviderRepository BcmCopExternalServiceProviderRepository { get; }
        IBcmCopProposalParticularRepository BcmCopProposalParticularRepository { get; }
        IBcmCopOthersParticularRepository BcmCopOthersParticularRepository { get; }
        IBcmCopProposalParticularsDocRepository BcmCopProposalParticularsDocRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
