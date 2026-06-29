using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.Framework;

namespace Logix.Infrastructure.Repositories.BCM.Framework
{
    public class BCMFrameworkRepositoryManager : IBCMFrameworkRepositoryManager //Framework
    {
        private readonly IBcmDepartmentRepository bcmDepartmentRepository;
        private readonly IBcmDocumentRepository bcmDocumentRepository;
        private readonly IBcmDocumentAuthorRepository bcmDocumentAuthorRepository;
        private readonly IBcmDocumentApproverRepository bcmDocumentApproverRepository;
        private readonly IBcmDocumentReviewerRepository bcmDocumentReviewerRepository;
        private readonly IBcmPolicyRepository bcmPolicyRepository;
        private readonly IBcmPolicyRequirementRepository bcmPolicyRequirementRepository;
        private readonly IBcmPolicyObjectiveRepository bcmPolicyObjectiveRepository;
        private readonly IBcmObjectiveMeasureRepository bcmObjectiveMeasureRepository;
        private readonly IBcmObjectiveMeasureDepartmentRepository bcmObjectiveMeasureDepartmentRepository;
        private readonly IBcmCommitteeRepository bcmCommitteeRepository;
        private readonly IBcmCommitteeMeetingRepository bcmCommitteeMeetingRepository;
        private readonly IBcmCommitteeMeetingAgendaRepository bcmCommitteeMeetingAgendaRepository;
        private readonly IBcmCommitteeMeetingTopicRepository bcmCommitteeMeetingTopicRepository;
        private readonly IBcmCommitteeMeetingResolutionRepository bcmCommitteeMeetingResolutionRepository;
        private readonly IBcmCommitteeMemberRepository bcmCommitteeMemberRepository;
        private readonly IBcmCommitteeMeetingMemberRepository bcmCommitteeMeetingMemberRepository;
        private readonly IBcmCommitteeMeetingMinuteRepository bcmCommitteeMeetingMinuteRepository;
        private readonly IBcmEmployeeRepository bcmEmployeeRepository;
        private readonly IBcmEmployeeSkillRepository bcmEmployeeSkillRepository;
        private readonly IBcmEmployeePositionRepository bcmEmployeePositionRepository;
        private readonly IBcmReturnChecklistRepository bcmReturnChecklistRepository;
        private readonly IBcmTeamRepository bcmTeamRepository;
        private readonly IBcmTeamPositionRepository bcmTeamPositionRepository;
        private readonly IBcmRecoveryProcedureMatrixRepository bcmRecoveryProcedureMatrixRepository;
        private readonly IBcmRecoveryProcedureMatrixDetailRepository bcmRecoveryProcedureMatrixDetailRepository;
        private readonly IBcmFunctionRepository bcmFunctionRepository;
        private readonly IBcmFunctionDepartmentRepository bcmFunctionDepartmentRepository;
        private readonly IBcmITServiceAppRepository bcmITServiceAppRepository;
        private readonly IBcmITServiceAppDepartmentRepository bcmITServiceAppDepartmentRepository;
        private readonly IUnitOfWork unitOfWork;


