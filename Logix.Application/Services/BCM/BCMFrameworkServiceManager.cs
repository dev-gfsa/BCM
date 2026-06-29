using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.Framework;

namespace Logix.Application.Services.BCM
{
    public class BCMFrameworkServiceManager : IBCMFrameworkServiceManager //Framework
    {
        private readonly IBcmDepartmentService bcmDepartmentService;
        private readonly IBcmDocumentService bcmDocumentService;
        private readonly IBcmDocumentAuthorService bcmDocumentAuthorService;
        private readonly IBcmDocumentApproverService bcmDocumentApproverService;
        private readonly IBcmDocumentReviewerService bcmDocumentReviewerService;
        private readonly IBcmPolicyService bcmPolicyService;
        private readonly IBcmPolicyRequirementService bcmPolicyRequirementService;
        private readonly IBcmPolicyObjectiveService bcmPolicyObjectiveService;
        private readonly IBcmObjectiveMeasureService bcmObjectiveMeasureService;
        private readonly IBcmObjectiveMeasureDepartmentService bcmObjectiveMeasureDepartmentService;
        private readonly IBcmCommitteeService bcmCommitteeService;
        private readonly IBcmCommitteeMeetingService bcmCommitteeMeetingService;
        private readonly IBcmCommitteeMeetingAgendaService bcmCommitteeMeetingAgendaService;
        private readonly IBcmCommitteeMeetingTopicService bcmCommitteeMeetingTopicService;
        private readonly IBcmCommitteeMeetingResolutionService bcmCommitteeMeetingResolutionService;
        private readonly IBcmCommitteeMemberService bcmCommitteeMemberService;
        private readonly IBcmCommitteeMeetingMemberService bcmCommitteeMeetingMemberService;
        private readonly IBcmCommitteeMeetingMinuteService bcmCommitteeMeetingMinuteService;
        private readonly IBcmEmployeeService bcmEmployeeService;
        private readonly IBcmEmployeeSkillService bcmEmployeeSkillService;
        private readonly IBcmEmployeePositionService bcmEmployeePositionService;
        private readonly IBcmReturnChecklistService bcmReturnChecklistService;
        private readonly IBcmTeamService bcmTeamService;
        private readonly IBcmTeamPositionService bcmTeamPositionService;
        private readonly IBcmRecoveryProcedureMatrixService bcmRecoveryProcedureMatrixService;
        private readonly IBcmRecoveryProcedureMatrixDetailService bcmRecoveryProcedureMatrixDetailService;
        private readonly IBcmFunctionService bcmFunctionService;
        private readonly IBcmFunctionDepartmentService bcmFunctionDepartmentService;
        private readonly IBcmITServiceAppService bcmITServiceAppService;
        private readonly IBcmITServiceAppDepartmentService bcmITServiceAppDepartmentService;

