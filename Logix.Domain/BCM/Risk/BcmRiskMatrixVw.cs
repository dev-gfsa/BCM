using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskMatrixVw
    {
        public long? Risksid { get; set; }

        public long? LikelyhoodIntial { get; set; }

        public long? ImpactIntial { get; set; }

        public long? LikelyHoodAfter { get; set; }

        public long? ImpactAfter { get; set; }

        public string? RiskType { get; set; }

        public string? Context { get; set; }
    }
}
