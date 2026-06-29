using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.FRP;

namespace Logix.Infrastructure.Repositories.BCM.FRP
{
    public class BCMFRPRepositoryManager : IBCMFRPRepositoryManager // FRP
    {
        private readonly IBcmFrpInternalDependencyRepository bcmFrpInternalDependencyRepository;
        private readonly IBcmFrpRecoveryLocationRepository bcmFrpRecovLocatRepository;
        private readonly IBcmFrpRegulatoryReportRepository bcmFrpRegulatoryReportRepository;
        private readonly IBcmFrpResourcesRequiredRepository bcmFrpResRequiredRepository;

        private readonly IBcmFrpReuqiredDocumentRepository bcmFrpReqDocRepository;

        private readonly IBcmFrpRecoveryScenarioRepository bcmFrpRecovScenarioRepository;
        private readonly IBcmFrpScenarioActivityRepository bcmFrpScenarioActivityRepository;
        private readonly IBcmFrpRecordsFileRepository bcmFrpRecordsFileRepository;

        private readonly IBcmFrpExternalDependencyRepository bcmFrpExtDependencyRepository;
        private readonly IBcmFrpFunctionProcessRepository bcmFrpFunProcessRepository;
        private readonly IBcmFrpRecoveryTeamRepository bcmFrpRecovTeamRepository;
        private readonly IBcmFrpRelatedFunctionRepository bcmFrpRelatedFunRepository;
        private readonly IBcmFrpPreRequisiteChecklistRepository bcmFrpPreReqChecklistRepository;
        private readonly IBcmFrpRecoverPlanRepository bcmFrpRecoverPlanRepository;
        private readonly IBcmFrpInternalContactListRepository bcmFrpInternalContactListRepository;
        private readonly IBcmFrpExternalContactListRepository bcmFrpExternalContactListRepository;
        private readonly IBcmFrpFunctionsContactRepository bcmFrpFunctionsContactRepository;
        private readonly IBcmFrpResourceRepository bcmFrpResourceRepository;


        private readonly IUnitOfWork unitOfWork;

        public BCMFRPRepositoryManager(

            IBcmFrpInternalDependencyRepository bcmFrpInternalDependencyRepository,
            IBcmFrpRecoveryLocationRepository bcmFrpRecovLocatRepository,
            IBcmFrpRegulatoryReportRepository bcmFrpRegulatoryReportRepository,
            IBcmFrpResourcesRequiredRepository bcmFrpResRequiredRepository,
            IBcmFrpReuqiredDocumentRepository bcmFrpReqDocRepository,

            IBcmFrpRecoveryScenarioRepository bcmFrpRecovScenarioRepository,
            IBcmFrpScenarioActivityRepository bcmFrpScenarioActivityRepository,
            IBcmFrpRecordsFileRepository bcmFrpRecordsFileRepository,

            IBcmFrpExternalDependencyRepository bcmFrpExtDependencyRepository,
            IBcmFrpFunctionProcessRepository bcmFrpFunProcessRepository,
            IBcmFrpRecoveryTeamRepository bcmFrpRecovTeamRepository,
            IBcmFrpRelatedFunctionRepository bcmFrpRelatedFunRepository,
            IBcmFrpPreRequisiteChecklistRepository bcmFrpPreReqChecklistRepository,
                     IBcmFrpRecoverPlanRepository bcmFrpRecoverPlanRepository,
                     IBcmFrpInternalContactListRepository bcmFrpInternalContactListRepository,
                     IBcmFrpExternalContactListRepository bcmFrpExternalContactListRepository,
                     IBcmFrpFunctionsContactRepository bcmFrpFunctionsContactRepository,
                     IBcmFrpResourceRepository bcmFrpResourceRepository,

                     IUnitOfWork unitOfWork
            )
        {
            this.bcmFrpInternalDependencyRepository = bcmFrpInternalDependencyRepository;
            this.bcmFrpRecovLocatRepository = bcmFrpRecovLocatRepository;
            this.bcmFrpRegulatoryReportRepository = bcmFrpRegulatoryReportRepository;
            this.bcmFrpResRequiredRepository = bcmFrpResRequiredRepository;
            this.bcmFrpReqDocRepository = bcmFrpReqDocRepository;

            this.bcmFrpRecovScenarioRepository = bcmFrpRecovScenarioRepository;
            this.bcmFrpScenarioActivityRepository = bcmFrpScenarioActivityRepository;
            this.bcmFrpRecordsFileRepository = bcmFrpRecordsFileRepository;

            this.bcmFrpExtDependencyRepository = bcmFrpExtDependencyRepository;
            this.bcmFrpFunProcessRepository = bcmFrpFunProcessRepository;
            this.bcmFrpRecovTeamRepository = bcmFrpRecovTeamRepository;
            this.bcmFrpRelatedFunRepository = bcmFrpRelatedFunRepository;
            this.bcmFrpPreReqChecklistRepository = bcmFrpPreReqChecklistRepository;
            this.bcmFrpRecoverPlanRepository = bcmFrpRecoverPlanRepository;
            this.bcmFrpInternalContactListRepository = bcmFrpInternalContactListRepository;
            this.bcmFrpExternalContactListRepository = bcmFrpExternalContactListRepository;
            this.bcmFrpFunctionsContactRepository = bcmFrpFunctionsContactRepository;
            this.bcmFrpResourceRepository = bcmFrpResourceRepository;

            this.unitOfWork = unitOfWork;

        }

