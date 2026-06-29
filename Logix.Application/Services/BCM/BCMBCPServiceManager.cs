using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.BCP;

namespace Logix.Application.Services.BCM
{
    public class BCMBCPServiceManager : IBCMBCPServiceManager //BCP
    {
        private readonly IBcmBcpPlanService bcmBcpPlanService;
        private readonly IBcmBcpPlanReviewerService bcmBcpPlanReviewerService;
        private readonly IBcmBcpPlanAuthorService bcmBcpPlanAuthorService;
        private readonly IBcmBcpPlanDocumentService bcmBcpPlanDocumentService;
        private readonly IBcmBcpPlanLocationService bcmBcpPlanLocationService;
        private readonly IBcmBcpRoleService bcmBcpRoleService;
        private readonly IBcmBcpRecoveryActivityService bcmBcpRecoveryActivityService;
        private readonly IBcmBcpRecoveryActivityPlanService bcmBcpRecoveryActivityPlanService;
        private readonly IBcmBcpCommunicationChannelTypeService bcmBcpCommunicationChannelTypeService;
        private readonly IBcmBcpResponsiblePartyTypeService bcmBcpResponsiblePartyTypeService;
        private readonly IBcmBcpScopeTypeService bcmBcpScopeTypeService;
        private readonly IBcmBcpPlanCommunicationChannelService bcmBcpPlanCommunicationChannelService;
        private readonly IBcmBcpRecoveryActivityStepService bcmBcpRecoveryActivityStepService;
        private readonly IBcmBcpRecoveryStepTeamService bcmBcpRecoveryStepTeamService;
        private readonly IBcmBcpSupportingDocumentService bcmBcpSupportingDocumentService;
        private readonly IBcmBcpInitialResponseService bcmBcpInitialResponseService;
        private readonly IBcmBcpResponsiblePartyService bcmBcpResponsiblePartyService;
        private readonly IBcmBcpScopeService bcmBcpScopeService;
        private readonly IBcmBcpCommunicationplanService bcmBcpCommunicationplanService;
        private readonly IBcmBcpTargetAudinaceService bcmBcpTargetAudinaceService;
        private readonly IBcmBcpInternalBcmcontactService bcmBcpInternalBcmcontactService;
        private readonly IBcmBcpVendorContactService bcmBcpVendorContactService;
        private readonly IBcmBcpBcpotherContactService bcmBcpBcpotherContactService;
        private readonly IBcmBcpRelatedExcersiseService bcmBcpRelatedExcersiseService;
        private readonly IBcmBcpRelatedPlanService bcmBcpRelatedPlanService;
        private readonly IBcmBcpReturnChecklistDetailService bcmBcpReturnChecklistDetailService;
        private readonly IBcmBcpReturnChecklistService bcmBcpReturnChecklistService;
        private readonly IBcmBcpCommunicationChannelsModeService bcmBcpCommunicationChannelsModeService;
        private readonly IBcmBcpEmergencyContactService bcmBcpEmergencyContactService;
        private readonly IBcmBcpScopeAppService bcmBcpScopeAppService;
        private readonly IBcmBcpScopeProService bcmBcpScopeProService;
        private readonly IBcmBcpScopeVendorService bcmBcpScopeVendorService;
        private readonly IBcmBcpScopeServService bcmBcpScopeServService;

