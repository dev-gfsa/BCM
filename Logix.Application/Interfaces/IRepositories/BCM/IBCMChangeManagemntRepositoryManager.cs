using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.CM;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMChangeManagemntRepositoryManager
    {
        IBcmCmRequestRepository BcmCmRequestRepository { get; }

        IBcmCmChangeRequestImpactAnalysisRepository BcmCmChangeRequestImpactAnalysisRepository { get; }
        IBcmCmAffectedDocumentRepository BcmCmAffectedDocumentRepository { get; }
        IBcmCmApprovalSateRepository BcmCmApprovalSateRepository { get; }
        IBcmCmRequiredActionPlanRepository BcmCmRequiredActionPlanRepository { get; }
        IBcmCmActionPlanDetailRepository BcmCmActionPlanDetailRepository { get; }

        IBcmCmChangeExecutionRecordRepository BcmCmChangeExecutionRecordRepository { get; }
        IBcmCmStagesRequestRepository BcmCmStagesRequestRepository { get; }

        IBcmCmApprovalRepository BcmCmApprovalRepository { get; }
        IBcmCmRequestResourceRequirementRepository BcmCmRequestResourceRequirementRepository { get; }

        IBcmCmSkillsRequiredRepository BcmCmSkillsRequiredRepository { get; }


        IUnitOfWork UnitOfWork { get; }
    }
}
