using Logix.Application.Interfaces.IServices.BCM.FRP;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMFRPServiceManager
    {

        IBcmFrpInternalDependencyService BcmFrpInternalDependencyService { get; }
        IBcmFrpRecoveryLocationService BcmFrpRecoveryLocationService { get; }
        IBcmFrpRegulatoryReportService BcmFrpRegulatoryReportService { get; }
        IBcmFrpResourcesRequiredService BcmFrpResourcesRequiredService { get; }
        IBcmFrpReuqiredDocumentService BcmFrpReuqiredDocumentService { get; }
        IBcmFrpRecoveryScenarioService BcmFrpRecoveryScenarioService { get; }
        IBcmFrpScenarioActivityService BcmFrpScenarioActivityService { get; }
        IBcmFrpRecordsFileService BcmFrpRecordsFileService { get; }

        IBcmFrpExternalDependencyService BcmFrpExternalDependencyService { get; }
        IBcmFrpFunctionProcessService BcmFrpFunctionProcessService { get; }
        IBcmFrpRecoveryTeamService BcmFrpRecoveryTeamService { get; }
        IBcmFrpRelatedFunctionService BcmFrpRelatedFunctionService { get; }
        IBcmFrpPreRequisiteChecklistService BcmFrpPreRequisiteChecklistService { get; }
        IBcmFrpRecoverPlanService BcmFrpRecoverPlanService { get; }
        IBcmFrpInternalContactListService BcmFrpInternalContactListService { get; }
        IBcmFrpExternalContactListService BcmFrpExternalContactListService { get; }
        IBcmFrpFunctionsContactService BcmFrpFunctionsContactService { get; }
        IBcmFrpResourceService BcmFrpResourceService { get; }


    }
}