        public BCMBCPServiceManager(
            IBcmBcpPlanService bcmBcpPlanService,
            IBcmBcpPlanReviewerService bcmBcpPlanReviewerService,
            IBcmBcpPlanAuthorService bcmBcpPlanAuthorService,
            IBcmBcpPlanDocumentService bcmBcpPlanDocumentService,
            IBcmBcpPlanLocationService bcmBcpPlanLocationService,
            IBcmBcpRoleService bcmBcpRoleService,
            IBcmBcpRecoveryActivityService bcmBcpRecoveryActivityService,
            IBcmBcpRecoveryActivityPlanService bcmBcpRecoveryActivityPlanService,
            IBcmBcpCommunicationChannelTypeService bcmBcpCommunicationChannelTypeService,
            IBcmBcpResponsiblePartyTypeService bcmBcpResponsiblePartyTypeService,
            IBcmBcpScopeTypeService bcmBcpScopeTypeService,
            IBcmBcpPlanCommunicationChannelService bcmBcpPlanCommunicationChannelService,
            IBcmBcpRecoveryActivityStepService bcmBcpRecoveryActivityStepService,
            IBcmBcpRecoveryStepTeamService bcmBcpRecoveryStepTeamService,
            IBcmBcpSupportingDocumentService bcmBcpSupportingDocumentService,
            IBcmBcpInitialResponseService bcmBcpInitialResponseService,
            IBcmBcpResponsiblePartyService bcmBcpResponsiblePartyService,
            IBcmBcpScopeService bcmBcpScopeService,
            IBcmBcpCommunicationplanService bcmBcpCommunicationplanService,
            IBcmBcpTargetAudinaceService bcmBcpTargetAudinaceService,
            IBcmBcpInternalBcmcontactService bcmBcpInternalBcmcontactService,
            IBcmBcpVendorContactService bcmBcpVendorContactService,
            IBcmBcpBcpotherContactService bcmBcpBcpotherContactService,
            IBcmBcpRelatedExcersiseService bcmBcpRelatedExcersiseService,
            IBcmBcpRelatedPlanService bcmBcpRelatedPlanService,
            IBcmBcpReturnChecklistDetailService bcmBcpReturnChecklistDetailService,
            IBcmBcpReturnChecklistService bcmBcpReturnChecklistService,
            IBcmBcpCommunicationChannelsModeService bcmBcpCommunicationChannelsModeService,
            IBcmBcpEmergencyContactService bcmBcpEmergencyContactService,
            IBcmBcpScopeAppService bcmBcpScopeAppService,
            IBcmBcpScopeProService bcmBcpScopeProService,
            IBcmBcpScopeVendorService bcmBcpScopeVendorService,
            IBcmBcpScopeServService bcmBcpScopeServService
            )
        {
            this.bcmBcpPlanService = bcmBcpPlanService;
            this.bcmBcpPlanReviewerService = bcmBcpPlanReviewerService;
            this.bcmBcpPlanAuthorService = bcmBcpPlanAuthorService;
            this.bcmBcpPlanDocumentService = bcmBcpPlanDocumentService;
            this.bcmBcpPlanLocationService = bcmBcpPlanLocationService;
            this.bcmBcpRoleService = bcmBcpRoleService;
            this.bcmBcpRecoveryActivityService = bcmBcpRecoveryActivityService;
            this.bcmBcpRecoveryActivityPlanService = bcmBcpRecoveryActivityPlanService;
            this.bcmBcpCommunicationChannelTypeService = bcmBcpCommunicationChannelTypeService;
            this.bcmBcpResponsiblePartyTypeService = bcmBcpResponsiblePartyTypeService;
            this.bcmBcpScopeTypeService = bcmBcpScopeTypeService;
            this.bcmBcpPlanCommunicationChannelService = bcmBcpPlanCommunicationChannelService;
            this.bcmBcpRecoveryActivityStepService = bcmBcpRecoveryActivityStepService;
            this.bcmBcpRecoveryStepTeamService = bcmBcpRecoveryStepTeamService;
            this.bcmBcpSupportingDocumentService = bcmBcpSupportingDocumentService;
            this.bcmBcpInitialResponseService = bcmBcpInitialResponseService;
            this.bcmBcpResponsiblePartyService = bcmBcpResponsiblePartyService;
            this.bcmBcpScopeService = bcmBcpScopeService;
            this.bcmBcpCommunicationplanService = bcmBcpCommunicationplanService;
            this.bcmBcpTargetAudinaceService = bcmBcpTargetAudinaceService;
            this.bcmBcpInternalBcmcontactService = bcmBcpInternalBcmcontactService;
            this.bcmBcpVendorContactService = bcmBcpVendorContactService;
            this.bcmBcpBcpotherContactService = bcmBcpBcpotherContactService;
            this.bcmBcpRelatedExcersiseService = bcmBcpRelatedExcersiseService;
            this.bcmBcpRelatedPlanService = bcmBcpRelatedPlanService;
            this.bcmBcpReturnChecklistDetailService = bcmBcpReturnChecklistDetailService;
            this.bcmBcpReturnChecklistService = bcmBcpReturnChecklistService;
            this.bcmBcpCommunicationChannelsModeService = bcmBcpCommunicationChannelsModeService;
            this.bcmBcpEmergencyContactService = bcmBcpEmergencyContactService;
            this.bcmBcpScopeAppService = bcmBcpScopeAppService;
            this.bcmBcpScopeProService = bcmBcpScopeProService;
            this.bcmBcpScopeVendorService = bcmBcpScopeVendorService;
            this.bcmBcpScopeServService = bcmBcpScopeServService;
        }
        public IBcmBcpPlanService BcmBcpPlanService => bcmBcpPlanService;
        public IBcmBcpPlanReviewerService BcmBcpPlanReviewerService => bcmBcpPlanReviewerService;
        public IBcmBcpPlanAuthorService BcmBcpPlanAuthorService => bcmBcpPlanAuthorService;
        public IBcmBcpPlanDocumentService BcmBcpPlanDocumentService => bcmBcpPlanDocumentService;
        public IBcmBcpPlanLocationService BcmBcpPlanLocationService => bcmBcpPlanLocationService;
        public IBcmBcpRoleService BcmBcpRoleService => bcmBcpRoleService;
        public IBcmBcpRecoveryActivityService BcmBcpRecoveryActivityService => bcmBcpRecoveryActivityService;
        public IBcmBcpRecoveryActivityPlanService BcmBcpRecoveryActivityPlanService => bcmBcpRecoveryActivityPlanService;
        public IBcmBcpCommunicationChannelTypeService BcmBcpCommunicationChannelTypeService => bcmBcpCommunicationChannelTypeService;
        public IBcmBcpResponsiblePartyTypeService BcmBcpResponsiblePartyTypeService => bcmBcpResponsiblePartyTypeService;
        public IBcmBcpScopeTypeService BcmBcpScopeTypeService => bcmBcpScopeTypeService;
        public IBcmBcpPlanCommunicationChannelService BcmBcpPlanCommunicationChannelService => bcmBcpPlanCommunicationChannelService;
        public IBcmBcpRecoveryActivityStepService BcmBcpRecoveryActivityStepService => bcmBcpRecoveryActivityStepService;
        public IBcmBcpRecoveryStepTeamService BcmBcpRecoveryStepTeamService => bcmBcpRecoveryStepTeamService;
        public IBcmBcpSupportingDocumentService BcmBcpSupportingDocumentService => bcmBcpSupportingDocumentService;
        public IBcmBcpInitialResponseService BcmBcpInitialResponseService => bcmBcpInitialResponseService;
        public IBcmBcpResponsiblePartyService BcmBcpResponsiblePartyService => bcmBcpResponsiblePartyService;
        public IBcmBcpScopeService BcmBcpScopeService => bcmBcpScopeService;
        public IBcmBcpCommunicationplanService BcmBcpCommunicationplanService => bcmBcpCommunicationplanService;
        public IBcmBcpTargetAudinaceService BcmBcpTargetAudinaceService => bcmBcpTargetAudinaceService;
        public IBcmBcpInternalBcmcontactService BcmBcpInternalBcmcontactService => bcmBcpInternalBcmcontactService;
        public IBcmBcpVendorContactService BcmBcpVendorContactService => bcmBcpVendorContactService;
        public IBcmBcpBcpotherContactService BcmBcpBcpotherContactService => bcmBcpBcpotherContactService;
        public IBcmBcpRelatedExcersiseService BcmBcpRelatedExcersiseService => bcmBcpRelatedExcersiseService;
        public IBcmBcpRelatedPlanService BcmBcpRelatedPlanService => bcmBcpRelatedPlanService;
        public IBcmBcpReturnChecklistDetailService BcmBcpReturnChecklistDetailService => bcmBcpReturnChecklistDetailService;
        public IBcmBcpReturnChecklistService BcmBcpReturnChecklistService => bcmBcpReturnChecklistService;
        public IBcmBcpCommunicationChannelsModeService BcmBcpCommunicationChannelsModeService => bcmBcpCommunicationChannelsModeService;
        public IBcmBcpEmergencyContactService BcmBcpEmergencyContactService => bcmBcpEmergencyContactService;
        public IBcmBcpScopeAppService BcmBcpScopeAppService => bcmBcpScopeAppService;
        public IBcmBcpScopeProService BcmBcpScopeProService => bcmBcpScopeProService;
        public IBcmBcpScopeVendorService BcmBcpScopeVendorService => bcmBcpScopeVendorService;
        public IBcmBcpScopeServService BcmBcpScopeServService => bcmBcpScopeServService;
    }
}
