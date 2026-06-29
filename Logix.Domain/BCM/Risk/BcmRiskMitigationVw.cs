using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskMitigationVw
    {
        public long Id { get; set; }

        public long? ControlId { get; set; }

        public string? ControlName { get; set; }

        public long? Effectiveness { get; set; }

        public long? ControlMethod { get; set; }

        public long? ControlRating { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? RisdualRisk { get; set; }

        public long? RivisedLikelihood { get; set; }

        public long? RivisedRisdualRiskimpact { get; set; }

        public long? RiskAcceptanceAction { get; set; }

        public string? AcceptanceName { get; set; }

        public long? RiskRevisedScore { get; set; }

        public string? RiskAcceptanceJustification { get; set; }

        public long? Risksid { get; set; }

        public bool? IsDeleted { get; set; }
        public string? status { get; set; }
    }

}
