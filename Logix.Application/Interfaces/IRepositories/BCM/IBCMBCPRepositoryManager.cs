using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.BCP;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMBCPRepositoryManager //BCP
    {
        IBcmBcpPlanRepository BcmBcpPlanRepository { get; }
        IBcmBcpPlanReviewerRepository BcmBcpPlanReviewerRepository { get; }
        IBcmBcpPlanAuthorRepository BcmBcpPlanAuthorRepository { get; }
        IBcmBcpPlanDocumentRepository BcmBcpPlanDocumentRepository { get; }
        IBcmBcpPlanLocationRepository BcmBcpPlanLocationRepository { get; }
        IBcmBcpRoleRepository BcmBcpRoleRepository { get; }
        IBcmBcpRecoveryActivityRepository BcmBcpRecoveryActivityRepository { get; }
        IBcmBcpRecoveryActivityPlanRepository BcmBcpRecoveryActivityPlanRepository { get; }
        IBcmBcpCommunicationChannelTypeRepository BcmBcpCommunicationChannelTypeRepository { get; }
        IBcmBcpResponsiblePartyTypeRepository BcmBcpResponsiblePartyTypeRepository { get; }
        IBcmBcpScopeTypeRepository BcmBcpScopeTypeRepository { get; }
        IBcmBcpPlanCommunicationChannelRepository BcmBcpPlanCommunicationChannelRepository { get; }
        IBcmBcpRecoveryActivityStepRepository BcmBcpRecoveryActivityStepRepository { get; }
        IBcmBcpRecoveryStepTeamRepository BcmBcpRecoveryStepTeamRepository { get; }
        IBcmBcpSupportingDocumentRepository BcmBcpSupportingDocumentRepository { get; }
        IBcmBcpInitialResponseRepository BcmBcpInitialResponseRepository { get; }
        IBcmBcpResponsiblePartyRepository BcmBcpResponsiblePartyRepository { get; }
        IBcmBcpScopeRepository BcmBcpScopeRepository { get; }
        IBcmBcpCommunicationplanRepository BcmBcpCommunicationplanRepository { get; }
        IBcmBcpTargetAudinaceRepository BcmBcpTargetAudinaceRepository { get; }
        IBcmBcpInternalBcmcontactRepository BcmBcpInternalBcmcontactRepository { get; }
        IBcmBcpVendorContactRepository BcmBcpVendorContactRepository { get; }
        IBcmBcpBcpotherContactRepository BcmBcpBcpotherContactRepository { get; }
        IBcmBcpRelatedExcersiseRepository BcmBcpRelatedExcersiseRepository { get; }
        IBcmBcpRelatedPlanRepository BcmBcpRelatedPlanRepository { get; }
        IBcmBcpReturnChecklistDetailRepository BcmBcpReturnChecklistDetailRepository { get; }
        IBcmBcpReturnChecklistRepository BcmBcpReturnChecklistRepository { get; }
        IBcmBcpCommunicationChannelsModeRepository BcmBcpCommunicationChannelsModeRepository { get; }
        IBcmBcpEmergencyContactRepository BcmBcpEmergencyContactRepository { get; }
        IBcmBcpScopeAppRepository BcmBcpScopeAppRepository { get; }
        IBcmBcpScopeProRepository BcmBcpScopeProRepository { get; }
        IBcmBcpScopeVendorRepository BcmBcpScopeVendorRepository { get; }
        IBcmBcpScopeServRepository BcmBcpScopeServRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
