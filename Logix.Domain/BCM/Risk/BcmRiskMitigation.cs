using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risk_Mitigation")]
    public partial class BcmRiskMitigation
    {
        [Key]
        public long Id { get; set; }

        public long? ControlId { get; set; }

        public long? ControlRating { get; set; }

        public decimal? RisdualRisk { get; set; }

        public long? RivisedLikelihood { get; set; }

        public long? RivisedRisdualRiskimpact { get; set; }

        public long? RiskAcceptanceAction { get; set; }

        public long? RiskRevisedScore { get; set; }

        public string? RiskAcceptanceJustification { get; set; }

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
