using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Assessment")]
    public partial class BcmRiskAssessmentDto
    {
        public long Id { get; set; }

        public string? Impactdescription { get; set; }

        public string? RiskRootCause { get; set; }

        public string? RiskConsequence { get; set; }

        public decimal? RiskExposure { get; set; }

        public long? RiskLikelyhood { get; set; }

        public long? TotalImpact { get; set; }

        public long? RiskScore { get; set; }

        public long Risksid { get; set; }
        public bool? IsDeleted { get; set; }
        public string? status { get; set; }
    }
    public partial class BcmRiskAssessmentEditDto
    {
        public long Id { get; set; }

        public string? Impactdescription { get; set; }

        public string? RiskRootCause { get; set; }

        public string? RiskConsequence { get; set; }

        public decimal? RiskExposure { get; set; }

        public long? RiskLikelyhood { get; set; }

        public long? TotalImpact { get; set; }

        public long? RiskScore { get; set; }

        public long? Risksid { get; set; }
        public string? status { get; set; }
    }
    public class BcmRiskAssessmentStatusEditDto
    {
        public long Id { get; set; } // المعرف
        public string? status { get; set; } // الحقل المطلوب للتعديل
    }
    public partial class BcmRiskAssessmentFilterDto
    {
        public long? Id { get; set; }

        public string? Impactdescription { get; set; }

        public string? RiskRootCause { get; set; }

        public string? RiskConsequence { get; set; }

        public decimal? RiskExposure { get; set; }

        public long? RiskLikelyhood { get; set; }

        public long? TotalImpact { get; set; }

        public long? RiskScore { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