        public BCMFrameworkRepositoryManager(
            IBcmDepartmentRepository bcmDepartmentRepository,
            IBcmDocumentRepository bcmDocumentRepository,
            IBcmDocumentAuthorRepository bcmDocumentAuthorRepository,
            IBcmDocumentApproverRepository bcmDocumentApproverRepository,
            IBcmDocumentReviewerRepository bcmDocumentReviewerRepository,
            IBcmPolicyRepository bcmPolicyRepository,
            IBcmPolicyRequirementRepository bcmPolicyRequirementRepository,
            IBcmPolicyObjectiveRepository bcmPolicyObjectiveRepository,
            IBcmObjectiveMeasureRepository bcmObjectiveMeasureRepository,
            IBcmObjectiveMeasureDepartmentRepository bcmObjectiveMeasureDepartmentRepository,
            IBcmCommitteeRepository bcmCommitteeRepository,
            IBcmCommitteeMeetingRepository bcmCommitteeMeetingRepository,
            IBcmCommitteeMeetingAgendaRepository bcmCommitteeMeetingAgendaRepository,
            IBcmCommitteeMeetingTopicRepository bcmCommitteeMeetingTopicRepository,
            IBcmCommitteeMeetingResolutionRepository bcmCommitteeMeetingResolutionRepository,
            IBcmCommitteeMemberRepository bcmCommitteeMemberRepository,
            IBcmCommitteeMeetingMemberRepository bcmCommitteeMeetingMemberRepository,
            IBcmCommitteeMeetingMinuteRepository bcmCommitteeMeetingMinuteRepository,
            IBcmEmployeeRepository bcmEmployeeRepository,
            IBcmEmployeeSkillRepository bcmEmployeeSkillRepository,
            IBcmEmployeePositionRepository bcmEmployeePositionRepository,
            IBcmReturnChecklistRepository bcmReturnChecklistRepository,
            IBcmTeamRepository bcmTeamRepository,
            IBcmTeamPositionRepository bcmTeamPositionRepository,
            IBcmRecoveryProcedureMatrixRepository bcmRecoveryProcedureMatrixRepository,
            IBcmRecoveryProcedureMatrixDetailRepository bcmRecoveryProcedureMatrixDetailRepository,
            IBcmFunctionRepository bcmFunctionRepository,
            IBcmFunctionDepartmentRepository bcmFunctionDepartmentRepository,
            IBcmITServiceAppRepository bcmITServiceAppRepository,
            IBcmITServiceAppDepartmentRepository bcmITServiceAppDepartmentRepository,
            IUnitOfWork unitOfWork
            )
        {
            this.bcmDepartmentRepository = bcmDepartmentRepository;
            this.bcmDocumentRepository = bcmDocumentRepository;
            this.bcmDocumentAuthorRepository = bcmDocumentAuthorRepository;
            this.bcmDocumentApproverRepository = bcmDocumentApproverRepository;
            this.bcmDocumentReviewerRepository = bcmDocumentReviewerRepository;
            this.bcmPolicyRepository = bcmPolicyRepository;
            this.bcmPolicyRequirementRepository = bcmPolicyRequirementRepository;
            this.bcmPolicyObjectiveRepository = bcmPolicyObjectiveRepository;
            this.bcmObjectiveMeasureRepository = bcmObjectiveMeasureRepository;
            this.bcmObjectiveMeasureDepartmentRepository = bcmObjectiveMeasureDepartmentRepository;
            this.bcmCommitteeRepository = bcmCommitteeRepository;
            this.bcmCommitteeMeetingRepository = bcmCommitteeMeetingRepository;
            this.bcmCommitteeMeetingAgendaRepository = bcmCommitteeMeetingAgendaRepository;
            this.bcmCommitteeMeetingTopicRepository = bcmCommitteeMeetingTopicRepository;
            this.bcmCommitteeMeetingResolutionRepository = bcmCommitteeMeetingResolutionRepository;
            this.bcmCommitteeMemberRepository = bcmCommitteeMemberRepository;
            this.bcmCommitteeMeetingMemberRepository = bcmCommitteeMeetingMemberRepository;
            this.bcmCommitteeMeetingMinuteRepository = bcmCommitteeMeetingMinuteRepository;
            this.bcmEmployeeRepository = bcmEmployeeRepository;
            this.bcmEmployeeSkillRepository = bcmEmployeeSkillRepository;
            this.bcmEmployeePositionRepository = bcmEmployeePositionRepository;
            this.bcmReturnChecklistRepository = bcmReturnChecklistRepository;
            this.bcmTeamRepository = bcmTeamRepository;
            this.bcmTeamPositionRepository = bcmTeamPositionRepository;
            this.bcmRecoveryProcedureMatrixRepository = bcmRecoveryProcedureMatrixRepository;
            this.bcmRecoveryProcedureMatrixDetailRepository = bcmRecoveryProcedureMatrixDetailRepository;
            this.bcmFunctionRepository = bcmFunctionRepository;
            this.bcmFunctionDepartmentRepository = bcmFunctionDepartmentRepository;
            this.bcmITServiceAppRepository = bcmITServiceAppRepository;
            this.bcmITServiceAppDepartmentRepository = bcmITServiceAppDepartmentRepository;
            this.unitOfWork = unitOfWork;
        }

