using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.CM;


namespace Logix.Application.Services.BCM
{
    public class BCMChangeManagemntServiceManager : IBCMChangeManagemntServiceManager
    {
        private readonly IBcmCmRequestService _bcmCmRequestService;
        private readonly IBcmCmChangeRequestImpactAnalysisService _bcmCmChangeRequestImpactAnalysisService;
        private readonly IBcmCmAffectedDocumentService _bcmCmAffectedDocumentService;
        private readonly IBcmCmApprovalSateService _bcmCmApprovalSateService;
        private readonly IBcmCmRequiredActionPlanService _bcmCmRequiredActionPlanService;
        private readonly IBcmCmActionPlanDetailService _bcmCmActionPlanDetailService;
        private readonly IBcmCmChangeExecutionRecordService _bcmCmChangeExecutionRecordService;
        private readonly IBcmCmStagesRequestService _bcmCmStagesRequestService;
        private readonly IBcmCmApprovalService _bcmCmApprovalService;
        private readonly IBcmCmRequestResourceRequirementService _bcmCmRequestResourceRequirementService;
        private readonly IBcmCmSkillsRequiredService _bcmCmSkillsRequiredService;

        public BCMChangeManagemntServiceManager(IBcmCmRequestService bcmCmRequestService
            , IBcmCmChangeRequestImpactAnalysisService bcmCmChangeRequestImpactAnalysisService,
           IBcmCmAffectedDocumentService bcmCmAffectedDocumentService,
           IBcmCmApprovalSateService bcmCmApprovalSateService,
           IBcmCmRequiredActionPlanService bcmCmRequiredActionPlanService,
           IBcmCmActionPlanDetailService bcmCmActionPlanDetailService,
           IBcmCmChangeExecutionRecordService bcmCmChangeExecutionRecordService,
           IBcmCmStagesRequestService bcmCmStagesRequestService,
           IBcmCmApprovalService bcmCmApprovalService,
           IBcmCmRequestResourceRequirementService bcmCmRequestResourceRequirementService,
           IBcmCmSkillsRequiredService bcmCmSkillsRequiredService)
        {
            this._bcmCmRequestService = bcmCmRequestService;
            this._bcmCmChangeRequestImpactAnalysisService = bcmCmChangeRequestImpactAnalysisService;
            this._bcmCmAffectedDocumentService = bcmCmAffectedDocumentService;
            this._bcmCmApprovalSateService = bcmCmApprovalSateService;
            this._bcmCmRequiredActionPlanService = bcmCmRequiredActionPlanService;
            this._bcmCmActionPlanDetailService = bcmCmActionPlanDetailService;
            this._bcmCmChangeExecutionRecordService = bcmCmChangeExecutionRecordService;
            this._bcmCmStagesRequestService = bcmCmStagesRequestService;
            this._bcmCmApprovalService = bcmCmApprovalService;
            this._bcmCmRequestResourceRequirementService = bcmCmRequestResourceRequirementService;
           this._bcmCmSkillsRequiredService = bcmCmSkillsRequiredService;
        }

        public IBcmCmRequestService BcmCmRequestService => _bcmCmRequestService;

        public IBcmCmChangeRequestImpactAnalysisService BcmCmChangeRequestImpactAnalysisService => _bcmCmChangeRequestImpactAnalysisService;

        public IBcmCmAffectedDocumentService BcmCmAffectedDocumentService => _bcmCmAffectedDocumentService;

        public IBcmCmApprovalSateService BcmCmApprovalSateService => _bcmCmApprovalSateService;

        public IBcmCmRequiredActionPlanService BcmCmRequiredActionPlanService => _bcmCmRequiredActionPlanService;

        public IBcmCmActionPlanDetailService BcmCmActionPlanDetailService => _bcmCmActionPlanDetailService;

        public IBcmCmChangeExecutionRecordService BcmCmChangeExecutionRecordService => _bcmCmChangeExecutionRecordService;

        public IBcmCmStagesRequestService BcmCmStagesRequestService => _bcmCmStagesRequestService;

        public IBcmCmApprovalService BcmCmApprovalService => _bcmCmApprovalService;

        public IBcmCmRequestResourceRequirementService BcmCmRequestResourceRequirementService => _bcmCmRequestResourceRequirementService;

        public IBcmCmSkillsRequiredService BcmCmSkillsRequiredService => _bcmCmSkillsRequiredService;
    }
}
