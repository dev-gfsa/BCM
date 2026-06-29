using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.BCA;
using Logix.Domain.BCM.Crises;

namespace MVCReport.Reports.CMP.ViewModels
{
    public class CrisesEventVW
    {
       
        public BcmCmpCriseEventVw? CriseEvent {  get; set; }
        public List< BcmCmpCrisesEventTeamVw?> CrisesEventTeam { get; set; }

        public List< BcmCmpCrisisManagementPlanVw> CrisisManagementPlans { get; set; }

        public List<BcmCmpImpcatedApplicationsVw> ImpcatedApplications {  get; set; }

        public List<BcmCmpImpcatedEmpByEventVw> ImpcatedEmpByEvents { get; set; }

        public List<BcmCmpImpcatedProcessesByEventVw> ImpcatedProcessesByEventVws { get; set; }

        public List<DamageAssessment> damageAssessments { get; set; }

        public List< BcmCmpImpcatedLocationsByEventVw> ImpcatedLocationsByEvents { get; set; }

        public List<BcmCmpImpcatedVendorsByEventVw> ImpcatedVendorsByEventVws { get; set; }

        public List<BcmCmpCrisesImproveRecomendationDto?> CrisesImproveRecomendationDtos { get; set; }

        public List<BcmCmpQualitativeAssessmentCheckListDto> QualitativeAssessmentCheckList {  get; set; }

        public List<BcmBcaImprovementActionPlanVw?> bcmBcaImprovementActionPlans { get; set; }


    }
}
