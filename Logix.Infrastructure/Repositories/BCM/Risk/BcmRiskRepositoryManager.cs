using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.Risk;

namespace Logix.Infrastructure.Repositories.BCM.Risk
{
    public class BcmRiskRepositoryManager : IBcmRiskRepositoryManager
    {
        private readonly IBcmRiskRepository bcmRiskRepository;
        private readonly IBcmRiskIndividualOwnerRepository bcmRiskIndividualOwnerRepository;
        private readonly IBcmRiskContextCategoryRepository bcmRiskContextCategoryRepository;
        private readonly IBcmRiskImpactsCategoryRepository bcmRiskImpactsCategoryRepository;
        private readonly IBcmRiskInterestedPartiesTypeRepository bcmRiskInterestedPartiesTypeRepository;
        private readonly IBcmRiskMitigationPlanStatusRepository bcmRiskMitigationPlanStatusRepository;
        private readonly IBcmRiskEffectivnessRepository bcmRiskEffectivnessRepository;
        private readonly IBcmRiskControlTypeRepository bcmRiskControlTypeRepository;
        private readonly IBcmRiskTreatmentStatusRepository bcmRiskTreatmentStatusRepository;
        private readonly IBcmRiskControlMethodRepository bcmRiskControlMethodRepository;
        private readonly IBcmRiskDepartmentOwnerRepository bcmRiskDepartmentOwnerRepository;
        private readonly IBcmRiskAssessmentRepository bcmRiskAssessmentRepository;
        private readonly IBcmRiskRelatedDocumentRepository bcmRiskRelatedDocumentRepository;
        private readonly IBcmRiskImpactRepository bcmRiskImpactRepository;
        private readonly IBcmRiskControlRepository bcmRiskControlRepository;
        private readonly IBcmRiskInterestedPartyRepository bcmRiskInterestedPartyRepository;
        private readonly IBcmRiskMitigationRepository bcmRiskMitigationRepository;
        private readonly IBcmRiskAcceptanceTypeRepository bcmRiskAcceptanceTypeRepository;
        private readonly IBcmRiskTreatmentRepository bcmRiskTreatmentRepository;
        private readonly IBcmRiskTreatmentSupportingDocRepository bcmRiskTreatmentSupportingDocRepository;
        private readonly IBcmRiskImpactScoreRepository bcmRiskImpactScoreRepository;
        private readonly IBcmRiskLikelyhoodRepository bcmRiskLikelyhoodRepository;
        private readonly IBcmRiskTreatmentFollowUpRepository bcmRiskTreatmentFollowUpRepository;
        private readonly IBcmRiskRelatedProcessRepository bcmRiskRelatedProcessRepository;
        private readonly IBcmRiskRelatedPolicyRepository bcmRiskRelatedPolicyRepository;
        private readonly IBcmRiskRatingRepository bcmRiskRatingRepository;
        private readonly IBcmRiskMatrixRepository bcmRiskMatrixRepository;
        private readonly IUnitOfWork unitOfWork;

