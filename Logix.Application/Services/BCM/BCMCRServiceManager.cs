using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;

namespace Logix.Application.Services.BCM
{
    public class BCMCRServiceManager : IBCMCRServiceManager  // CR
    {
        private readonly IBcmCrThreatsScenarioService bcmCrThreatsScenarioService;
        private readonly IBcmCrThreatsClassService bcmCrThreatsClassService;
        private readonly IBcmCrThreatService bcmCrThreatsService;
        private readonly IBcmCrImpactsLookUpService bcmCrImpactsLookUpService;
        private readonly IBcmCrLikelyHoodLookUpService bcmCrLikelyHoodLookUpService;
        private readonly IBcmCrThreatsRiskAssessmentService bcmCrThreatsRiskAssessmentService;
        private readonly IBcmCrThreatsPlanService bcmCrThreatsPlanService;
        private readonly IBcmTeamTypeService bcmTeamTypeService;
        private readonly IBcmCrCrisisResponsePlanService bcmCrResPlanService;
        private readonly IBcmCrCrisesResponseTeamService bcmCrResTeamService;

        private readonly IBcmTeamMemberService bcmTeamMemberService;
        private readonly IBcmTeamMembersRoleService bcmTeamMemRolService;
        private readonly IBcmTeamContactService bcmTeamContactService;
        private readonly IBcmCrEmergencyContactService bcmCrEmergencyContactService;
        private readonly IBcmCrResponseMeasureService bcmCrResMeasureService;
        private readonly IBcmCrPlanRecomendedFirstAidService bcmCrPlanRecAidService;
        private readonly IBcmCrPlanMapService bcmCrPlanMapService;
        private readonly IBcmCrPlanAdditionDocSourceService bcmCrPlanAddDocSourcService;


        private readonly IBcmCrThreatsVwService bcmCrThreatsVwService;


        public BCMCRServiceManager(
             IBcmCrThreatsScenarioService bcmCrThreatsScenarioService,
             IBcmCrThreatsClassService bcmCrThreatsClassService,
             IBcmCrThreatService bcmCrThreatsService,
             IBcmCrImpactsLookUpService bcmCrImpactsLookUpService,
             IBcmCrLikelyHoodLookUpService bcmCrLikelyHoodLookUpService,
             IBcmCrThreatsRiskAssessmentService bcmCrThreatsRiskAssessmentService,
             IBcmCrThreatsPlanService bcmCrThreatsPlanService,
             IBcmTeamTypeService bcmTeamTypeService,
             IBcmCrCrisisResponsePlanService bcmCrResPlanService,
             IBcmCrCrisesResponseTeamService bcmCrResTeamService,

             IBcmTeamMemberService bcmTeamMemberService,
             IBcmTeamMembersRoleService bcmTeamMemRolService,
             IBcmTeamContactService bcmTeamContactService,
             IBcmCrEmergencyContactService bcmCrEmergencyContactService,
             IBcmCrResponseMeasureService bcmCrResMeasureService,
             IBcmCrPlanRecomendedFirstAidService bcmCrPlanRecAidService,
             IBcmCrPlanMapService bcmCrPlanMapService,
             IBcmCrPlanAdditionDocSourceService bcmCrPlanAddDocSourcService,
             IBcmCrThreatsVwService bcmCrThreatsVwService
  )
        {
            this.bcmCrThreatsScenarioService = bcmCrThreatsScenarioService;
            this.bcmCrThreatsClassService = bcmCrThreatsClassService;
            this.bcmCrThreatsService = bcmCrThreatsService;
            this.bcmCrImpactsLookUpService = bcmCrImpactsLookUpService;
            this.bcmCrLikelyHoodLookUpService = bcmCrLikelyHoodLookUpService;
            this.bcmCrThreatsRiskAssessmentService = bcmCrThreatsRiskAssessmentService;
            this.bcmCrThreatsPlanService = bcmCrThreatsPlanService;
            this.bcmTeamTypeService = bcmTeamTypeService;
            this.bcmCrResPlanService = bcmCrResPlanService;
            this.bcmCrResTeamService = bcmCrResTeamService;


            this.bcmTeamMemberService = bcmTeamMemberService;
            this.bcmTeamMemRolService = bcmTeamMemRolService;
            this.bcmTeamContactService = bcmTeamContactService;
            this.bcmCrEmergencyContactService = bcmCrEmergencyContactService;
            this.bcmCrResMeasureService = bcmCrResMeasureService;
            this.bcmCrPlanRecAidService = bcmCrPlanRecAidService;
            this.bcmCrPlanMapService = bcmCrPlanMapService;
            this.bcmCrPlanAddDocSourcService = bcmCrPlanAddDocSourcService;
            this.bcmCrThreatsVwService = bcmCrThreatsVwService;

        }

        public IBcmCrThreatsScenarioService BcmCrThreatsScenarioService => bcmCrThreatsScenarioService;
        public IBcmCrThreatsClassService BcmCrThreatsClassService => bcmCrThreatsClassService;
        public IBcmCrThreatService BcmCrThreatService => bcmCrThreatsService;
        public IBcmCrImpactsLookUpService BcmCrImpactsLookUpService => bcmCrImpactsLookUpService;
        public IBcmCrLikelyHoodLookUpService BcmCrLikelyHoodLookUpService => bcmCrLikelyHoodLookUpService;
        public IBcmCrThreatsRiskAssessmentService BcmCrThreatsRiskAssessmentService => bcmCrThreatsRiskAssessmentService;
        public IBcmCrThreatsPlanService BcmCrThreatsPlanService => bcmCrThreatsPlanService;
        public IBcmTeamTypeService BcmTeamTypeService => bcmTeamTypeService;
        public IBcmCrCrisisResponsePlanService BcmCrCrisisResponsePlanService => bcmCrResPlanService;
        public IBcmCrCrisesResponseTeamService BcmCrCrisesResponseTeamService => bcmCrResTeamService;

        public IBcmTeamMemberService BcmTeamMemberService => bcmTeamMemberService;
        public IBcmTeamMembersRoleService BcmTeamMembersRoleService => bcmTeamMemRolService;
        public IBcmTeamContactService BcmTeamContactService => bcmTeamContactService;
        public IBcmCrEmergencyContactService BcmCrEmergencyContactService => bcmCrEmergencyContactService;
        public IBcmCrResponseMeasureService BcmCrResponseMeasureService => bcmCrResMeasureService;
        public IBcmCrPlanRecomendedFirstAidService BcmCrPlanRecomendedFirstAidService => bcmCrPlanRecAidService;
        public IBcmCrPlanMapService BcmCrPlanMapService => bcmCrPlanMapService;
        public IBcmCrPlanAdditionDocSourceService BcmCrPlanAdditionDocSourceService => bcmCrPlanAddDocSourcService;

        public IBcmCrThreatsVwService BcmCrThreatsVwService => bcmCrThreatsVwService;


    }
}