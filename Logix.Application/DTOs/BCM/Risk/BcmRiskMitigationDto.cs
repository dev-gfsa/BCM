using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Mitigation")]
    public partial class BcmRiskMitigationDto
    {
        public long? Id { get; set; }

        public long? ControlId { get; set; }

        public long? ControlRating { get; set; }

        public decimal? RisdualRisk { get; set; }

        public long? RivisedLikelihood { get; set; }

        public long? RivisedRisdualRiskimpact { get; set; }

        public long? RiskAcceptanceAction { get; set; }

        public long? RiskRevisedScore { get; set; }

        public string? RiskAcceptanceJustification { get; set; }

        public long Risksid { get; set; }
        public bool? IsDeleted { get; set; }
        public string? status { get; set; }
    }

    public partial class BcmRiskMitigationEditDto
    {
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
        public string? status { get; set; }
    }
    public class BcmRiskMitigationStatusEditDto
    {
        public long Id { get; set; } // المعرف
        public string? status { get; set; } // الحقل المطلوب للتعديل
    }
    public partial class BcmRiskMitigationFilterDto
    {
        public long? Id { get; set; }

        public long? ControlId { get; set; }

        public long? ControlRating { get; set; }

        public decimal? RisdualRisk { get; set; }

        public long? RivisedLikelihood { get; set; }

        public long? RivisedRisdualRiskimpact { get; set; }

        public long? RiskAcceptanceAction { get; set; }

        public long? RiskRevisedScore { get; set; }

        public string? RiskAcceptanceJustification { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
