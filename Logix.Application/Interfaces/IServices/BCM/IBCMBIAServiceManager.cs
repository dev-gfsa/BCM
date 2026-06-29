using Logix.Application.Interfaces.IServices.BCM.BIA;


namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMBIAServiceManager //BIA
    {
        IBcmBiaAssessmentService BcmBiaAssessmentService { get; }
        IBcmBiaPeriodImpactService BcmBiaPeriodImpactService { get; }
        IBcmBiaImpactPeriodService BcmBiaImpactPeriodService { get; }
        IBcmBiaImpactCriteriaService BcmBiaImpactCriteriaService { get; }
        IBcmBiaImpactService BcmBiaImpactService { get; }
        IBcmBiaDependencyService BcmBiaDependencyService { get; }
        IBcmBiaOtherDependencyService BcmBiaOtherDependencyService { get; }
        IBcmBiaDependencyOwnerService BcmBiaDependencyOwnerService { get; }
        IBcmBiaBFCategoryService BcmBiaBFCategoryService { get; }
        IBcmBiaBFOptionService BcmBiaBFOptionService { get; }
        IBcmBiaBFOptionDetailService BcmBiaBFOptionDetailService { get; }
        IBcmBiaMMRService BcmBiaMMRService { get; }
        IBcmBiaRPOService BcmBiaRPOService { get; }
        IBcmBiaResourcesRequiredService BcmBiaResourcesRequiredService { get; }
        IBcmBiaInterRelatedActivityService BcmBiaInterRelatedActivityService { get; }
        IBcmBiaProcessDependencyService BcmBiaProcessDependencyService { get; }
        IBcmBiaLocationDependencyService BcmBiaLocationDependencyService { get; }
        IBcmBiaCompletionHistoryService BcmBiaCompletionHistoryService { get; }
        IBcmBiaApprovalService BcmBiaApprovalService { get; }
        IBcmBiaReviewerService BcmBiaReviewerService { get; }
        IBcmBiaAuthorService BcmBiaAuthorService { get; }
        IBcmBiaReferenceService BcmBiaReferenceService { get; }
    }
}
