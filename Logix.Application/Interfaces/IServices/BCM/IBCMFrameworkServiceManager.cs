using Logix.Application.Interfaces.IServices.BCM.Framework;


namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMFrameworkServiceManager //Framework
    {
        IBcmDepartmentService BcmDepartmentService { get; }
        IBcmDocumentService BcmDocumentService { get; }
        IBcmDocumentAuthorService BcmDocumentAuthorService { get; }
        IBcmDocumentApproverService BcmDocumentApproverService { get; }
        IBcmDocumentReviewerService BcmDocumentReviewerService { get; }
        IBcmPolicyService BcmPolicyService { get; }
        IBcmPolicyRequirementService BcmPolicyRequirementService { get; }
        IBcmPolicyObjectiveService BcmPolicyObjectiveService { get; }
        IBcmObjectiveMeasureService BcmObjectiveMeasureService { get; }
        IBcmObjectiveMeasureDepartmentService BcmObjectiveMeasureDepartmentService { get; }
        IBcmCommitteeService BcmCommitteeService { get; }
        IBcmCommitteeMeetingService BcmCommitteeMeetingService { get; }
        IBcmCommitteeMeetingAgendaService BcmCommitteeMeetingAgendaService { get; }
        IBcmCommitteeMeetingTopicService BcmCommitteeMeetingTopicService { get; }
        IBcmCommitteeMeetingResolutionService BcmCommitteeMeetingResolutionService { get; }
        IBcmCommitteeMemberService BcmCommitteeMemberService { get; }
        IBcmCommitteeMeetingMemberService BcmCommitteeMeetingMemberService { get; }
        IBcmCommitteeMeetingMinuteService BcmCommitteeMeetingMinuteService { get; }
        IBcmEmployeeService BcmEmployeeService { get; }
        IBcmEmployeeSkillService BcmEmployeeSkillService { get; }
        IBcmEmployeePositionService BcmEmployeePositionService { get; }
        IBcmReturnChecklistService BcmReturnChecklistService { get; }
        IBcmTeamService BcmTeamService { get; }
        IBcmTeamPositionService BcmTeamPositionService { get; }
        IBcmRecoveryProcedureMatrixService BcmRecoveryProcedureMatrixService { get; }
        IBcmRecoveryProcedureMatrixDetailService BcmRecoveryProcedureMatrixDetailService { get; }
        IBcmFunctionService BcmFunctionService { get; }
        IBcmFunctionDepartmentService BcmFunctionDepartmentService { get; }
        IBcmITServiceAppService BcmITServiceAppService { get; }
        IBcmITServiceAppDepartmentService BcmITServiceAppDepartmentService { get; }

    }
}
