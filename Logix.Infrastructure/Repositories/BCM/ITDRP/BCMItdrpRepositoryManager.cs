using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;

namespace Logix.Infrastructure.Repositories.BCM.ITDRP
{
    public class BCMItdrpRepositoryManager : IBCMItdrpRepositoryManager
    {
        private readonly IBcmItdrpPlanRepository bcmItdrpPlanRepository;
        private readonly IBcmItdrpServicesandAppRepository bcmItdrpServicesandAppRepository;
        private readonly IBcmItdrpServicesAttributeRepository bcmItdrpServicesAttributeRepository;
        private readonly IBcmItdrpItlocationRepository bcmItdrpItlocationRepository;
        private readonly IBcmItdrpApproverRepository bcmItdrpApproverRepository;
        private readonly IBcmItdrpReviewerRepository bcmItdrpReviewerRepository;
        private readonly IBcmItdrpVendorRepository bcmItdrpVendorRepository;
        private readonly IBcmItdrpTestPlanScheduleRepository bcmItdrpTestPlanScheduleRepository;
        private readonly IBcmItdrpRelatedPlanRepository bcmItdrpRelatedPlanRepository;
        private readonly IBcmItdrpRelatedDocumentRepository bcmItdrpRelatedDocumentRepository;
        private readonly IBcmItdrpRecoveryTeamContactRepository bcmItdrpRecoveryTeamContactRepository;
        private readonly IBcmItdrpRecoveryStepRepository bcmItdrpRecoveryStepRepository;
        private readonly IBcmItdrpPeriodicRecoverTestsTypeRepository bcmItdrpPeriodicRecoverTestsTypeRepository;
        private readonly IBcmItdrpPeriodicRecoverTestRepository bcmItdrpPeriodicRecoverTestRepository;
        private readonly IBcmExternalCommunicationChannelRepository bcmExternalCommunicationChannelRepository;
        private readonly IBcmItdrpPlanRelatedCriseEventRepository bcmItdrpPlanRelatedCriseEventRepository;
        private readonly IUnitOfWork unitOfWork;