        public IBcmFrpInternalDependencyRepository BcmFrpInternalDependencyRepository => bcmFrpInternalDependencyRepository;
        public IBcmFrpRecoveryLocationRepository BcmFrpRecoveryLocationRepository => bcmFrpRecovLocatRepository;
        public IBcmFrpRegulatoryReportRepository BcmFrpRegulatoryReportRepository => bcmFrpRegulatoryReportRepository;
        public IBcmFrpResourcesRequiredRepository BcmFrpResourcesRequiredRepository => bcmFrpResRequiredRepository;
        public IBcmFrpReuqiredDocumentRepository BcmFrpReuqiredDocumentRepository => bcmFrpReqDocRepository;


        public IBcmFrpRecoveryScenarioRepository BcmFrpRecoveryScenarioRepository => bcmFrpRecovScenarioRepository;
        public IBcmFrpScenarioActivityRepository BcmFrpScenarioActivityRepository => bcmFrpScenarioActivityRepository;
        public IBcmFrpRecordsFileRepository BcmFrpRecordsFileRepository => bcmFrpRecordsFileRepository;

        public IBcmFrpExternalDependencyRepository BcmFrpExternalDependencyRepository => bcmFrpExtDependencyRepository;
        public IBcmFrpFunctionProcessRepository BcmFrpFunctionProcessRepository => bcmFrpFunProcessRepository;
        public IBcmFrpRecoveryTeamRepository BcmFrpRecoveryTeamRepository => bcmFrpRecovTeamRepository;
        public IBcmFrpRelatedFunctionRepository BcmFrpRelatedFunctionRepository => bcmFrpRelatedFunRepository;
        public IBcmFrpPreRequisiteChecklistRepository BcmFrpPreRequisiteChecklistRepository => bcmFrpPreReqChecklistRepository;
        public IBcmFrpRecoverPlanRepository BcmFrpRecoverPlanRepository => bcmFrpRecoverPlanRepository;
        public IBcmFrpExternalContactListRepository BcmFrpExternalContactListRepository => bcmFrpExternalContactListRepository;
        public IBcmFrpInternalContactListRepository BcmFrpInternalContactListRepository => bcmFrpInternalContactListRepository;
        public IBcmFrpFunctionsContactRepository BcmFrpFunctionsContactRepository => bcmFrpFunctionsContactRepository;
        public IBcmFrpResourceRepository BcmFrpResourceRepository => bcmFrpResourceRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;


    }
}
