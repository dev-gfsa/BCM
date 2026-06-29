using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.BCP;

namespace Logix.Infrastructure.Repositories.BCM.BCP
{
    public class BCMBCPRepositoryManager : IBCMBCPRepositoryManager //BCP
    {
        private readonly IBcmBcpPlanRepository bcmBcpPlanRepository;
        private readonly IBcmBcpPlanReviewerRepository bcmBcpPlanReviewerRepository;
        private readonly IBcmBcpPlanAuthorRepository bcmBcpPlanAuthorRepository;
        private readonly IBcmBcpPlanDocumentRepository bcmBcpPlanDocumentRepository;
        private readonly IBcmBcpPlanLocationRepository bcmBcpPlanLocationRepository;
        private readonly IBcmBcpRoleRepository bcmBcpRoleRepository;
        private readonly IBcmBcpRecoveryActivityRepository bcmBcpRecoveryActivityRepository;
        private readonly IBcmBcpRecoveryActivityPlanRepository bcmBcpRecoveryActivityPlanRepository;
        private readonly IBcmBcpCommunicationChannelTypeRepository bcmBcpCommunicationChannelTypeRepository;
        private readonly IBcmBcpResponsiblePartyTypeRepository bcmBcpResponsiblePartyTypeRepository;
        private readonly IBcmBcpScopeTypeRepository bcmBcpScopeTypeRepository;
        private readonly IBcmBcpPlanCommunicationChannelRepository bcmBcpPlanCommunicationChannelRepository;
        private readonly IBcmBcpRecoveryActivityStepRepository bcmBcpRecoveryActivityStepRepository;
        private readonly IBcmBcpRecoveryStepTeamRepository bcmBcpRecoveryStepTeamRepository;
        private readonly IBcmBcpSupportingDocumentRepository bcmBcpSupportingDocumentRepository;
        private readonly IBcmBcpInitialResponseRepository bcmBcpInitialResponseRepository;
        private readonly IBcmBcpResponsiblePartyRepository bcmBcpResponsiblePartyRepository;
        private readonly IBcmBcpScopeRepository bcmBcpScopeRepository;
        private readonly IBcmBcpCommunicationplanRepository bcmBcpCommunicationplanRepository;
        private readonly IBcmBcpTargetAudinaceRepository bcmBcpTargetAudinaceRepository;
        private readonly IBcmBcpInternalBcmcontactRepository bcmBcpInternalBcmcontactRepository;
        private readonly IBcmBcpVendorContactRepository bcmBcpVendorContactRepository;
        private readonly IBcmBcpBcpotherContactRepository bcmBcpBcpotherContactRepository;
        private readonly IBcmBcpRelatedExcersiseRepository bcmBcpRelatedExcersiseRepository;
        private readonly IBcmBcpRelatedPlanRepository bcmBcpRelatedPlanRepository;
        private readonly IBcmBcpReturnChecklistDetailRepository bcmBcpReturnChecklistDetailRepository;
        private readonly IBcmBcpReturnChecklistRepository bcmBcpReturnChecklistRepository;
        private readonly IBcmBcpCommunicationChannelsModeRepository bcmBcpCommunicationChannelsModeRepository;
        private readonly IBcmBcpEmergencyContactRepository bcmBcpEmergencyContactRepository;
        private readonly IBcmBcpScopeAppRepository bcmBcpScopeAppRepository;
        private readonly IBcmBcpScopeProRepository bcmBcpScopeProRepository;
        private readonly IBcmBcpScopeServRepository bcmBcpScopeServRepository;
        private readonly IBcmBcpScopeVendorRepository bcmBcpScopeVendorRepository;
        private readonly IUnitOfWork unitOfWork;