        public BcmRiskRepositoryManager(
             IBcmRiskRepository bcmRiskRepository,
             IBcmRiskIndividualOwnerRepository bcmRiskIndividualOwnerRepository,
             IBcmRiskContextCategoryRepository bcmRiskContextCategoryRepository,
             IBcmRiskImpactsCategoryRepository bcmRiskImpactsCategoryRepository,
             IBcmRiskInterestedPartiesTypeRepository bcmRiskInterestedPartiesTypeRepository,
             IBcmRiskMitigationPlanStatusRepository bcmRiskMitigationPlanStatusRepository,
             IBcmRiskEffectivnessRepository bcmRiskEffectivnessRepository,
             IBcmRiskControlTypeRepository bcmRiskControlTypeRepository,
             IBcmRiskTreatmentStatusRepository bcmRiskTreatmentStatusRepository,
             IBcmRiskControlMethodRepository bcmRiskControlMethodRepository,
             IBcmRiskDepartmentOwnerRepository bcmRiskDepartmentOwnerRepository,
             IBcmRiskAssessmentRepository bcmRiskAssessmentRepository,
             IBcmRiskRelatedDocumentRepository bcmRiskRelatedDocumentRepository,
             IBcmRiskImpactRepository bcmRiskImpactRepository,
             IBcmRiskControlRepository bcmRiskControlRepository,
             IBcmRiskInterestedPartyRepository bcmRiskInterestedPartyRepository,
             IBcmRiskMitigationRepository bcmRiskMitigationRepository,
             IBcmRiskAcceptanceTypeRepository bcmRiskAcceptanceTypeRepository,
             IBcmRiskTreatmentRepository bcmRiskTreatmentRepository,
             IBcmRiskTreatmentSupportingDocRepository bcmRiskTreatmentSupportingDocRepository,
             IBcmRiskImpactScoreRepository bcmRiskImpactScoreRepository,
             IBcmRiskLikelyhoodRepository bcmRiskLikelyhoodRepository,
             IBcmRiskTreatmentFollowUpRepository bcmRiskTreatmentFollowUpRepository,
             IBcmRiskRelatedPolicyRepository bcmRiskRelatedPolicyRepository,
             IBcmRiskRelatedProcessRepository bcmRiskRelatedProcessRepository,
             IBcmRiskRatingRepository bcmRiskRatingRepository,
             IBcmRiskMatrixRepository bcmRiskMatrixRepository,
             IUnitOfWork unitOfWork
            )
        {
            this.bcmRiskRepository = bcmRiskRepository;
            this.bcmRiskIndividualOwnerRepository = bcmRiskIndividualOwnerRepository;
            this.bcmRiskContextCategoryRepository = bcmRiskContextCategoryRepository;
            this.bcmRiskImpactsCategoryRepository = bcmRiskImpactsCategoryRepository;
            this.bcmRiskInterestedPartiesTypeRepository = bcmRiskInterestedPartiesTypeRepository;
            this.bcmRiskMitigationPlanStatusRepository = bcmRiskMitigationPlanStatusRepository;
            this.bcmRiskEffectivnessRepository = bcmRiskEffectivnessRepository;
            this.bcmRiskControlTypeRepository = bcmRiskControlTypeRepository;
            this.bcmRiskTreatmentStatusRepository = bcmRiskTreatmentStatusRepository;
            this.bcmRiskControlMethodRepository = bcmRiskControlMethodRepository;
            this.bcmRiskDepartmentOwnerRepository = bcmRiskDepartmentOwnerRepository;
            this.bcmRiskAssessmentRepository = bcmRiskAssessmentRepository;
            this.bcmRiskRelatedDocumentRepository = bcmRiskRelatedDocumentRepository;
            this.bcmRiskImpactRepository = bcmRiskImpactRepository;
            this.bcmRiskControlRepository = bcmRiskControlRepository;
            this.bcmRiskInterestedPartyRepository = bcmRiskInterestedPartyRepository;
            this.bcmRiskMitigationRepository = bcmRiskMitigationRepository;
            this.bcmRiskAcceptanceTypeRepository = bcmRiskAcceptanceTypeRepository;
            this.bcmRiskTreatmentRepository = bcmRiskTreatmentRepository;
            this.bcmRiskTreatmentSupportingDocRepository = bcmRiskTreatmentSupportingDocRepository;
            this.bcmRiskImpactScoreRepository = bcmRiskImpactScoreRepository;
            this.bcmRiskLikelyhoodRepository = bcmRiskLikelyhoodRepository;
            this.bcmRiskTreatmentFollowUpRepository = bcmRiskTreatmentFollowUpRepository;
            this.bcmRiskRelatedProcessRepository = bcmRiskRelatedProcessRepository;
            this.bcmRiskRelatedPolicyRepository = bcmRiskRelatedPolicyRepository;
            this.bcmRiskRatingRepository = bcmRiskRatingRepository;
            this.bcmRiskMatrixRepository = bcmRiskMatrixRepository;
            this.unitOfWork = unitOfWork;
        }
        public IBcmRiskRepository BcmRiskRepository => bcmRiskRepository;
        public IBcmRiskIndividualOwnerRepository BcmRiskIndividualOwnerRepository => bcmRiskIndividualOwnerRepository;
        public IBcmRiskContextCategoryRepository BcmRiskContextCategoryRepository => bcmRiskContextCategoryRepository;
        public IBcmRiskImpactsCategoryRepository BcmRiskImpactsCategoryRepository => bcmRiskImpactsCategoryRepository;
        public IBcmRiskInterestedPartiesTypeRepository BcmRiskInterestedPartiesTypeRepository => bcmRiskInterestedPartiesTypeRepository;
        public IBcmRiskMitigationPlanStatusRepository BcmRiskMitigationPlanStatusRepository => bcmRiskMitigationPlanStatusRepository;
        public IBcmRiskEffectivnessRepository BcmRiskEffectivnessRepository => bcmRiskEffectivnessRepository;
        public IBcmRiskControlTypeRepository BcmRiskControlTypeRepository => bcmRiskControlTypeRepository;
        public IBcmRiskTreatmentStatusRepository BcmRiskTreatmentStatusRepository => bcmRiskTreatmentStatusRepository;
        public IBcmRiskControlMethodRepository BcmRiskControlMethodRepository => bcmRiskControlMethodRepository;
        public IBcmRiskDepartmentOwnerRepository BcmRiskDepartmentOwnerRepository => bcmRiskDepartmentOwnerRepository;
        public IBcmRiskAssessmentRepository BcmRiskAssessmentRepository => bcmRiskAssessmentRepository;
        public IBcmRiskRelatedDocumentRepository BcmRiskRelatedDocumentRepository => bcmRiskRelatedDocumentRepository;
        public IBcmRiskImpactRepository BcmRiskImpactRepository => bcmRiskImpactRepository;
        public IBcmRiskControlRepository BcmRiskControlRepository => bcmRiskControlRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

