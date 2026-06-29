using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.CM;

namespace Logix.Infrastructure.Repositories.BCM.CM
{
    public class BCMChangeManagemntRepositoryManager : IBCMChangeManagemntRepositoryManager
    {
        private readonly IBcmCmRequestRepository _bcmCmRequestRepository;
        private readonly IBcmCmChangeRequestImpactAnalysisRepository _bcmCmChangeRequestImpactAnalysisRepository;
        private readonly IBcmCmAffectedDocumentRepository _bcmCmAffectedDocumentRepository;
        private readonly IBcmCmApprovalSateRepository _bcmCmApprovalSateRepository;
        private readonly IBcmCmRequiredActionPlanRepository bcmCmRequiredActionPlanRepository;
        private readonly IBcmCmActionPlanDetailRepository _bcmCmActionPlanDetailRepository;
        private readonly IBcmCmChangeExecutionRecordRepository _bcmCmChangeExecutionRecordRepository;
        private readonly IBcmCmStagesRequestRepository _bcmCmStagesRequestRepository;
        private readonly IBcmCmApprovalRepository _bcmCmApprovalRepository;
        private readonly IBcmCmRequestResourceRequirementRepository bcmCmRequestResourceRequirementRepository;
        private readonly IBcmCmSkillsRequiredRepository _bcmCmSkillsRequiredRepository;
        private IUnitOfWork _unitOfWork;

        public BCMChangeManagemntRepositoryManager(IBcmCmRequestRepository bcmCmRequestRepository,
            IBcmCmChangeRequestImpactAnalysisRepository bcmCmChangeRequestImpactAnalysisRepository,
            IBcmCmAffectedDocumentRepository bcmCmAffectedDocumentRepository,
            IBcmCmApprovalSateRepository bcmCmApprovalSateRepository,
            IBcmCmRequiredActionPlanRepository _bcmCmRequiredActionPlanRepository,
            IBcmCmActionPlanDetailRepository bcmCmActionPlanDetailRepository,
            IBcmCmChangeExecutionRecordRepository bcmCmChangeExecutionRecordRepository,
            IBcmCmStagesRequestRepository bcmCmStagesRequestRepository,
            IBcmCmApprovalRepository bcmCmApprovalRepository,
            IBcmCmRequestResourceRequirementRepository bcmCmRequestResourceRequirementRepository,
            IBcmCmSkillsRequiredRepository bcmCmSkillsRequiredRepository,
            IUnitOfWork unitOfWork)
        {
            this._bcmCmRequestRepository = bcmCmRequestRepository;
            this._bcmCmChangeRequestImpactAnalysisRepository = bcmCmChangeRequestImpactAnalysisRepository;
            this._bcmCmAffectedDocumentRepository = bcmCmAffectedDocumentRepository;
            this._bcmCmApprovalSateRepository = bcmCmApprovalSateRepository;
            this.bcmCmRequiredActionPlanRepository = _bcmCmRequiredActionPlanRepository;
            this._bcmCmActionPlanDetailRepository = bcmCmActionPlanDetailRepository;
            this._bcmCmChangeExecutionRecordRepository = bcmCmChangeExecutionRecordRepository;
            this._bcmCmStagesRequestRepository = bcmCmStagesRequestRepository;
            this._bcmCmApprovalRepository = bcmCmApprovalRepository;
            this.bcmCmRequestResourceRequirementRepository = bcmCmRequestResourceRequirementRepository;
            this._bcmCmSkillsRequiredRepository = bcmCmSkillsRequiredRepository;
            this._unitOfWork = unitOfWork;
        }
        public IBcmCmRequestRepository BcmCmRequestRepository => _bcmCmRequestRepository;

        public IUnitOfWork UnitOfWork => _unitOfWork;

        public IBcmCmChangeRequestImpactAnalysisRepository BcmCmChangeRequestImpactAnalysisRepository => _bcmCmChangeRequestImpactAnalysisRepository;

        public IBcmCmAffectedDocumentRepository BcmCmAffectedDocumentRepository => _bcmCmAffectedDocumentRepository;

        public IBcmCmApprovalSateRepository BcmCmApprovalSateRepository => _bcmCmApprovalSateRepository;

        public IBcmCmRequiredActionPlanRepository BcmCmRequiredActionPlanRepository => bcmCmRequiredActionPlanRepository;

        public IBcmCmActionPlanDetailRepository BcmCmActionPlanDetailRepository => _bcmCmActionPlanDetailRepository;

        public IBcmCmChangeExecutionRecordRepository BcmCmChangeExecutionRecordRepository => _bcmCmChangeExecutionRecordRepository;

        public IBcmCmStagesRequestRepository BcmCmStagesRequestRepository => _bcmCmStagesRequestRepository;

        public IBcmCmApprovalRepository BcmCmApprovalRepository => _bcmCmApprovalRepository;

        public IBcmCmRequestResourceRequirementRepository BcmCmRequestResourceRequirementRepository => bcmCmRequestResourceRequirementRepository;

        public IBcmCmSkillsRequiredRepository BcmCmSkillsRequiredRepository => _bcmCmSkillsRequiredRepository;
    }
}
