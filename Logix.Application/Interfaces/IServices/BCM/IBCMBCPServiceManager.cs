using Logix.Application.Interfaces.IServices.BCM.BCP;


namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMBCPServiceManager //BCP
    {
        IBcmBcpPlanService BcmBcpPlanService { get; }
        IBcmBcpPlanReviewerService BcmBcpPlanReviewerService { get; }
        IBcmBcpPlanAuthorService BcmBcpPlanAuthorService { get; }
        IBcmBcpPlanDocumentService BcmBcpPlanDocumentService { get; }
        IBcmBcpPlanLocationService BcmBcpPlanLocationService { get; }
        IBcmBcpRoleService BcmBcpRoleService { get; }
        IBcmBcpRecoveryActivityService BcmBcpRecoveryActivityService { get; }
        IBcmBcpRecoveryActivityPlanService BcmBcpRecoveryActivityPlanService { get; }
        IBcmBcpCommunicationChannelTypeService BcmBcpCommunicationChannelTypeService { get; }
        IBcmBcpResponsiblePartyTypeService BcmBcpResponsiblePartyTypeService { get; }
        IBcmBcpScopeTypeService BcmBcpScopeTypeService { get; }
        IBcmBcpPlanCommunicationChannelService BcmBcpPlanCommunicationChannelService { get; }
        IBcmBcpRecoveryActivityStepService BcmBcpRecoveryActivityStepService { get; }
        IBcmBcpRecoveryStepTeamService BcmBcpRecoveryStepTeamService { get; }
        IBcmBcpSupportingDocumentService BcmBcpSupportingDocumentService { get; }
        IBcmBcpInitialResponseService BcmBcpInitialResponseService { get; }
        IBcmBcpResponsiblePartyService BcmBcpResponsiblePartyService { get; }
        IBcmBcpScopeService BcmBcpScopeService { get; }
        IBcmBcpCommunicationplanService BcmBcpCommunicationplanService { get; }
        IBcmBcpTargetAudinaceService BcmBcpTargetAudinaceService { get; }
        IBcmBcpInternalBcmcontactService BcmBcpInternalBcmcontactService { get; }
        IBcmBcpVendorContactService BcmBcpVendorContactService { get; }
        IBcmBcpBcpotherContactService BcmBcpBcpotherContactService { get; }
        IBcmBcpRelatedExcersiseService BcmBcpRelatedExcersiseService { get; }
        IBcmBcpRelatedPlanService BcmBcpRelatedPlanService { get; }
        IBcmBcpReturnChecklistDetailService BcmBcpReturnChecklistDetailService { get; }
        IBcmBcpReturnChecklistService BcmBcpReturnChecklistService { get; }
        IBcmBcpCommunicationChannelsModeService BcmBcpCommunicationChannelsModeService { get; }
        IBcmBcpEmergencyContactService BcmBcpEmergencyContactService { get; }
        IBcmBcpScopeAppService BcmBcpScopeAppService { get; }
        IBcmBcpScopeProService BcmBcpScopeProService { get; }
        IBcmBcpScopeVendorService BcmBcpScopeVendorService { get; }
        IBcmBcpScopeServService BcmBcpScopeServService { get; }
    }
}