        public BCMItdrpRepositoryManager(
             IBcmItdrpPlanRepository bcmItdrpPlanRepository,
             IBcmItdrpServicesandAppRepository bcmItdrpServicesandAppRepository,
             IBcmItdrpServicesAttributeRepository bcmItdrpServicesAttributeRepository,
             IBcmItdrpItlocationRepository bcmItdrpItlocationRepository,
             IBcmItdrpApproverRepository bcmItdrpApproverRepository,
             IBcmItdrpReviewerRepository bcmItdrpReviewerRepository,
             IBcmItdrpVendorRepository bcmItdrpVendorRepository,
             IBcmItdrpTestPlanScheduleRepository bcmItdrpTestPlanScheduleRepository,
             IBcmItdrpRelatedPlanRepository bcmItdrpRelatedPlanRepository,
             IBcmItdrpRelatedDocumentRepository bcmItdrpRelatedDocumentRepository,
             IBcmItdrpRecoveryTeamContactRepository bcmItdrpRecoveryTeamContactRepository,
             IBcmItdrpRecoveryStepRepository bcmItdrpRecoveryStepRepository,
             IBcmItdrpPeriodicRecoverTestsTypeRepository bcmItdrpPeriodicRecoverTestsTypeRepository,
             IBcmItdrpPeriodicRecoverTestRepository bcmItdrpPeriodicRecoverTestRepository,
             IBcmExternalCommunicationChannelRepository bcmExternalCommunicationChannelRepository,
             IBcmItdrpPlanRelatedCriseEventRepository bcmItdrpPlanRelatedCriseEventRepository,
            IUnitOfWork unitOfWork
            )
        {
            this.bcmItdrpPlanRepository = bcmItdrpPlanRepository;
            this.bcmItdrpServicesandAppRepository = bcmItdrpServicesandAppRepository;
            this.bcmItdrpServicesAttributeRepository = bcmItdrpServicesAttributeRepository;
            this.bcmItdrpItlocationRepository = bcmItdrpItlocationRepository;
            this.bcmItdrpApproverRepository = bcmItdrpApproverRepository;
            this.bcmItdrpReviewerRepository = bcmItdrpReviewerRepository;
            this.bcmItdrpVendorRepository = bcmItdrpVendorRepository;
            this.bcmItdrpTestPlanScheduleRepository = bcmItdrpTestPlanScheduleRepository;
            this.bcmItdrpRelatedPlanRepository = bcmItdrpRelatedPlanRepository;
            this.bcmItdrpRelatedDocumentRepository = bcmItdrpRelatedDocumentRepository;
            this.bcmItdrpRecoveryTeamContactRepository = bcmItdrpRecoveryTeamContactRepository;
            this.bcmItdrpRecoveryStepRepository = bcmItdrpRecoveryStepRepository;
            this.bcmItdrpPeriodicRecoverTestsTypeRepository = bcmItdrpPeriodicRecoverTestsTypeRepository;
            this.bcmItdrpPeriodicRecoverTestRepository = bcmItdrpPeriodicRecoverTestRepository;
            this.bcmExternalCommunicationChannelRepository = bcmExternalCommunicationChannelRepository;
            this.bcmItdrpPlanRelatedCriseEventRepository = bcmItdrpPlanRelatedCriseEventRepository;

            this.unitOfWork = unitOfWork;
        }
        public IBcmItdrpPlanRepository BcmItdrpPlanRepository => bcmItdrpPlanRepository;
        public IBcmItdrpServicesandAppRepository BcmItdrpServicesandAppRepository => bcmItdrpServicesandAppRepository;
        public IBcmItdrpServicesAttributeRepository BcmItdrpServicesAttributeRepository => bcmItdrpServicesAttributeRepository;
        public IBcmItdrpItlocationRepository BcmItdrpItlocationRepository => bcmItdrpItlocationRepository;
        public IBcmItdrpApproverRepository BcmItdrpApproverRepository => bcmItdrpApproverRepository;
        public IBcmItdrpReviewerRepository BcmItdrpReviewerRepository => bcmItdrpReviewerRepository;
        public IBcmItdrpVendorRepository BcmItdrpVendorRepository => bcmItdrpVendorRepository;
        public IBcmItdrpTestPlanScheduleRepository BcmItdrpTestPlanScheduleRepository => bcmItdrpTestPlanScheduleRepository;
        public IBcmItdrpRelatedPlanRepository BcmItdrpRelatedPlanRepository => bcmItdrpRelatedPlanRepository;
        public IBcmItdrpRelatedDocumentRepository BcmItdrpRelatedDocumentRepository => bcmItdrpRelatedDocumentRepository;
        public IBcmItdrpRecoveryTeamContactRepository BcmItdrpRecoveryTeamContactRepository => bcmItdrpRecoveryTeamContactRepository;
        public IBcmItdrpRecoveryStepRepository BcmItdrpRecoveryStepRepository => bcmItdrpRecoveryStepRepository;
        public IBcmItdrpPeriodicRecoverTestsTypeRepository BcmItdrpPeriodicRecoverTestsTypeRepository => bcmItdrpPeriodicRecoverTestsTypeRepository;
        public IBcmItdrpPeriodicRecoverTestRepository BcmItdrpPeriodicRecoverTestRepository => bcmItdrpPeriodicRecoverTestRepository;
        public IBcmExternalCommunicationChannelRepository BcmExternalCommunicationChannelRepository => bcmExternalCommunicationChannelRepository;


        public IUnitOfWork UnitOfWork => unitOfWork;

        public IBcmItdrpPlanRelatedCriseEventRepository BcmItdrpPlanRelatedCriseEventRepository => bcmItdrpPlanRelatedCriseEventRepository;
    }
}
