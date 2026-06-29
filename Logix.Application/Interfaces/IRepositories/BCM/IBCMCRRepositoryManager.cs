using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.CR;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMCRRepositoryManager
    {

        IBcmCrThreatsScenarioRepository BcmCrThreatsScenarioRepository { get; }
        IBcmCrThreatsClassRepository BcmCrThreatsClassRepository { get; }
        IBcmCrThreatRepository BcmCrThreatRepository { get; }
        IBcmCrImpactsLookUpRepository BcmCrImpactsLookUpRepository { get; }
        IBcmCrLikelyHoodLookUpRepository BcmCrLikelyHoodLookUpRepository { get; }
        IBcmCrThreatsRiskAssessmentRepository BcmCrThreatsRiskAssessmentRepository { get; }
        IBcmCrThreatsPlanRepository BcmCrThreatsPlanRepository { get; }
        IBcmCrCrisisResponsePlanRepository BcmCrCrisisResponsePlanRepository { get; }

        IBcmCrCrisesResponseTeamRepository BcmCrCrisesResponseTeamRepository { get; }

        IBcmTeamTypeRepository BcmTeamTypeRepository { get; }
        IBcmTeamMemberRepository BcmTeamMemberRepository { get; }
        IBcmTeamMembersRoleRepository BcmTeamMembersRoleRepository { get; }
        IBcmTeamContactRepository BcmTeamContactRepository { get; }
        IBcmCrEmergencyContactRepository BcmCrEmergencyContactRepository { get; }
        IBcmCrResponseMeasureRepository BcmCrResponseMeasureRepository { get; }
        IBcmCrPlanRecomendedFirstAidRepository BcmCrPlanRecomendedFirstAidRepository { get; }
        IBcmCrPlanMapRepository BcmCrPlanMapRepository { get; }
        IBcmCrPlanAdditionDocSourceRepository BcmCrPlanAdditionDocSourceRepository { get; }
        IUnitOfWork UnitOfWork { get; }

    }
}
