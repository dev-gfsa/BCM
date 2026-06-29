using Logix.Application.Interfaces.IServices.BCM.ITDRP;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMItdrpServiceManager
    {
        IBcmItdrpPlanService BcmItdrpPlanService { get; }
        IBcmItdrpServicesandAppService BcmItdrpServicesandAppService { get; }
        IBcmItdrpServicesAttributeService BcmItdrpServicesAttributeService { get; }
        IBcmItdrpItlocationService BcmItdrpItlocationService { get; }
        IBcmItdrpApproverService BcmItdrpApproverService { get; }
        IBcmItdrpReviewerService BcmItdrpReviewerService { get; }
        IBcmItdrpVendorService BcmItdrpVendorService { get; }
        IBcmItdrpTestPlanScheduleService BcmItdrpTestPlanScheduleService { get; }
        IBcmItdrpRelatedPlanService BcmItdrpRelatedPlanService { get; }
        IBcmItdrpRelatedDocumentService BcmItdrpRelatedDocumentService { get; }
        IBcmItdrpRecoveryTeamContactService BcmItdrpRecoveryTeamContactService { get; }
        IBcmItdrpRecoveryStepService BcmItdrpRecoveryStepService { get; }
        IBcmItdrpPeriodicRecoverTestsTypeService BcmItdrpPeriodicRecoverTestsTypeService { get; }
        IBcmItdrpPeriodicRecoverTestService BcmItdrpPeriodicRecoverTestService { get; }
        IBcmExternalCommunicationChannelService BcmExternalCommunicationChannelService { get; }

        IBcmItdrpPlanRelatedCriseEventService BcmItdrpPlanRelatedCriseEventService { get; }


    }
}
