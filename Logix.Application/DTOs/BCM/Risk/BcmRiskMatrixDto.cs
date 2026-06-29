using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Matrix")]
    public partial class BcmRiskMatrixDto
    {
        public long Id { get; set; }

        public long? LikelyhoodIntial { get; set; }

        public long? ImpactIntial { get; set; }

        public long? LikelyHoodAfter { get; set; }

        public long? ImpactAfter { get; set; }

        public long? RiskType { get; set; }

        public string? Context { get; set; }

        public long RiskId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskMatrixEditDto
    {
        public long Id { get; set; }

        public long? LikelyhoodIntial { get; set; }

        public long? ImpactIntial { get; set; }

        public long? LikelyHoodAfter { get; set; }

        public long? ImpactAfter { get; set; }

        public long? RiskType { get; set; }

        public string? Context { get; set; }

        public long? RiskId { get; set; }
    }
    public partial class BcmRiskMatrixFilterDto
    {
        public long Id { get; set; }

        public long? LikelyhoodIntial { get; set; }

        public long? ImpactIntial { get; set; }

        public long? LikelyHoodAfter { get; set; }

        public long? ImpactAfter { get; set; }

        public long? RiskType { get; set; }

        public string? Context { get; set; }

        public long? RiskId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
