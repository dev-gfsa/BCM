using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCReport.Reports.Risk.ViewModels
{
    public class RiskManagementVM
    {
        public BcmRisksVw Risk { get; set; }
        public List<BcmRiskAssessmentDto> RiskAssessment { get; set; }
        public List<BcmRiskMitigationVw> RiskMitigation { get; set; }
        public List<BcmRiskRelatedProcessVw> RiskRelatedProcess { get; set; }
        public List<BcmRiskRelatedPolicyVw> RiskRelatedPolicy { get; set; }
        public List<BcmRiskRelatedDocumentsVw> RiskRelatedDocument { get; set; }
        public List<BcmRiskDepartmentOwnerVw> RiskDepartment { get; set; }
        public List<BcmRiskTreatmentVw> RiskTreatment { get; set; }
        public List<BcmRiskTreatmentSupportingDocDto> TreatmentSupportingDoc { get; set; }
        public List<BcmRiskTreatmentFollowUpDto> TreatmentFollowDoc { get; set; }
        public List<BcmRiskRatingDto> riskRating { get; set; }
    }
}