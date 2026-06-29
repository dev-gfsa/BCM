using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.BIA;

namespace Logix.Application.Services.BCM
{
    public class BCMBIAServiceManager : IBCMBIAServiceManager //BIA
    {
        private readonly IBcmBiaAssessmentService bcmBiaAssessmentService;
        private readonly IBcmBiaPeriodImpactService bcmBiaPeriodImpactService;
        private readonly IBcmBiaImpactPeriodService bcmBiaImpactPeriodService;
        private readonly IBcmBiaImpactCriteriaService bcmBiaImpactCriteriaService;
        private readonly IBcmBiaImpactService bcmBiaImpactService;
        private readonly IBcmBiaDependencyService bcmBiaDependencyService;
        private readonly IBcmBiaOtherDependencyService bcmBiaOtherDependencyService;
        private readonly IBcmBiaDependencyOwnerService bcmBiaDependencyOwnerService;
        private readonly IBcmBiaBFCategoryService bcmBiaBFCategoryService;
        private readonly IBcmBiaBFOptionService bcmBiaBFOptionService;
        private readonly IBcmBiaBFOptionDetailService bcmBiaBFOptionDetailService;
        private readonly IBcmBiaMMRService bcmBiaMMRService;
        private readonly IBcmBiaRPOService bcmBiaRPOService;
        private readonly IBcmBiaResourcesRequiredService bcmBiaResourcesRequiredService;
        private readonly IBcmBiaInterRelatedActivityService bcmBiaInterRelatedActivityService;
        private readonly IBcmBiaProcessDependencyService bcmBiaProcessDependencyService;
        private readonly IBcmBiaLocationDependencyService bcmBiaLocationDependencyService;
        private readonly IBcmBiaCompletionHistoryService bcmBiaCompletionHistoryService;
        private readonly IBcmBiaApprovalService bcmBiaApprovalService;
        private readonly IBcmBiaReviewerService bcmBiaReviewerService;
        private readonly IBcmBiaAuthorService bcmBiaAuthorService;
        private readonly IBcmBiaReferenceService bcmBiaReferenceService;

