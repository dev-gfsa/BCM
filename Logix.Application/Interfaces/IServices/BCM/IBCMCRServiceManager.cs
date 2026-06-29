using Logix.Application.Interfaces.IServices.BCM.CR;

namespace Logix.Application.Interfaces.IServices.BCM
{

    public interface IBCMCRServiceManager
    {
        IBcmCrThreatsScenarioService BcmCrThreatsScenarioService { get; }
        IBcmCrThreatsClassService BcmCrThreatsClassService { get; }
        IBcmCrThreatService BcmCrThreatService { get; }
        IBcmCrImpactsLookUpService BcmCrImpactsLookUpService { get; }
        IBcmCrLikelyHoodLookUpService BcmCrLikelyHoodLookUpService { get; }
        IBcmCrThreatsRiskAssessmentService BcmCrThreatsRiskAssessmentService { get; }
        IBcmCrThreatsPlanService BcmCrThreatsPlanService { get; }
        IBcmTeamTypeService BcmTeamTypeService { get; }
        IBcmCrCrisisResponsePlanService BcmCrCrisisResponsePlanService { get; }
        IBcmCrCrisesResponseTeamService BcmCrCrisesResponseTeamService { get; }

        IBcmTeamMemberService BcmTeamMemberService { get; }
        IBcmTeamMembersRoleService BcmTeamMembersRoleService { get; }
        IBcmTeamContactService BcmTeamContactService { get; }
        IBcmCrEmergencyContactService BcmCrEmergencyContactService { get; }
        IBcmCrResponseMeasureService BcmCrResponseMeasureService { get; }
        IBcmCrPlanRecomendedFirstAidService BcmCrPlanRecomendedFirstAidService { get; }
        IBcmCrPlanMapService BcmCrPlanMapService { get; }
        IBcmCrPlanAdditionDocSourceService BcmCrPlanAdditionDocSourceService { get; }
        IBcmCrThreatsVwService BcmCrThreatsVwService { get; }

    }
}

