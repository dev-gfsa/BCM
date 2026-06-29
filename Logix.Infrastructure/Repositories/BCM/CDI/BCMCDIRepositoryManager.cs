using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;

namespace Logix.Infrastructure.Repositories.BCM.CDI
{
    public class BCMCDIRepositoryManager : IBCMCDIRepositoryManager //CDI
    {
        private readonly IBcmCdiApprovingAuthorityRepository bcmBcmCdiApprovingAuthorityRepository;
        private readonly IBcmCdiEffectedDocumentsWithChangeRepository bcmBcmCdiEffectDocWithChangeRepository;
        private readonly IBcmCdiReviewingAuthorityRepository bcmBcmCdiReviewingAuthorityRepository;
        private readonly IBcmCdiMasterListofRecordsItRepository bcmBcmCdiMasterListofRecordsItRepository;
        private readonly IBcmCdiMasterListDocumentRepository bcmBcmCdiMasterListDocRepository;
        private readonly IBcmCdiDocumentChangeRequestRepository bcmBcmCdiDocChangeRequestRepository;
        private readonly IBcmCdiActionTakenbyQualityTeamRepository bcmBcmCdiActionTakenbyQualityTeamRepository;
        private readonly IBcmCdiDocumentsTypeRepository bcmBcmCdiDocTypeRepository;
        private readonly IUnitOfWork unitOfWork;

        public BCMCDIRepositoryManager(
         IBcmCdiApprovingAuthorityRepository bcmBcmCdiApprovingAuthorityRepository,
            IBcmCdiEffectedDocumentsWithChangeRepository bcmBcmCdiEffectDocWithChangeRepository,
            IBcmCdiReviewingAuthorityRepository bcmBcmCdiReviewingAuthorityRepository,
            IBcmCdiMasterListofRecordsItRepository bcmBcmCdiMasterListofRecordsItRepository,
            IBcmCdiMasterListDocumentRepository bcmBcmCdiMasterListDocRepository,
            IBcmCdiDocumentChangeRequestRepository bcmBcmCdiDocChangeRequestRepository,
             IBcmCdiActionTakenbyQualityTeamRepository bcmBcmCdiActionTakenbyQualityTeamRepository,
             IBcmCdiDocumentsTypeRepository bcmBcmCdiDocTypeRepository,
            IUnitOfWork unitOfWork
            )

        {
            this.bcmBcmCdiApprovingAuthorityRepository = bcmBcmCdiApprovingAuthorityRepository;
            this.bcmBcmCdiEffectDocWithChangeRepository = bcmBcmCdiEffectDocWithChangeRepository;
            this.bcmBcmCdiReviewingAuthorityRepository = bcmBcmCdiReviewingAuthorityRepository;
            this.bcmBcmCdiMasterListofRecordsItRepository = bcmBcmCdiMasterListofRecordsItRepository;
            this.bcmBcmCdiMasterListDocRepository = bcmBcmCdiMasterListDocRepository;
            this.bcmBcmCdiDocChangeRequestRepository = bcmBcmCdiDocChangeRequestRepository;
            this.bcmBcmCdiActionTakenbyQualityTeamRepository = bcmBcmCdiActionTakenbyQualityTeamRepository;
            this.bcmBcmCdiDocTypeRepository = bcmBcmCdiDocTypeRepository;
            this.unitOfWork = unitOfWork;
        }


        public IBcmCdiApprovingAuthorityRepository BcmCdiApprovingAuthorityRepository => bcmBcmCdiApprovingAuthorityRepository;
        public IBcmCdiEffectedDocumentsWithChangeRepository BcmCdiEffectedDocumentsWithChangeRepository => bcmBcmCdiEffectDocWithChangeRepository;
        public IBcmCdiReviewingAuthorityRepository BcmCdiReviewingAuthorityRepository => bcmBcmCdiReviewingAuthorityRepository;
        public IBcmCdiMasterListofRecordsItRepository BcmCdiMasterListofRecordsItRepository => bcmBcmCdiMasterListofRecordsItRepository;
        public IBcmCdiMasterListDocumentRepository BcmCdiMasterListDocumentRepository => bcmBcmCdiMasterListDocRepository;
        public IBcmCdiDocumentChangeRequestRepository BcmCdiDocumentChangeRequestRepository => bcmBcmCdiDocChangeRequestRepository;
        public IBcmCdiActionTakenbyQualityTeamRepository BcmCdiActionTakenbyQualityTeamRepository => bcmBcmCdiActionTakenbyQualityTeamRepository;
        public IBcmCdiDocumentsTypeRepository BcmCdiDocumentsTypeRepository => bcmBcmCdiDocTypeRepository;

        public IUnitOfWork UnitOfWork => unitOfWork;


    }
}
