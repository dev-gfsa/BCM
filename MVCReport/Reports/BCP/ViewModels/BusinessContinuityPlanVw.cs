using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace MVCReport.Reports.BCP.ViewModels
{
    public class BusinessContinuityPlanVw
    {
        public BcmBcpPlanDto? bcmBcpPlan {  get; set; }

        public List<BcmBcpPlanReviewerDto?> PlanReviewer {  get; set; }

        public List<BcmBcpPlanAuthorDto?> BcpPlanAuthor { get; set; }

        public List<BcmBcpPlanLocationDto?> PlanLocation { get; set; }

        public List<BcmBcpInitialResponseDto?> InitialResponse { get; set; }

        public List<BcmBcpRecoveryActivityDto?> RecoveryActivity { get; set; }

        public List< BcmBcpCommunicationplanDto?> Communicationplan { get; set; }

        public List< BcmBcpCommunicationChannelsModesVw?> CommunicationChannelsModes {  get; set; } 

        public List<BcmBcpRecoveryActivityPlansVw?> RecoveryActivityPlans{ get; set; }

        public List<BcmBcpRoleDto?> BcpRoles { get; set; }

        public List<BcmBcpRelatedPlansVw?> RelatedPlans { get; set; }

        public List<BcmBcpRelatedExcersiseVw?> RelatedExcersises { get; set; }

        public List<BcmBcpScopeAppVw?> scopeApps { get; set; }

        public List<BcmBcpScopeProVw?> ScopePros { get; set; }

        public List<BcmBcpScopeServVw?>  ScopeServ { get; set; }

        public List<BcmBcpScopeVendorVw?> BcpScopeVendors { get; set; }

        public List<BcmBcpCommunicationplanDto?> BcpCommunicationplans { get; set; }

        public List<BcmBcpEmergencyContactDto?> BcpEmergencyContactDtos { get; set; }

        public List<BcmBcpPlanDocumentDto?> BcpPlanDocumentDtos { get; set; }

        public List<BcmBcpInternalBcmcontactVw?> BcpInternalBcmcontacts { get; set; }
        public List<BcmBcpVendorContactVw?> BcpVendorContacts { get; set; }
        public List<BcmBcpBcpotherContactDto?> BcpBcpotherContactDtos { get; set; }

        

    }
}