        public IBcmDepartmentRepository BcmDepartmentRepository => bcmDepartmentRepository;
        public IBcmDocumentRepository BcmDocumentRepository => bcmDocumentRepository;
        public IBcmDocumentAuthorRepository BcmDocumentAuthorRepository => bcmDocumentAuthorRepository;
        public IBcmDocumentApproverRepository BcmDocumentApproverRepository => bcmDocumentApproverRepository;
        public IBcmDocumentReviewerRepository BcmDocumentReviewerRepository => bcmDocumentReviewerRepository;
        public IBcmPolicyRepository BcmPolicyRepository => bcmPolicyRepository;
        public IBcmPolicyRequirementRepository BcmPolicyRequirementRepository => bcmPolicyRequirementRepository;
        public IBcmPolicyObjectiveRepository BcmPolicyObjectiveRepository => bcmPolicyObjectiveRepository;
        public IBcmObjectiveMeasureRepository BcmObjectiveMeasureRepository => bcmObjectiveMeasureRepository;
        public IBcmObjectiveMeasureDepartmentRepository BcmObjectiveMeasureDepartmentRepository => bcmObjectiveMeasureDepartmentRepository;
        public IBcmCommitteeRepository BcmCommitteeRepository => bcmCommitteeRepository;
        public IBcmCommitteeMeetingRepository BcmCommitteeMeetingRepository => bcmCommitteeMeetingRepository;
        public IBcmCommitteeMeetingAgendaRepository BcmCommitteeMeetingAgendaRepository => bcmCommitteeMeetingAgendaRepository;
        public IBcmCommitteeMeetingTopicRepository BcmCommitteeMeetingTopicRepository => bcmCommitteeMeetingTopicRepository;
        public IBcmCommitteeMeetingResolutionRepository BcmCommitteeMeetingResolutionRepository => bcmCommitteeMeetingResolutionRepository;
        public IBcmCommitteeMemberRepository BcmCommitteeMemberRepository => bcmCommitteeMemberRepository;
        public IBcmCommitteeMeetingMemberRepository BcmCommitteeMeetingMemberRepository => bcmCommitteeMeetingMemberRepository;
        public IBcmCommitteeMeetingMinuteRepository BcmCommitteeMeetingMinuteRepository => bcmCommitteeMeetingMinuteRepository;
        public IBcmEmployeeRepository BcmEmployeeRepository => bcmEmployeeRepository;
        public IBcmEmployeeSkillRepository BcmEmployeeSkillRepository => bcmEmployeeSkillRepository;
        public IBcmEmployeePositionRepository BcmEmployeePositionRepository => bcmEmployeePositionRepository;
        public IBcmReturnChecklistRepository BcmReturnChecklistRepository => bcmReturnChecklistRepository;
        public IBcmTeamRepository BcmTeamRepository => bcmTeamRepository;
        public IBcmTeamPositionRepository BcmTeamPositionRepository => bcmTeamPositionRepository;
        public IBcmRecoveryProcedureMatrixRepository BcmRecoveryProcedureMatrixRepository => bcmRecoveryProcedureMatrixRepository;
        public IBcmRecoveryProcedureMatrixDetailRepository BcmRecoveryProcedureMatrixDetailRepository => bcmRecoveryProcedureMatrixDetailRepository;
        public IBcmFunctionRepository BcmFunctionRepository => bcmFunctionRepository;
        public IBcmFunctionDepartmentRepository BcmFunctionDepartmentRepository => bcmFunctionDepartmentRepository;
        public IBcmITServiceAppRepository BcmITServiceAppRepository => bcmITServiceAppRepository;
        public IBcmITServiceAppDepartmentRepository BcmITServiceAppDepartmentRepository => bcmITServiceAppDepartmentRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

    }
}
