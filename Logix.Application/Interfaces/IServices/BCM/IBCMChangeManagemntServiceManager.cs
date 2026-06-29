using Logix.Application.Interfaces.IServices.BCM.CM;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMChangeManagemntServiceManager
    {
        IBcmCmRequestService BcmCmRequestService { get; }

        IBcmCmChangeRequestImpactAnalysisService BcmCmChangeRequestImpactAnalysisService { get; }

        IBcmCmAffectedDocumentService BcmCmAffectedDocumentService { get; }


        IBcmCmApprovalSateService BcmCmApprovalSateService { get; }

        IBcmCmRequiredActionPlanService BcmCmRequiredActionPlanService { get; }
        IBcmCmActionPlanDetailService BcmCmActionPlanDetailService { get; }

        IBcmCmChangeExecutionRecordService BcmCmChangeExecutionRecordService { get; }

        IBcmCmStagesRequestService BcmCmStagesRequestService { get; }
        IBcmCmRequestResourceRequirementService BcmCmRequestResourceRequirementService { get; }
        IBcmCmApprovalService BcmCmApprovalService { get; }

        IBcmCmSkillsRequiredService     BcmCmSkillsRequiredService { get; }

    }
}
