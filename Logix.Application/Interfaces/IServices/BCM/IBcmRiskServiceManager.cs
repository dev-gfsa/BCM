using Logix.Application.Interfaces.IServices.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBcmRiskServiceManager
    {
        IBcmRiskService BcmRiskService { get; }
        IBcmRiskIndividualOwnerService BcmRiskIndividualOwnerService { get; }
        IBcmRiskContextCategoryService BcmRiskContextCategoryService { get; }
        IBcmRiskInterestedPartiesTypeService BcmRiskInterestedPartiesTypeService { get; }
        IBcmRiskImpactsCategoryService BcmRiskImpactsCategoryService { get; }
        IBcmRiskMitigationPlanStatusService BcmRiskMitigationPlanStatusService { get; }
        IBcmRiskEffectivnessService BcmRiskEffectivnessService { get; }
        IBcmRiskControlTypeService BcmRiskControlTypeService { get; }
        IBcmRiskTreatmentStatusService BcmRiskTreatmentStatusService { get; }
        IBcmRiskControlMethodService BcmRiskControlMethodService { get; }
        IBcmRiskDepartmentOwnerService BcmRiskDepartmentOwnerService { get; }
        IBcmRiskAssessmentService BcmRiskAssessmentService { get; }
        IBcmRiskRelatedDocumentService BcmRiskRelatedDocumentService { get; }
        IBcmRiskImpactService BcmRiskImpactService { get; }
        IBcmRiskInterestedPartyService BcmRiskInterestedPartyService { get; }
        IBcmRiskControlService BcmRiskControlService { get; }
        IBcmRiskMitigationService BcmRiskMitigationService { get; }
        IBcmRiskAcceptanceTypeService BcmRiskAcceptanceTypeService { get; }
        IBcmRiskTreatmentService BcmRiskTreatmentService { get; }
        IBcmRiskTreatmentSupportingDocService BcmRiskTreatmentSupportingDocService { get; }
        IBcmRiskImpactScoreService BcmRiskImpactScoreService { get; }
        IBcmRiskLikelyhoodService BcmRiskLikelyhoodService { get; }
        IBcmRiskTreatmentFollowUpService BcmRiskTreatmentFollowUpService { get; }
        IBcmRiskRelatedProcessService BcmRiskRelatedProcessService { get; }
        IBcmRiskRelatedPolicyService BcmRiskRelatedPolicyService { get; }
        IBcmRiskRatingService BcmRiskRatingService { get; }
        IBcmRiskMatrixService BcmRiskMatrixService { get; }
    }
}
