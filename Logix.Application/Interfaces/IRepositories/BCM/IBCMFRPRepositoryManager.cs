using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.FRP;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMFRPRepositoryManager
    {

        IBcmFrpInternalDependencyRepository BcmFrpInternalDependencyRepository { get; }
        IBcmFrpRecoveryLocationRepository BcmFrpRecoveryLocationRepository { get; }
        IBcmFrpRegulatoryReportRepository BcmFrpRegulatoryReportRepository { get; }
        IBcmFrpResourcesRequiredRepository BcmFrpResourcesRequiredRepository { get; }
        IBcmFrpReuqiredDocumentRepository BcmFrpReuqiredDocumentRepository { get; }

        IBcmFrpRecoveryScenarioRepository BcmFrpRecoveryScenarioRepository { get; }
        IBcmFrpScenarioActivityRepository BcmFrpScenarioActivityRepository { get; }
        IBcmFrpRecordsFileRepository BcmFrpRecordsFileRepository { get; }

        IBcmFrpExternalDependencyRepository BcmFrpExternalDependencyRepository { get; }
        IBcmFrpFunctionProcessRepository BcmFrpFunctionProcessRepository { get; }
        IBcmFrpRecoveryTeamRepository BcmFrpRecoveryTeamRepository { get; }
        IBcmFrpRelatedFunctionRepository BcmFrpRelatedFunctionRepository { get; }
        IBcmFrpPreRequisiteChecklistRepository BcmFrpPreRequisiteChecklistRepository { get; }
        IBcmFrpRecoverPlanRepository BcmFrpRecoverPlanRepository { get; }
        IBcmFrpInternalContactListRepository BcmFrpInternalContactListRepository { get; }
        IBcmFrpExternalContactListRepository BcmFrpExternalContactListRepository { get; }
        IBcmFrpFunctionsContactRepository BcmFrpFunctionsContactRepository { get; }
        IBcmFrpResourceRepository BcmFrpResourceRepository { get; }
        IUnitOfWork UnitOfWork { get; }

    }
}
