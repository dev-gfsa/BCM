using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risk_Matrix")]
    public partial class BcmRiskMatrix
    {
        [Key]
        public long Id { get; set; }

        public long? LikelyhoodIntial { get; set; }

        public long? ImpactIntial { get; set; }

        public long? LikelyHoodAfter { get; set; }

        public long? ImpactAfter { get; set; }

        public long? RiskType { get; set; }

        public string? Context { get; set; }

        public long RiskId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
