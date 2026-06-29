using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Treatment")]
    public partial class BcmRiskTreatmentDto
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Targetdate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }

        public long? Progress { get; set; }

        public long? CurrentState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? NextReviewDate { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Budget { get; set; }

        [StringLength(50)]
        public string? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        public long? Approver { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskTreatmentEditDto
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Targetdate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }

        public long? Progress { get; set; }

        public long? CurrentState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? NextReviewDate { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Budget { get; set; }

        [StringLength(50)]
        public string? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        public long? Approver { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskTreatmentFilterDto
    {
        [Key]
        public long? Id { get; set; }

        public string? Name { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Targetdate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }

        public long? Progress { get; set; }

        public long? CurrentState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? NextReviewDate { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Budget { get; set; }

        [StringLength(50)]
        public string? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        public long? Approver { get; set; }

        public long? Risksid { get; set; }
    }

}
