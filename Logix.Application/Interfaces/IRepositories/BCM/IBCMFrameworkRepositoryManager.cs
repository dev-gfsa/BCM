using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.Framework;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMFrameworkRepositoryManager //Framework
    {
        IBcmDepartmentRepository BcmDepartmentRepository { get; }
        IBcmDocumentRepository BcmDocumentRepository { get; }
        IBcmDocumentAuthorRepository BcmDocumentAuthorRepository { get; }
        IBcmDocumentApproverRepository BcmDocumentApproverRepository { get; }
        IBcmDocumentReviewerRepository BcmDocumentReviewerRepository { get; }
        IBcmPolicyRepository BcmPolicyRepository { get; }
        IBcmPolicyRequirementRepository BcmPolicyRequirementRepository { get; }
        IBcmPolicyObjectiveRepository BcmPolicyObjectiveRepository { get; }
        IBcmObjectiveMeasureRepository BcmObjectiveMeasureRepository { get; }
        IBcmObjectiveMeasureDepartmentRepository BcmObjectiveMeasureDepartmentRepository { get; }
        IBcmCommitteeRepository BcmCommitteeRepository { get; }
        IBcmCommitteeMeetingRepository BcmCommitteeMeetingRepository { get; }
        IBcmCommitteeMeetingAgendaRepository BcmCommitteeMeetingAgendaRepository { get; }
        IBcmCommitteeMeetingTopicRepository BcmCommitteeMeetingTopicRepository { get; }
        IBcmCommitteeMeetingResolutionRepository BcmCommitteeMeetingResolutionRepository { get; }
        IBcmCommitteeMemberRepository BcmCommitteeMemberRepository { get; }
        IBcmCommitteeMeetingMemberRepository BcmCommitteeMeetingMemberRepository { get; }
        IBcmCommitteeMeetingMinuteRepository BcmCommitteeMeetingMinuteRepository { get; }
        IBcmEmployeeRepository BcmEmployeeRepository { get; }
        IBcmEmployeeSkillRepository BcmEmployeeSkillRepository { get; }
        IBcmEmployeePositionRepository BcmEmployeePositionRepository { get; }
        IBcmReturnChecklistRepository BcmReturnChecklistRepository { get; }
        IBcmTeamRepository BcmTeamRepository { get; }
        IBcmTeamPositionRepository BcmTeamPositionRepository { get; }
        IBcmRecoveryProcedureMatrixRepository BcmRecoveryProcedureMatrixRepository { get; }
        IBcmRecoveryProcedureMatrixDetailRepository BcmRecoveryProcedureMatrixDetailRepository { get; }
        IBcmFunctionRepository BcmFunctionRepository { get; }
        IBcmFunctionDepartmentRepository BcmFunctionDepartmentRepository { get; }
        IBcmITServiceAppRepository BcmITServiceAppRepository { get; }
        IBcmITServiceAppDepartmentRepository BcmITServiceAppDepartmentRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