        public BCMFrameworkServiceManager(
            IBcmDepartmentService bcmDepartmentService,
            IBcmDocumentService bcmDocumentService,
            IBcmDocumentAuthorService bcmDocumentAuthorService,
            IBcmDocumentApproverService bcmDocumentApproverService,
            IBcmDocumentReviewerService bcmDocumentReviewerService,
            IBcmPolicyRequirementService bcmPolicyRequirementService,
            IBcmPolicyObjectiveService bcmPolicyObjectiveService,
            IBcmObjectiveMeasureService bcmObjectiveMeasureService,
            IBcmObjectiveMeasureDepartmentService bcmObjectiveMeasureDepartmentService,
            IBcmCommitteeService bcmCommitteeService,
            IBcmCommitteeMeetingService bcmCommitteeMeetingService,
            IBcmCommitteeMeetingAgendaService bcmCommitteeMeetingAgendaService,
            IBcmCommitteeMeetingTopicService bcmCommitteeMeetingTopicService,
            IBcmCommitteeMeetingResolutionService bcmCommitteeMeetingResolutionService,
            IBcmCommitteeMemberService bcmCommitteeMemberService,
            IBcmCommitteeMeetingMemberService bcmCommitteeMeetingMemberService,
            IBcmCommitteeMeetingMinuteService bcmCommitteeMeetingMinuteService,
            IBcmEmployeeService bcmEmployeeService,
            IBcmEmployeeSkillService bcmEmployeeSkillService,
            IBcmEmployeePositionService bcmEmployeePositionService,
            IBcmReturnChecklistService bcmReturnChecklistService,
            IBcmTeamService bcmTeamService,
            IBcmTeamPositionService bcmTeamPositionService,
            IBcmRecoveryProcedureMatrixService bcmRecoveryProcedureMatrixService,
            IBcmRecoveryProcedureMatrixDetailService bcmRecoveryProcedureMatrixDetailService,
            IBcmFunctionService bcmFunctionService,
            IBcmFunctionDepartmentService bcmFunctionDepartmentService,
            IBcmITServiceAppService bcmITServiceAppService,
            IBcmITServiceAppDepartmentService bcmITServiceAppDepartmentService,
            IBcmPolicyService bcmPolicyService
            )
        {
            this.bcmDepartmentService = bcmDepartmentService;
            this.bcmDocumentService = bcmDocumentService;
            this.bcmDocumentAuthorService = bcmDocumentAuthorService;
            this.bcmDocumentApproverService = bcmDocumentApproverService;
            this.bcmDocumentReviewerService = bcmDocumentReviewerService;
            this.bcmPolicyService = bcmPolicyService;
            this.bcmPolicyRequirementService = bcmPolicyRequirementService;
            this.bcmPolicyObjectiveService = bcmPolicyObjectiveService;
            this.bcmObjectiveMeasureService = bcmObjectiveMeasureService;
            this.bcmObjectiveMeasureDepartmentService = bcmObjectiveMeasureDepartmentService;
            this.bcmCommitteeService = bcmCommitteeService;
            this.bcmCommitteeMeetingService = bcmCommitteeMeetingService;
            this.bcmCommitteeMeetingAgendaService = bcmCommitteeMeetingAgendaService;
            this.bcmCommitteeMeetingTopicService = bcmCommitteeMeetingTopicService;
            this.bcmCommitteeMeetingResolutionService = bcmCommitteeMeetingResolutionService;
            this.bcmCommitteeMemberService = bcmCommitteeMemberService;
            this.bcmCommitteeMeetingMemberService = bcmCommitteeMeetingMemberService;
            this.bcmCommitteeMeetingMinuteService = bcmCommitteeMeetingMinuteService;
            this.bcmEmployeeService = bcmEmployeeService;
            this.bcmEmployeeSkillService = bcmEmployeeSkillService;
            this.bcmEmployeePositionService = bcmEmployeePositionService;
            this.bcmReturnChecklistService = bcmReturnChecklistService;
            this.bcmTeamService = bcmTeamService;
            this.bcmTeamPositionService = bcmTeamPositionService;
            this.bcmRecoveryProcedureMatrixService = bcmRecoveryProcedureMatrixService;
            this.bcmRecoveryProcedureMatrixDetailService = bcmRecoveryProcedureMatrixDetailService;
            this.bcmFunctionService = bcmFunctionService;
            this.bcmFunctionDepartmentService = bcmFunctionDepartmentService;
            this.bcmITServiceAppService = bcmITServiceAppService;
            this.bcmITServiceAppDepartmentService = bcmITServiceAppDepartmentService;
        }
        public IBcmDepartmentService BcmDepartmentService => bcmDepartmentService;
        public IBcmDocumentService BcmDocumentService => bcmDocumentService;
        public IBcmDocumentAuthorService BcmDocumentAuthorService => bcmDocumentAuthorService;
        public IBcmDocumentApproverService BcmDocumentApproverService => bcmDocumentApproverService;
        public IBcmDocumentReviewerService BcmDocumentReviewerService => bcmDocumentReviewerService;
        public IBcmPolicyService BcmPolicyService => bcmPolicyService;
        public IBcmPolicyRequirementService BcmPolicyRequirementService => bcmPolicyRequirementService;
        public IBcmPolicyObjectiveService BcmPolicyObjectiveService => bcmPolicyObjectiveService;
        public IBcmObjectiveMeasureService BcmObjectiveMeasureService => bcmObjectiveMeasureService;
        public IBcmObjectiveMeasureDepartmentService BcmObjectiveMeasureDepartmentService => bcmObjectiveMeasureDepartmentService;
        public IBcmCommitteeService BcmCommitteeService => bcmCommitteeService;
        public IBcmCommitteeMeetingService BcmCommitteeMeetingService => bcmCommitteeMeetingService;
        public IBcmCommitteeMeetingAgendaService BcmCommitteeMeetingAgendaService => bcmCommitteeMeetingAgendaService;
        public IBcmCommitteeMeetingTopicService BcmCommitteeMeetingTopicService => bcmCommitteeMeetingTopicService;
        public IBcmCommitteeMeetingResolutionService BcmCommitteeMeetingResolutionService => bcmCommitteeMeetingResolutionService;
        public IBcmCommitteeMemberService BcmCommitteeMemberService => bcmCommitteeMemberService;
        public IBcmCommitteeMeetingMemberService BcmCommitteeMeetingMemberService => bcmCommitteeMeetingMemberService;
        public IBcmCommitteeMeetingMinuteService BcmCommitteeMeetingMinuteService => bcmCommitteeMeetingMinuteService;
        public IBcmEmployeeService BcmEmployeeService => bcmEmployeeService;
        public IBcmEmployeeSkillService BcmEmployeeSkillService => bcmEmployeeSkillService;
        public IBcmEmployeePositionService BcmEmployeePositionService => bcmEmployeePositionService;
        public IBcmReturnChecklistService BcmReturnChecklistService => bcmReturnChecklistService;
        public IBcmTeamService BcmTeamService => bcmTeamService;
        public IBcmTeamPositionService BcmTeamPositionService => bcmTeamPositionService;
        public IBcmRecoveryProcedureMatrixService BcmRecoveryProcedureMatrixService => bcmRecoveryProcedureMatrixService;
        public IBcmRecoveryProcedureMatrixDetailService BcmRecoveryProcedureMatrixDetailService => bcmRecoveryProcedureMatrixDetailService;
        public IBcmFunctionService BcmFunctionService => bcmFunctionService;
        public IBcmFunctionDepartmentService BcmFunctionDepartmentService => bcmFunctionDepartmentService;
        public IBcmITServiceAppService BcmITServiceAppService => bcmITServiceAppService;
        public IBcmITServiceAppDepartmentService BcmITServiceAppDepartmentService => bcmITServiceAppDepartmentService;
    }
}
