using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risk_Assessment")]
    public partial class BcmRiskAssessment
    {
        [Key]
        public long Id { get; set; }

        public string? Impactdescription { get; set; }

        public string? RiskRootCause { get; set; }

        public string? RiskConsequence { get; set; }

        public decimal? RiskExposure { get; set; }

        public long? RiskLikelyhood { get; set; }

        public long? TotalImpact { get; set; }

        public long? RiskScore { get; set; }

        public long? Risksid { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
        public string? status { get; set; }
    }

}
