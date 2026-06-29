using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.COP;

namespace Logix.Infrastructure.Repositories.BCM.COP
{
    public class CopRepositoryManager : ICopRepositoryManager
    {
        private readonly IBcmCopOutsourcingproposalRepository bcmCopOutsourcingproposalRepository;
        private readonly IBcmCopServiceProviderAssessmentChecklistRepository bcmCopServiceProviderAssessmentChecklistRepository;
        private readonly IBcmCopServiceProviderBcpassessmentChecklistRepository bcmCopServiceProviderBcpassessmentChecklistRepository;
        private readonly IBcmCopExternalServiceProviderRepository bcmCopExternalServiceProviderRepository;
        private readonly IBcmCopProposalParticularRepository bcmCopProposalParticularRepository;
        private readonly IBcmCopOthersParticularRepository bcmCopOthersParticularRepository;
        private readonly IBcmCopProposalParticularsDocRepository bcmCopProposalParticularsDocRepository;
        private readonly IUnitOfWork unitOfWork;

        public CopRepositoryManager(
             IBcmCopOutsourcingproposalRepository bcmCopOutsourcingproposalRepository,
             IBcmCopServiceProviderAssessmentChecklistRepository bcmCopServiceProviderAssessmentChecklistRepository,
             IBcmCopServiceProviderBcpassessmentChecklistRepository bcmCopServiceProviderBcpassessmentChecklistRepository,
             IBcmCopExternalServiceProviderRepository bcmCopExternalServiceProviderRepository,
             IBcmCopProposalParticularRepository bcmCopProposalParticularRepository,
             IBcmCopOthersParticularRepository bcmCopOthersParticularRepository,
             IBcmCopProposalParticularsDocRepository bcmCopProposalParticularsDocRepository,
             IUnitOfWork unitOfWork
            )
        {
            this.bcmCopOutsourcingproposalRepository = bcmCopOutsourcingproposalRepository;
            this.bcmCopServiceProviderAssessmentChecklistRepository = bcmCopServiceProviderAssessmentChecklistRepository;
            this.bcmCopServiceProviderBcpassessmentChecklistRepository = bcmCopServiceProviderBcpassessmentChecklistRepository;
            this.bcmCopExternalServiceProviderRepository = bcmCopExternalServiceProviderRepository;
            this.bcmCopProposalParticularRepository = bcmCopProposalParticularRepository;
            this.bcmCopOthersParticularRepository = bcmCopOthersParticularRepository;
            this.bcmCopProposalParticularsDocRepository = bcmCopProposalParticularsDocRepository;
            this.unitOfWork = unitOfWork;
        }
        public IBcmCopOutsourcingproposalRepository BcmCopOutsourcingproposalRepository => bcmCopOutsourcingproposalRepository;
        public IBcmCopServiceProviderAssessmentChecklistRepository BcmCopServiceProviderAssessmentChecklistRepository => bcmCopServiceProviderAssessmentChecklistRepository;
        public IBcmCopServiceProviderBcpassessmentChecklistRepository BcmCopServiceProviderBcpassessmentChecklistRepository => bcmCopServiceProviderBcpassessmentChecklistRepository;
        public IBcmCopExternalServiceProviderRepository BcmCopExternalServiceProviderRepository => bcmCopExternalServiceProviderRepository;
        public IBcmCopProposalParticularRepository BcmCopProposalParticularRepository => bcmCopProposalParticularRepository;
        public IBcmCopOthersParticularRepository BcmCopOthersParticularRepository => bcmCopOthersParticularRepository;
        public IBcmCopProposalParticularsDocRepository BcmCopProposalParticularsDocRepository => bcmCopProposalParticularsDocRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

    }
}
