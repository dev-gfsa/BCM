using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.ITDRP;

namespace Logix.Application.Services.BCM
{
    public class BCMItdrpServiceManager : IBCMItdrpServiceManager
    {
        private readonly IBcmItdrpPlanService bcmItdrpPlanService;
        private readonly IBcmItdrpServicesandAppService bcmItdrpServicesandAppService;
        private readonly IBcmItdrpServicesAttributeService bcmItdrpServicesAttributeService;
        private readonly IBcmItdrpItlocationService bcmItdrpItlocationService;
        private readonly IBcmItdrpApproverService bcmItdrpApproverService;
        private readonly IBcmItdrpReviewerService bcmItdrpReviewerService;
        private readonly IBcmItdrpVendorService bcmItdrpVendorService;
        private readonly IBcmItdrpTestPlanScheduleService bcmItdrpTestPlanScheduleService;
        private readonly IBcmItdrpRelatedPlanService bcmItdrpRelatedPlanService;
        private readonly IBcmItdrpRelatedDocumentService bcmItdrpRelatedDocumentService;
        private readonly IBcmItdrpRecoveryTeamContactService bcmItdrpRecoveryTeamContactService;
        private readonly IBcmItdrpRecoveryStepService bcmItdrpRecoveryStepService;
        private readonly IBcmItdrpPeriodicRecoverTestsTypeService bcmItdrpPeriodicRecoverTestsTypeService;
        private readonly IBcmItdrpPeriodicRecoverTestService bcmItdrpPeriodicRecoverTestService;
        private readonly IBcmExternalCommunicationChannelService bcmExternalCommunicationChannelService;
        private readonly IBcmItdrpPlanRelatedCriseEventService bcmItdrpPlanRelatedCriseEventService;



        public BCMItdrpServiceManager(
           IBcmItdrpPlanService bcmItdrpPlanService,
           IBcmItdrpServicesandAppService bcmItdrpServicesandAppService,
           IBcmItdrpServicesAttributeService bcmItdrpServicesAttributeService,
           IBcmItdrpItlocationService bcmItdrpItlocationService,
           IBcmItdrpApproverService bcmItdrpApproverService,
           IBcmItdrpReviewerService bcmItdrpReviewerService,
           IBcmItdrpVendorService bcmItdrpVendorService,
           IBcmItdrpTestPlanScheduleService bcmItdrpTestPlanScheduleService,
           IBcmItdrpRelatedPlanService bcmItdrpRelatedPlanService,
           IBcmItdrpRelatedDocumentService bcmItdrpRelatedDocumentService,
           IBcmItdrpRecoveryTeamContactService bcmItdrpRecoveryTeamContactService,
           IBcmItdrpRecoveryStepService bcmItdrpRecoveryStepService,
           IBcmItdrpPeriodicRecoverTestsTypeService bcmItdrpPeriodicRecoverTestsTypeService,
           IBcmItdrpPeriodicRecoverTestService bcmItdrpPeriodicRecoverTestService,
           IBcmExternalCommunicationChannelService bcmExternalCommunicationChannelService,
           IBcmItdrpPlanRelatedCriseEventService bcmItdrpPlanRelatedCriseEventService



         )
        {
            this.bcmItdrpPlanService = bcmItdrpPlanService;
            this.bcmItdrpServicesandAppService = bcmItdrpServicesandAppService;
            this.bcmItdrpServicesAttributeService = bcmItdrpServicesAttributeService;
            this.bcmItdrpItlocationService = bcmItdrpItlocationService;
            this.bcmItdrpApproverService = bcmItdrpApproverService;
            this.bcmItdrpReviewerService = bcmItdrpReviewerService;
            this.bcmItdrpVendorService = bcmItdrpVendorService;
            this.bcmItdrpTestPlanScheduleService = bcmItdrpTestPlanScheduleService;
            this.bcmItdrpRelatedPlanService = bcmItdrpRelatedPlanService;
            this.bcmItdrpRelatedDocumentService = bcmItdrpRelatedDocumentService;
            this.bcmItdrpRecoveryTeamContactService = bcmItdrpRecoveryTeamContactService;
            this.bcmItdrpRecoveryStepService = bcmItdrpRecoveryStepService;
            this.bcmItdrpPeriodicRecoverTestsTypeService = bcmItdrpPeriodicRecoverTestsTypeService;
            this.bcmItdrpPeriodicRecoverTestService = bcmItdrpPeriodicRecoverTestService;
            this.bcmExternalCommunicationChannelService = bcmExternalCommunicationChannelService;
            this.bcmItdrpPlanRelatedCriseEventService = bcmItdrpPlanRelatedCriseEventService;

        }
        public IBcmItdrpPlanService BcmItdrpPlanService => bcmItdrpPlanService;
        public IBcmItdrpServicesandAppService BcmItdrpServicesandAppService => bcmItdrpServicesandAppService;
        public IBcmItdrpServicesAttributeService BcmItdrpServicesAttributeService => bcmItdrpServicesAttributeService;
        public IBcmItdrpItlocationService BcmItdrpItlocationService => bcmItdrpItlocationService;
        public IBcmItdrpApproverService BcmItdrpApproverService => bcmItdrpApproverService;
        public IBcmItdrpReviewerService BcmItdrpReviewerService => bcmItdrpReviewerService;
        public IBcmItdrpVendorService BcmItdrpVendorService => bcmItdrpVendorService;
        public IBcmItdrpTestPlanScheduleService BcmItdrpTestPlanScheduleService => bcmItdrpTestPlanScheduleService;
        public IBcmItdrpRelatedPlanService BcmItdrpRelatedPlanService => bcmItdrpRelatedPlanService;
        public IBcmItdrpRelatedDocumentService BcmItdrpRelatedDocumentService => bcmItdrpRelatedDocumentService;
        public IBcmItdrpRecoveryTeamContactService BcmItdrpRecoveryTeamContactService => bcmItdrpRecoveryTeamContactService;
        public IBcmItdrpRecoveryStepService BcmItdrpRecoveryStepService => bcmItdrpRecoveryStepService;
        public IBcmItdrpPeriodicRecoverTestsTypeService BcmItdrpPeriodicRecoverTestsTypeService => bcmItdrpPeriodicRecoverTestsTypeService;
        public IBcmItdrpPeriodicRecoverTestService BcmItdrpPeriodicRecoverTestService => bcmItdrpPeriodicRecoverTestService;
        public IBcmExternalCommunicationChannelService BcmExternalCommunicationChannelService => bcmExternalCommunicationChannelService;

        public IBcmItdrpPlanRelatedCriseEventService BcmItdrpPlanRelatedCriseEventService => bcmItdrpPlanRelatedCriseEventService;
    }

}