        public BCMBCPRepositoryManager(
            IBcmBcpPlanRepository bcmBcpPlanRepository,
            IBcmBcpPlanReviewerRepository bcmBcpPlanReviewerRepository,
            IBcmBcpPlanAuthorRepository bcmBcpPlanAuthorRepository,
            IBcmBcpPlanDocumentRepository bcmBcpPlanDocumentRepository,
            IBcmBcpPlanLocationRepository bcmBcpPlanLocationRepository,
            IBcmBcpRoleRepository bcmBcpRoleRepository,
            IBcmBcpRecoveryActivityRepository bcmBcpRecoveryActivityRepository,
            IBcmBcpRecoveryActivityPlanRepository bcmBcpRecoveryActivityPlanRepository,
            IBcmBcpCommunicationChannelTypeRepository bcmBcpCommunicationChannelTypeRepository,
            IBcmBcpResponsiblePartyTypeRepository bcmBcpResponsiblePartyTypeRepository,
            IBcmBcpScopeTypeRepository bcmBcpScopeTypeRepository,
            IBcmBcpPlanCommunicationChannelRepository bcmBcpPlanCommunicationChannelRepository,
            IBcmBcpRecoveryActivityStepRepository bcmBcpRecoveryActivityStepRepository,
            IBcmBcpRecoveryStepTeamRepository bcmBcpRecoveryStepTeamRepository,
            IBcmBcpSupportingDocumentRepository bcmBcpSupportingDocumentRepository,
            IBcmBcpInitialResponseRepository bcmBcpInitialResponseRepository,
            IBcmBcpResponsiblePartyRepository bcmBcpResponsiblePartyRepository,
            IBcmBcpScopeRepository bcmBcpScopeRepository,
            IBcmBcpCommunicationplanRepository bcmBcpCommunicationplanRepository,
            IBcmBcpTargetAudinaceRepository bcmBcpTargetAudinaceRepository,
            IBcmBcpInternalBcmcontactRepository bcmBcpInternalBcmcontactRepository,
            IBcmBcpVendorContactRepository bcmBcpVendorContactRepository,
            IBcmBcpBcpotherContactRepository bcmBcpBcpotherContactRepository,
            IBcmBcpRelatedExcersiseRepository bcmBcpRelatedExcersiseRepository,
            IBcmBcpRelatedPlanRepository bcmBcpRelatedPlanRepository,
            IBcmBcpReturnChecklistDetailRepository bcmBcpReturnChecklistDetailRepository,
            IBcmBcpReturnChecklistRepository bcmBcpReturnChecklistRepository,
            IBcmBcpCommunicationChannelsModeRepository bcmBcpCommunicationChannelsModeRepository,
            IBcmBcpEmergencyContactRepository bcmBcpEmergencyContactRepository,
            IBcmBcpScopeAppRepository bcmBcpScopeAppRepository,
            IBcmBcpScopeProRepository bcmBcpScopeProRepository,
            IBcmBcpScopeServRepository bcmBcpScopeServRepository,
            IBcmBcpScopeVendorRepository bcmBcpScopeVendorRepository,
            IUnitOfWork unitOfWork
            )
        {
            this.bcmBcpPlanRepository = bcmBcpPlanRepository;
            this.bcmBcpPlanReviewerRepository = bcmBcpPlanReviewerRepository;
            this.bcmBcpPlanAuthorRepository = bcmBcpPlanAuthorRepository;
            this.bcmBcpPlanDocumentRepository = bcmBcpPlanDocumentRepository;
            this.bcmBcpPlanLocationRepository = bcmBcpPlanLocationRepository;
            this.bcmBcpRoleRepository = bcmBcpRoleRepository;
            this.bcmBcpRecoveryActivityRepository = bcmBcpRecoveryActivityRepository;
            this.bcmBcpRecoveryActivityPlanRepository = bcmBcpRecoveryActivityPlanRepository;
            this.bcmBcpCommunicationChannelTypeRepository = bcmBcpCommunicationChannelTypeRepository;
            this.bcmBcpResponsiblePartyTypeRepository = bcmBcpResponsiblePartyTypeRepository;
            this.bcmBcpScopeTypeRepository = bcmBcpScopeTypeRepository;
            this.bcmBcpPlanCommunicationChannelRepository = bcmBcpPlanCommunicationChannelRepository;
            this.bcmBcpRecoveryActivityStepRepository = bcmBcpRecoveryActivityStepRepository;
            this.bcmBcpRecoveryStepTeamRepository = bcmBcpRecoveryStepTeamRepository;
            this.bcmBcpSupportingDocumentRepository = bcmBcpSupportingDocumentRepository;
            this.bcmBcpInitialResponseRepository = bcmBcpInitialResponseRepository;
            this.bcmBcpResponsiblePartyRepository = bcmBcpResponsiblePartyRepository;
            this.bcmBcpScopeRepository = bcmBcpScopeRepository;
            this.bcmBcpCommunicationplanRepository = bcmBcpCommunicationplanRepository;
            this.bcmBcpTargetAudinaceRepository = bcmBcpTargetAudinaceRepository;
            this.bcmBcpInternalBcmcontactRepository = bcmBcpInternalBcmcontactRepository;
            this.bcmBcpVendorContactRepository = bcmBcpVendorContactRepository;
            this.bcmBcpBcpotherContactRepository = bcmBcpBcpotherContactRepository;
            this.bcmBcpRelatedExcersiseRepository = bcmBcpRelatedExcersiseRepository;
            this.bcmBcpRelatedPlanRepository = bcmBcpRelatedPlanRepository;
            this.bcmBcpReturnChecklistDetailRepository = bcmBcpReturnChecklistDetailRepository;
            this.bcmBcpReturnChecklistRepository = bcmBcpReturnChecklistRepository;
            this.bcmBcpCommunicationChannelsModeRepository = bcmBcpCommunicationChannelsModeRepository;
            this.bcmBcpEmergencyContactRepository = bcmBcpEmergencyContactRepository;
            this.bcmBcpScopeAppRepository = bcmBcpScopeAppRepository;
            this.bcmBcpScopeProRepository = bcmBcpScopeProRepository;
            this.bcmBcpScopeServRepository = bcmBcpScopeServRepository;
            this.bcmBcpScopeVendorRepository = bcmBcpScopeVendorRepository;
            this.unitOfWork = unitOfWork;
        }

