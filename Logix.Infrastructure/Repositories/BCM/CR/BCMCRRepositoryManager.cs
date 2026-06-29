using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.CR;

namespace Logix.Infrastructure.Repositories.BCM.CR
{
    public class BCMCDIRepositoryManager : IBCMCRRepositoryManager //CR
    {
        private readonly IBcmCrThreatsClassRepository bcmBcmCrThreatsClassRepository;
        private readonly IBcmCrThreatsScenarioRepository bcmBcmCrThreatsScenarioRepository;
        private readonly IBcmCrThreatRepository bcmBcmCrThreatRepository;
        private readonly IBcmCrImpactsLookUpRepository bcmBcmCrImpactsLookUpRepository;
        private readonly IBcmCrLikelyHoodLookUpRepository bcmBcmCrLikelyHoodLookUpRepository;
        private readonly IBcmCrThreatsRiskAssessmentRepository bcmBcmCrThreatsRiskAssessmentRepository;
        private readonly IBcmCrThreatsPlanRepository bcmBcmCrThreatsPlanRepository;

        private readonly IBcmTeamTypeRepository bcmBcmTeamTypeRepository;

        private readonly IBcmCrCrisisResponsePlanRepository bcmBcmCrResPlanRepository;
        private readonly IBcmCrCrisesResponseTeamRepository bcmBcmResTeamRepository;
        private readonly IBcmTeamMemberRepository bcmBcmTeamMemberRepository;

        private readonly IBcmTeamMembersRoleRepository bcmBcmTeamMemRolRepository;
        private readonly IBcmTeamContactRepository bcmBcmTeamContactRepository;
        private readonly IBcmCrEmergencyContactRepository bcmBcmCrEmergencyContactRepository;
        private readonly IBcmCrResponseMeasureRepository bcmBcmCrResMeasureRepository;
        private readonly IBcmCrPlanRecomendedFirstAidRepository bcmBcmCrPlanRecomFAidRepository;
        private readonly IBcmCrPlanMapRepository bcmBcmCrPlanMapRepository;
        private readonly IBcmCrPlanAdditionDocSourceRepository bcmBcmCrPlanAddDocSourcRepository;




        private readonly IUnitOfWork unitOfWork;

        public BCMCDIRepositoryManager(
         IBcmCrThreatsClassRepository bcmBcmCrThreatsClassRepository,
            IBcmCrThreatsScenarioRepository bcmBcmCrThreatsScenarioRepository,
            IBcmCrThreatRepository bcmBcmCrThreatRepository,
            IBcmCrImpactsLookUpRepository bcmBcmCrImpactsLookUpRepository,
            IBcmCrLikelyHoodLookUpRepository bcmBcmCrLikelyHoodLookUpRepository,
            IBcmCrThreatsRiskAssessmentRepository bcmBcmCrThreatsRiskAssessmentRepository,
             IBcmCrThreatsPlanRepository bcmBcmCrThreatsPlanRepository,
             IBcmTeamTypeRepository bcmBcmTeamTypeRepository,
             IBcmCrCrisisResponsePlanRepository bcmBcmCrResPlanRepository,
             IBcmCrCrisesResponseTeamRepository bcmBcmResTeamRepository,

             IBcmTeamMemberRepository bcmBcmTeamMemberRepository,
             IBcmTeamMembersRoleRepository bcmBcmTeamMemRolRepository,
             IBcmTeamContactRepository bcmBcmTeamContactRepository,
             IBcmCrEmergencyContactRepository bcmBcmCrEmergencyContactRepository,
             IBcmCrResponseMeasureRepository bcmBcmCrResMeasureRepository,
             IBcmCrPlanRecomendedFirstAidRepository bcmBcmCrPlanRecomFAidRepository,
             IBcmCrPlanMapRepository bcmBcmCrPlanMapRepository,
             IBcmCrPlanAdditionDocSourceRepository bcmBcmCrPlanAddDocSourcRepository,


            IUnitOfWork unitOfWork)


