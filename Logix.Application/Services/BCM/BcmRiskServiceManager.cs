using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.Risk;

namespace Logix.Application.Services.BCM
{
    public class BcmRiskServiceManager : IBcmRiskServiceManager
    {
        private readonly IBcmRiskService bcmRiskService;
        private readonly IBcmRiskIndividualOwnerService bcmRiskIndividualOwnerService;
        private readonly IBcmRiskContextCategoryService bcmRiskContextCategoryService;
        private readonly IBcmRiskImpactsCategoryService bcmRiskImpactsCategoryService;
        private readonly IBcmRiskInterestedPartiesTypeService bcmRiskInterestedPartiesTypeService;
        private readonly IBcmRiskMitigationPlanStatusService bcmRiskMitigationPlanStatusService;
        private readonly IBcmRiskEffectivnessService bcmRiskEffectivnessService;
        private readonly IBcmRiskControlTypeService bcmRiskControlTypeService;
        private readonly IBcmRiskTreatmentStatusService bcmRiskTreatmentStatusService;
        private readonly IBcmRiskControlMethodService bcmRiskControlMethodService;
        private readonly IBcmRiskDepartmentOwnerService bcmRiskDepartmentOwnerService;
        private readonly IBcmRiskAssessmentService bcmRiskAssessmentService;
        private readonly IBcmRiskRelatedDocumentService bcmRiskRelatedDocumentService;
        private readonly IBcmRiskImpactService bcmRiskImpactService;
        private readonly IBcmRiskInterestedPartyService bcmRiskInterestedPartyService;
        private readonly IBcmRiskControlService bcmRiskControlService;
        private readonly IBcmRiskMitigationService bcmRiskMitigationService;
        private readonly IBcmRiskAcceptanceTypeService bcmRiskAcceptanceTypeService;
        private readonly IBcmRiskTreatmentService bcmRiskTreatmentService;
        private readonly IBcmRiskTreatmentSupportingDocService bcmRiskTreatmentSupportingDocService;
        private readonly IBcmRiskImpactScoreService bcmRiskImpactScoreService;
        private readonly IBcmRiskLikelyhoodService bcmRiskLikelyhoodService;
        private readonly IBcmRiskTreatmentFollowUpService bcmRiskTreatmentFollowUpService;
        private readonly IBcmRiskRelatedPolicyService bcmRiskRelatedPolicyService;
        private readonly IBcmRiskRelatedProcessService bcmRiskRelatedProcessService;
        private readonly IBcmRiskRatingService bcmRiskRatingService;
        private readonly IBcmRiskMatrixService bcmRiskMatrixService;
        public BcmRiskServiceManager(
             IBcmRiskService bcmRiskService,
             IBcmRiskIndividualOwnerService bcmRiskIndividualOwnerService,
             IBcmRiskContextCategoryService bcmRiskContextCategoryService,
             IBcmRiskImpactsCategoryService bcmRiskImpactsCategoryService,
             IBcmRiskInterestedPartiesTypeService bcmRiskInterestedPartiesTypeService,
             IBcmRiskMitigationPlanStatusService bcmRiskMitigationPlanStatusService,
             IBcmRiskEffectivnessService bcmRiskEffectivnessService,
             IBcmRiskControlTypeService bcmRiskControlTypeService,
             IBcmRiskTreatmentStatusService bcmRiskTreatmentStatusService,
             IBcmRiskControlMethodService bcmRiskControlMethodService,
             IBcmRiskDepartmentOwnerService bcmRiskDepartmentOwnerService,
             IBcmRiskAssessmentService bcmRiskAssessmentService,
             IBcmRiskRelatedDocumentService bcmRiskRelatedDocumentService,
             IBcmRiskImpactService bcmRiskImpactService,
             IBcmRiskInterestedPartyService bcmRiskInterestedPartyService,
             IBcmRiskControlService bcmRiskControlService,
             IBcmRiskMitigationService bcmRiskMitigationService,
             IBcmRiskAcceptanceTypeService bcmRiskAcceptanceTypeService,
             IBcmRiskTreatmentService bcmRiskTreatmentService,
             IBcmRiskTreatmentSupportingDocService bcmRiskTreatmentSupportingDocService,
             IBcmRiskImpactScoreService bcmRiskImpactScoreService,
             IBcmRiskLikelyhoodService bcmRiskLikelyhoodService,
             IBcmRiskTreatmentFollowUpService bcmRiskTreatmentFollowUpService,
             IBcmRiskRelatedProcessService bcmRiskRelatedProcessService,
             IBcmRiskRelatedPolicyService bcmRiskRelatedPolicyService,
             IBcmRiskRatingService bcmRiskRatingService,
             IBcmRiskMatrixService bcmRiskMatrixService
            )