        public BCMBIAServiceManager(
            IBcmBiaAssessmentService bcmBiaAssessmentService,
            IBcmBiaPeriodImpactService bcmBiaPeriodImpactService,
            IBcmBiaImpactPeriodService bcmBiaImpactPeriodService,
            IBcmBiaImpactCriteriaService bcmBiaImpactCriteriaService,
            IBcmBiaImpactService bcmBiaImpactService,
            IBcmBiaDependencyService bcmBiaDependencyService,
            IBcmBiaOtherDependencyService bcmBiaOtherDependencyService,
            IBcmBiaDependencyOwnerService bcmBiaDependencyOwnerService,
            IBcmBiaBFCategoryService bcmBiaBFCategoryService,
            IBcmBiaBFOptionService bcmBiaBFOptionService,
            IBcmBiaBFOptionDetailService bcmBiaBFOptionDetailService,
            IBcmBiaMMRService bcmBiaMMRService,
            IBcmBiaRPOService bcmBiaRPOService,
            IBcmBiaResourcesRequiredService bcmBiaResourcesRequiredService,
            IBcmBiaInterRelatedActivityService bcmBiaInterRelatedActivityService,
            IBcmBiaProcessDependencyService bcmBiaProcessDependencyService,
            IBcmBiaLocationDependencyService bcmBiaLocationDependencyService,
            IBcmBiaCompletionHistoryService bcmBiaCompletionHistoryService,
            IBcmBiaApprovalService bcmBiaApprovalService,
            IBcmBiaReviewerService bcmBiaReviewerService,
            IBcmBiaAuthorService bcmBiaAuthorService,
            IBcmBiaReferenceService bcmBiaReferenceService
            )
        {
            this.bcmBiaAssessmentService = bcmBiaAssessmentService;
            this.bcmBiaPeriodImpactService = bcmBiaPeriodImpactService;
            this.bcmBiaImpactPeriodService = bcmBiaImpactPeriodService;
            this.bcmBiaImpactCriteriaService = bcmBiaImpactCriteriaService;
            this.bcmBiaImpactService = bcmBiaImpactService;
            this.bcmBiaDependencyService = bcmBiaDependencyService;
            this.bcmBiaOtherDependencyService = bcmBiaOtherDependencyService;
            this.bcmBiaDependencyOwnerService = bcmBiaDependencyOwnerService;
            this.bcmBiaBFCategoryService = bcmBiaBFCategoryService;
            this.bcmBiaBFOptionService = bcmBiaBFOptionService;
            this.bcmBiaBFOptionDetailService = bcmBiaBFOptionDetailService;
            this.bcmBiaMMRService = bcmBiaMMRService;
            this.bcmBiaRPOService = bcmBiaRPOService;
            this.bcmBiaResourcesRequiredService = bcmBiaResourcesRequiredService;
            this.bcmBiaInterRelatedActivityService = bcmBiaInterRelatedActivityService;
            this.bcmBiaProcessDependencyService = bcmBiaProcessDependencyService;
            this.bcmBiaLocationDependencyService = bcmBiaLocationDependencyService;
            this.bcmBiaCompletionHistoryService = bcmBiaCompletionHistoryService;
            this.bcmBiaApprovalService = bcmBiaApprovalService;
            this.bcmBiaReviewerService = bcmBiaReviewerService;
            this.bcmBiaAuthorService = bcmBiaAuthorService;
            this.bcmBiaReferenceService = bcmBiaReferenceService;
        }
        public IBcmBiaAssessmentService BcmBiaAssessmentService => bcmBiaAssessmentService;
        public IBcmBiaPeriodImpactService BcmBiaPeriodImpactService => bcmBiaPeriodImpactService;
        public IBcmBiaImpactPeriodService BcmBiaImpactPeriodService => bcmBiaImpactPeriodService;
        public IBcmBiaImpactCriteriaService BcmBiaImpactCriteriaService => bcmBiaImpactCriteriaService;
        public IBcmBiaImpactService BcmBiaImpactService => bcmBiaImpactService;
        public IBcmBiaDependencyService BcmBiaDependencyService => bcmBiaDependencyService;
        public IBcmBiaOtherDependencyService BcmBiaOtherDependencyService => bcmBiaOtherDependencyService;
        public IBcmBiaDependencyOwnerService BcmBiaDependencyOwnerService => bcmBiaDependencyOwnerService;
        public IBcmBiaBFCategoryService BcmBiaBFCategoryService => bcmBiaBFCategoryService;
        public IBcmBiaBFOptionService BcmBiaBFOptionService => bcmBiaBFOptionService;
        public IBcmBiaBFOptionDetailService BcmBiaBFOptionDetailService => bcmBiaBFOptionDetailService;
        public IBcmBiaMMRService BcmBiaMMRService => bcmBiaMMRService;
        public IBcmBiaRPOService BcmBiaRPOService => bcmBiaRPOService;
        public IBcmBiaResourcesRequiredService BcmBiaResourcesRequiredService => bcmBiaResourcesRequiredService;
        public IBcmBiaInterRelatedActivityService BcmBiaInterRelatedActivityService => bcmBiaInterRelatedActivityService;
        public IBcmBiaProcessDependencyService BcmBiaProcessDependencyService => bcmBiaProcessDependencyService;
        public IBcmBiaLocationDependencyService BcmBiaLocationDependencyService => bcmBiaLocationDependencyService;
        public IBcmBiaCompletionHistoryService BcmBiaCompletionHistoryService => bcmBiaCompletionHistoryService;
        public IBcmBiaApprovalService BcmBiaApprovalService => bcmBiaApprovalService;
        public IBcmBiaReviewerService BcmBiaReviewerService => bcmBiaReviewerService;
        public IBcmBiaAuthorService BcmBiaAuthorService => bcmBiaAuthorService;
        public IBcmBiaReferenceService BcmBiaReferenceService => bcmBiaReferenceService;
    }
}