        {
            this.bcmBcmCrThreatsClassRepository = bcmBcmCrThreatsClassRepository;
            this.bcmBcmCrThreatsScenarioRepository = bcmBcmCrThreatsScenarioRepository;
            this.bcmBcmCrThreatRepository = bcmBcmCrThreatRepository;
            this.bcmBcmCrImpactsLookUpRepository = bcmBcmCrImpactsLookUpRepository;
            this.bcmBcmCrLikelyHoodLookUpRepository = bcmBcmCrLikelyHoodLookUpRepository;
            this.bcmBcmCrThreatsRiskAssessmentRepository = bcmBcmCrThreatsRiskAssessmentRepository;
            this.bcmBcmCrThreatsPlanRepository = bcmBcmCrThreatsPlanRepository;
            this.bcmBcmTeamTypeRepository = bcmBcmTeamTypeRepository;
            this.bcmBcmCrResPlanRepository = bcmBcmCrResPlanRepository;
            this.bcmBcmResTeamRepository = bcmBcmResTeamRepository;
            this.bcmBcmTeamMemberRepository = bcmBcmTeamMemberRepository;
            this.bcmBcmTeamMemRolRepository = bcmBcmTeamMemRolRepository;
            this.bcmBcmTeamContactRepository = bcmBcmTeamContactRepository;
            this.bcmBcmCrEmergencyContactRepository = bcmBcmCrEmergencyContactRepository;
            this.bcmBcmCrResMeasureRepository = bcmBcmCrResMeasureRepository;
            this.bcmBcmCrPlanRecomFAidRepository = bcmBcmCrPlanRecomFAidRepository;
            this.bcmBcmCrPlanMapRepository = bcmBcmCrPlanMapRepository;
            this.bcmBcmCrPlanAddDocSourcRepository = bcmBcmCrPlanAddDocSourcRepository;



            this.unitOfWork = unitOfWork;
        }


        public IBcmCrThreatsClassRepository BcmCrThreatsClassRepository => bcmBcmCrThreatsClassRepository;
        public IBcmCrThreatsScenarioRepository BcmCrThreatsScenarioRepository => bcmBcmCrThreatsScenarioRepository;
        public IBcmCrThreatRepository BcmCrThreatRepository => bcmBcmCrThreatRepository;
        public IBcmCrImpactsLookUpRepository BcmCrImpactsLookUpRepository => bcmBcmCrImpactsLookUpRepository;
        public IBcmCrLikelyHoodLookUpRepository BcmCrLikelyHoodLookUpRepository => bcmBcmCrLikelyHoodLookUpRepository;
        public IBcmCrThreatsRiskAssessmentRepository BcmCrThreatsRiskAssessmentRepository => bcmBcmCrThreatsRiskAssessmentRepository;
        public IBcmCrThreatsPlanRepository BcmCrThreatsPlanRepository => bcmBcmCrThreatsPlanRepository;
        public IBcmTeamTypeRepository BcmTeamTypeRepository => bcmBcmTeamTypeRepository;
        public IBcmCrCrisisResponsePlanRepository BcmCrCrisisResponsePlanRepository => bcmBcmCrResPlanRepository;
        public IBcmCrCrisesResponseTeamRepository BcmCrCrisesResponseTeamRepository => bcmBcmResTeamRepository;

        public IBcmTeamMemberRepository BcmTeamMemberRepository => bcmBcmTeamMemberRepository;
        public IBcmTeamMembersRoleRepository BcmTeamMembersRoleRepository => bcmBcmTeamMemRolRepository;
        public IBcmTeamContactRepository BcmTeamContactRepository => bcmBcmTeamContactRepository;
        public IBcmCrEmergencyContactRepository BcmCrEmergencyContactRepository => bcmBcmCrEmergencyContactRepository;
        public IBcmCrResponseMeasureRepository BcmCrResponseMeasureRepository => bcmBcmCrResMeasureRepository;
        public IBcmCrPlanRecomendedFirstAidRepository BcmCrPlanRecomendedFirstAidRepository => bcmBcmCrPlanRecomFAidRepository;
        public IBcmCrPlanMapRepository BcmCrPlanMapRepository => bcmBcmCrPlanMapRepository;
        public IBcmCrPlanAdditionDocSourceRepository BcmCrPlanAdditionDocSourceRepository => bcmBcmCrPlanAddDocSourcRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;


    }
}