        {
            this.bcmRiskService = bcmRiskService;
            this.bcmRiskIndividualOwnerService = bcmRiskIndividualOwnerService;
            this.bcmRiskContextCategoryService = bcmRiskContextCategoryService;
            this.bcmRiskImpactsCategoryService = bcmRiskImpactsCategoryService;
            this.bcmRiskInterestedPartiesTypeService = bcmRiskInterestedPartiesTypeService;
            this.bcmRiskMitigationPlanStatusService = bcmRiskMitigationPlanStatusService;
            this.bcmRiskEffectivnessService = bcmRiskEffectivnessService;
            this.bcmRiskControlTypeService = bcmRiskControlTypeService;
            this.bcmRiskTreatmentStatusService = bcmRiskTreatmentStatusService;
            this.bcmRiskControlMethodService = bcmRiskControlMethodService;
            this.bcmRiskDepartmentOwnerService = bcmRiskDepartmentOwnerService;
            this.bcmRiskAssessmentService = bcmRiskAssessmentService;
            this.bcmRiskRelatedDocumentService = bcmRiskRelatedDocumentService;
            this.bcmRiskImpactService = bcmRiskImpactService;
            this.bcmRiskInterestedPartyService = bcmRiskInterestedPartyService;
            this.bcmRiskControlService = bcmRiskControlService;
            this.bcmRiskMitigationService = bcmRiskMitigationService;
            this.bcmRiskAcceptanceTypeService = bcmRiskAcceptanceTypeService;
            this.bcmRiskTreatmentService = bcmRiskTreatmentService;
            this.bcmRiskTreatmentSupportingDocService = bcmRiskTreatmentSupportingDocService;
            this.bcmRiskImpactScoreService = bcmRiskImpactScoreService;
            this.bcmRiskLikelyhoodService = bcmRiskLikelyhoodService;
            this.bcmRiskTreatmentFollowUpService = bcmRiskTreatmentFollowUpService;
            this.bcmRiskRelatedPolicyService = bcmRiskRelatedPolicyService;
            this.bcmRiskRelatedProcessService = bcmRiskRelatedProcessService;
            this.bcmRiskRatingService = bcmRiskRatingService;
            this.bcmRiskMatrixService = bcmRiskMatrixService;
        }

        public IBcmRiskService BcmRiskService => bcmRiskService;
        public IBcmRiskIndividualOwnerService BcmRiskIndividualOwnerService => bcmRiskIndividualOwnerService;
        public IBcmRiskContextCategoryService BcmRiskContextCategoryService => bcmRiskContextCategoryService;
        public IBcmRiskImpactsCategoryService BcmRiskImpactsCategoryService => bcmRiskImpactsCategoryService;
        public IBcmRiskInterestedPartiesTypeService BcmRiskInterestedPartiesTypeService => bcmRiskInterestedPartiesTypeService;
        public IBcmRiskMitigationPlanStatusService BcmRiskMitigationPlanStatusService => bcmRiskMitigationPlanStatusService;
        public IBcmRiskEffectivnessService BcmRiskEffectivnessService => bcmRiskEffectivnessService;
        public IBcmRiskControlTypeService BcmRiskControlTypeService => bcmRiskControlTypeService;
        public IBcmRiskTreatmentStatusService BcmRiskTreatmentStatusService => bcmRiskTreatmentStatusService;
        public IBcmRiskControlMethodService BcmRiskControlMethodService => bcmRiskControlMethodService;
        public IBcmRiskDepartmentOwnerService BcmRiskDepartmentOwnerService => bcmRiskDepartmentOwnerService;
        public IBcmRiskAssessmentService BcmRiskAssessmentService => bcmRiskAssessmentService;
        public IBcmRiskRelatedDocumentService BcmRiskRelatedDocumentService => bcmRiskRelatedDocumentService;
        public IBcmRiskImpactService BcmRiskImpactService => bcmRiskImpactService;
        public IBcmRiskInterestedPartyService BcmRiskInterestedPartyService => bcmRiskInterestedPartyService;
        public IBcmRiskControlService BcmRiskControlService => bcmRiskControlService;
        public IBcmRiskMitigationService BcmRiskMitigationService => bcmRiskMitigationService;
        public IBcmRiskAcceptanceTypeService BcmRiskAcceptanceTypeService => bcmRiskAcceptanceTypeService;
        public IBcmRiskTreatmentService BcmRiskTreatmentService => bcmRiskTreatmentService;
        public IBcmRiskTreatmentSupportingDocService BcmRiskTreatmentSupportingDocService => bcmRiskTreatmentSupportingDocService;
        public IBcmRiskImpactScoreService BcmRiskImpactScoreService => bcmRiskImpactScoreService;
        public IBcmRiskLikelyhoodService BcmRiskLikelyhoodService => bcmRiskLikelyhoodService;
        public IBcmRiskTreatmentFollowUpService BcmRiskTreatmentFollowUpService => bcmRiskTreatmentFollowUpService;
        public IBcmRiskRelatedPolicyService BcmRiskRelatedPolicyService => bcmRiskRelatedPolicyService;
        public IBcmRiskRelatedProcessService BcmRiskRelatedProcessService => bcmRiskRelatedProcessService;
        public IBcmRiskRatingService BcmRiskRatingService => bcmRiskRatingService;
        public IBcmRiskMatrixService BcmRiskMatrixService => bcmRiskMatrixService;
    }
}