        public IBcmBcpPlanRepository BcmBcpPlanRepository => bcmBcpPlanRepository;
        public IBcmBcpPlanReviewerRepository BcmBcpPlanReviewerRepository => bcmBcpPlanReviewerRepository;
        public IBcmBcpPlanAuthorRepository BcmBcpPlanAuthorRepository => bcmBcpPlanAuthorRepository;
        public IBcmBcpPlanDocumentRepository BcmBcpPlanDocumentRepository => bcmBcpPlanDocumentRepository;
        public IBcmBcpPlanLocationRepository BcmBcpPlanLocationRepository => bcmBcpPlanLocationRepository;
        public IBcmBcpRoleRepository BcmBcpRoleRepository => bcmBcpRoleRepository;
        public IBcmBcpRecoveryActivityRepository BcmBcpRecoveryActivityRepository => bcmBcpRecoveryActivityRepository;
        public IBcmBcpRecoveryActivityPlanRepository BcmBcpRecoveryActivityPlanRepository => bcmBcpRecoveryActivityPlanRepository;
        public IBcmBcpCommunicationChannelTypeRepository BcmBcpCommunicationChannelTypeRepository => bcmBcpCommunicationChannelTypeRepository;
        public IBcmBcpResponsiblePartyTypeRepository BcmBcpResponsiblePartyTypeRepository => bcmBcpResponsiblePartyTypeRepository;
        public IBcmBcpScopeTypeRepository BcmBcpScopeTypeRepository => bcmBcpScopeTypeRepository;
        public IBcmBcpPlanCommunicationChannelRepository BcmBcpPlanCommunicationChannelRepository => bcmBcpPlanCommunicationChannelRepository;
        public IBcmBcpRecoveryActivityStepRepository BcmBcpRecoveryActivityStepRepository => bcmBcpRecoveryActivityStepRepository;
        public IBcmBcpRecoveryStepTeamRepository BcmBcpRecoveryStepTeamRepository => bcmBcpRecoveryStepTeamRepository;
        public IBcmBcpSupportingDocumentRepository BcmBcpSupportingDocumentRepository => bcmBcpSupportingDocumentRepository;
        public IBcmBcpInitialResponseRepository BcmBcpInitialResponseRepository => bcmBcpInitialResponseRepository;
        public IBcmBcpResponsiblePartyRepository BcmBcpResponsiblePartyRepository => bcmBcpResponsiblePartyRepository;
        public IBcmBcpScopeRepository BcmBcpScopeRepository => bcmBcpScopeRepository;
        public IBcmBcpCommunicationplanRepository BcmBcpCommunicationplanRepository => bcmBcpCommunicationplanRepository;
        public IBcmBcpTargetAudinaceRepository BcmBcpTargetAudinaceRepository => bcmBcpTargetAudinaceRepository;
        public IBcmBcpInternalBcmcontactRepository BcmBcpInternalBcmcontactRepository => bcmBcpInternalBcmcontactRepository;
        public IBcmBcpVendorContactRepository BcmBcpVendorContactRepository => bcmBcpVendorContactRepository;
        public IBcmBcpBcpotherContactRepository BcmBcpBcpotherContactRepository => bcmBcpBcpotherContactRepository;
        public IBcmBcpRelatedExcersiseRepository BcmBcpRelatedExcersiseRepository => bcmBcpRelatedExcersiseRepository;
        public IBcmBcpRelatedPlanRepository BcmBcpRelatedPlanRepository => bcmBcpRelatedPlanRepository;
        public IBcmBcpReturnChecklistDetailRepository BcmBcpReturnChecklistDetailRepository => bcmBcpReturnChecklistDetailRepository;
        public IBcmBcpReturnChecklistRepository BcmBcpReturnChecklistRepository => bcmBcpReturnChecklistRepository;
        public IBcmBcpCommunicationChannelsModeRepository BcmBcpCommunicationChannelsModeRepository => bcmBcpCommunicationChannelsModeRepository;
        public IBcmBcpEmergencyContactRepository BcmBcpEmergencyContactRepository => bcmBcpEmergencyContactRepository;
        public IBcmBcpScopeAppRepository BcmBcpScopeAppRepository => bcmBcpScopeAppRepository;
        public IBcmBcpScopeProRepository BcmBcpScopeProRepository => bcmBcpScopeProRepository;
        public IBcmBcpScopeServRepository BcmBcpScopeServRepository => bcmBcpScopeServRepository;
        public IBcmBcpScopeVendorRepository BcmBcpScopeVendorRepository => bcmBcpScopeVendorRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

    }
}
