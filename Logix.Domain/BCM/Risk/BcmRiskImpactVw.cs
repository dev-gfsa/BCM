using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskImpactVw
    {
        public long Id { get; set; }

        public long? RiskImpactsCategoryId { get; set; }

        public string? CatName { get; set; }

        public long? ImpactratingId { get; set; }

        public string? ScoreName { get; set; }

        public long? Risksid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
