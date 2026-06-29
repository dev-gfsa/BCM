using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.FRP;

namespace Logix.Application.Services.BCM
{
    public class BCMFRPServiceManager : IBCMFRPServiceManager
    {

        private readonly IBcmFrpInternalDependencyService bcmFrpInternalDependencyService;

        private readonly IBcmFrpRecoveryLocationService bcmFrpRecovLocatService;
        private readonly IBcmFrpRegulatoryReportService bcmFrpRegulatoryReportService;
        private readonly IBcmFrpResourcesRequiredService bcmFrpResReqService;
        private readonly IBcmFrpReuqiredDocumentService bcmFrpReqDocService;


        private readonly IBcmFrpRecoveryScenarioService bcmFrpRecoveryScenarioService;
        private readonly IBcmFrpScenarioActivityService bcmFrpScenarioActivityService;
        private readonly IBcmFrpRecordsFileService bcmFrpRecordsFileService;


        private readonly IBcmFrpExternalDependencyService bcmFrpExtDependencyService;
        private readonly IBcmFrpFunctionProcessService bcmFrpFunProcessService;
        private readonly IBcmFrpRecoveryTeamService bcmFrpRecovTeamService;
        private readonly IBcmFrpRelatedFunctionService bcmFrpRelatedFunService;
        private readonly IBcmFrpPreRequisiteChecklistService bcmFrpPreReqChecklistService;
        private readonly IBcmFrpRecoverPlanService bcmFrpRecoverPlanService;
        private readonly IBcmFrpInternalContactListService bcmFrpInternalContactListService;
        private readonly IBcmFrpExternalContactListService bcmFrpExternalContactListService;
        private readonly IBcmFrpFunctionsContactService bcmFrpFunctionsContactService;
        private readonly IBcmFrpResourceService bcmFrpResourceService;

        public BCMFRPServiceManager(

            IBcmFrpInternalDependencyService bcmFrpInternalDependencyService,
            IBcmFrpRecoveryLocationService bcmFrpRecovLocatService,
            IBcmFrpRegulatoryReportService bcmFrpRegulatoryReportService,
            IBcmFrpResourcesRequiredService bcmFrpResReqService,
            IBcmFrpReuqiredDocumentService bcmFrpReqDocService,

            IBcmFrpRecoveryScenarioService bcmFrpRecoveryScenarioService,
            IBcmFrpScenarioActivityService bcmFrpScenarioActivityService,
            IBcmFrpRecordsFileService bcmFrpRecordsFileService,

            IBcmFrpExternalDependencyService bcmFrpExtDependencyService,
            IBcmFrpFunctionProcessService bcmFrpFunProcessService,
            IBcmFrpRecoveryTeamService bcmFrpRecovTeamService,
            IBcmFrpRelatedFunctionService bcmFrpRelatedFunService,
            IBcmFrpPreRequisiteChecklistService bcmFrpPreReqChecklistService,
            IBcmFrpRecoverPlanService bcmFrpRecoverPlanService,
            IBcmFrpInternalContactListService bcmFrpInternalContactListService,
            IBcmFrpExternalContactListService bcmFrpExternalContactListService,
            IBcmFrpFunctionsContactService bcmFrpFunctionsContactService,
            IBcmFrpResourceService bcmFrpResourceService


            )
        {

            this.bcmFrpInternalDependencyService = bcmFrpInternalDependencyService;
            this.bcmFrpRecovLocatService = bcmFrpRecovLocatService;
            this.bcmFrpRegulatoryReportService = bcmFrpRegulatoryReportService;
            this.bcmFrpResReqService = bcmFrpResReqService;
            this.bcmFrpReqDocService = bcmFrpReqDocService;

            this.bcmFrpRecoveryScenarioService = bcmFrpRecoveryScenarioService;
            this.bcmFrpScenarioActivityService = bcmFrpScenarioActivityService;
            this.bcmFrpRecordsFileService = bcmFrpRecordsFileService;

            this.bcmFrpExtDependencyService = bcmFrpExtDependencyService;
            this.bcmFrpFunProcessService = bcmFrpFunProcessService;
            this.bcmFrpRecovTeamService = bcmFrpRecovTeamService;
            this.bcmFrpRelatedFunService = bcmFrpRelatedFunService;
            this.bcmFrpPreReqChecklistService = bcmFrpPreReqChecklistService;
            this.bcmFrpRecoverPlanService = bcmFrpRecoverPlanService;
            this.bcmFrpInternalContactListService = bcmFrpInternalContactListService;
            this.bcmFrpExternalContactListService = bcmFrpExternalContactListService;
            this.bcmFrpFunctionsContactService = bcmFrpFunctionsContactService;
            this.bcmFrpResourceService = bcmFrpResourceService;

        }

        public IBcmFrpInternalDependencyService BcmFrpInternalDependencyService => bcmFrpInternalDependencyService;
        public IBcmFrpRecoveryLocationService BcmFrpRecoveryLocationService => bcmFrpRecovLocatService;
        public IBcmFrpRegulatoryReportService BcmFrpRegulatoryReportService => bcmFrpRegulatoryReportService;
        public IBcmFrpResourcesRequiredService BcmFrpResourcesRequiredService => bcmFrpResReqService;
        public IBcmFrpReuqiredDocumentService BcmFrpReuqiredDocumentService => bcmFrpReqDocService;

        public IBcmFrpRecoveryScenarioService BcmFrpRecoveryScenarioService => bcmFrpRecoveryScenarioService;
        public IBcmFrpScenarioActivityService BcmFrpScenarioActivityService => bcmFrpScenarioActivityService;
        public IBcmFrpRecordsFileService BcmFrpRecordsFileService => bcmFrpRecordsFileService;

        public IBcmFrpExternalDependencyService BcmFrpExternalDependencyService => bcmFrpExtDependencyService;
        public IBcmFrpFunctionProcessService BcmFrpFunctionProcessService => bcmFrpFunProcessService;
        public IBcmFrpRecoveryTeamService BcmFrpRecoveryTeamService => bcmFrpRecovTeamService;
        public IBcmFrpRelatedFunctionService BcmFrpRelatedFunctionService => bcmFrpRelatedFunService;
        public IBcmFrpPreRequisiteChecklistService BcmFrpPreRequisiteChecklistService => bcmFrpPreReqChecklistService;
        public IBcmFrpRecoverPlanService BcmFrpRecoverPlanService => bcmFrpRecoverPlanService;
        public IBcmFrpInternalContactListService BcmFrpInternalContactListService => bcmFrpInternalContactListService;
        public IBcmFrpExternalContactListService BcmFrpExternalContactListService => bcmFrpExternalContactListService;
        public IBcmFrpFunctionsContactService BcmFrpFunctionsContactService => bcmFrpFunctionsContactService;
        public IBcmFrpResourceService BcmFrpResourceService => bcmFrpResourceService;

    }
}