        public IBcmRiskInterestedPartyRepository BcmRiskInterestedPartyRepository => bcmRiskInterestedPartyRepository;
        public IBcmRiskMitigationRepository BcmRiskMitigationRepository => bcmRiskMitigationRepository;
        public IBcmRiskAcceptanceTypeRepository BcmRiskAcceptanceTypeRepository => bcmRiskAcceptanceTypeRepository;
        public IBcmRiskTreatmentRepository BcmRiskTreatmentRepository => bcmRiskTreatmentRepository;
        public IBcmRiskTreatmentSupportingDocRepository BcmRiskTreatmentSupportingDocRepository => bcmRiskTreatmentSupportingDocRepository;
        public IBcmRiskImpactScoreRepository BcmRiskImpactScoreRepository => bcmRiskImpactScoreRepository;
        public IBcmRiskLikelyhoodRepository BcmRiskLikelyhoodRepository => bcmRiskLikelyhoodRepository;
        public IBcmRiskTreatmentFollowUpRepository BcmRiskTreatmentFollowUpRepository => bcmRiskTreatmentFollowUpRepository;
        public IBcmRiskRelatedProcessRepository BcmRiskRelatedProcessRepository => bcmRiskRelatedProcessRepository;
        public IBcmRiskRelatedPolicyRepository BcmRiskRelatedPolicyRepository => bcmRiskRelatedPolicyRepository;
        public IBcmRiskRatingRepository BcmRiskRatingRepository => bcmRiskRatingRepository;
        public IBcmRiskMatrixRepository BcmRiskMatrixRepository => bcmRiskMatrixRepository;
    }
}
