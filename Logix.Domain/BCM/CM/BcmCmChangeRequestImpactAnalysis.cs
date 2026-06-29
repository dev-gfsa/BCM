using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CM
{
    [Table("BCM_CM_ChangeRequestImpactAnalysis")]
    public partial class BcmCmChangeRequestImpactAnalysis
    {
        [Key]
        public long Id { get; set; }
        public long? RequestChangeType { get; set; }
        [StringLength(200)]
        public string? EstimatedTime { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal? EstimatedCost { get; set; }
        public string? Risks { get; set; }
        public string? ImpactIfNotImplemented { get; set; }
        public string? ResourceRequired { get; set; }
        public long? ApprovalState { get; set; }
        [StringLength(255)]
        public string? ApprovalStateJustification { get; set; }
        public long? ReviewedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public long? ChgRequestId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }

        public string? SkillRequirement { get; set; }
    }
}
