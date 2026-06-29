using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.Risk;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBcmRiskRepositoryManager
    {
        IBcmRiskRepository BcmRiskRepository { get; }
        IBcmRiskIndividualOwnerRepository BcmRiskIndividualOwnerRepository { get; }
        IBcmRiskContextCategoryRepository BcmRiskContextCategoryRepository { get; }
        IBcmRiskInterestedPartiesTypeRepository BcmRiskInterestedPartiesTypeRepository { get; }
        IBcmRiskImpactsCategoryRepository BcmRiskImpactsCategoryRepository { get; }
        IBcmRiskMitigationPlanStatusRepository BcmRiskMitigationPlanStatusRepository { get; }
        IBcmRiskEffectivnessRepository BcmRiskEffectivnessRepository { get; }
        IBcmRiskControlTypeRepository BcmRiskControlTypeRepository { get; }
        IBcmRiskTreatmentStatusRepository BcmRiskTreatmentStatusRepository { get; }
        IBcmRiskControlMethodRepository BcmRiskControlMethodRepository { get; }
        IBcmRiskDepartmentOwnerRepository BcmRiskDepartmentOwnerRepository { get; }
        IBcmRiskAssessmentRepository BcmRiskAssessmentRepository { get; }
        IBcmRiskRelatedDocumentRepository BcmRiskRelatedDocumentRepository { get; }
        IBcmRiskImpactRepository BcmRiskImpactRepository { get; }
        IBcmRiskInterestedPartyRepository BcmRiskInterestedPartyRepository { get; }
        IBcmRiskControlRepository BcmRiskControlRepository { get; }
        IBcmRiskMitigationRepository BcmRiskMitigationRepository { get; }
        IBcmRiskAcceptanceTypeRepository BcmRiskAcceptanceTypeRepository { get; }
        IBcmRiskTreatmentRepository BcmRiskTreatmentRepository { get; }
        IBcmRiskTreatmentSupportingDocRepository BcmRiskTreatmentSupportingDocRepository { get; }
        IBcmRiskImpactScoreRepository BcmRiskImpactScoreRepository { get; }
        IBcmRiskLikelyhoodRepository BcmRiskLikelyhoodRepository { get; }
        IBcmRiskTreatmentFollowUpRepository BcmRiskTreatmentFollowUpRepository { get; }
        IBcmRiskRelatedProcessRepository BcmRiskRelatedProcessRepository { get; }
        IBcmRiskRelatedPolicyRepository BcmRiskRelatedPolicyRepository { get; }
        IBcmRiskRatingRepository BcmRiskRatingRepository { get; }
        IBcmRiskMatrixRepository BcmRiskMatrixRepository { get; }
        IUnitOfWork UnitOfWork { get; }

    }
}
