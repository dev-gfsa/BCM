using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCA
{
    [Table("BCM_BCA_ImprovementActionPlanDetails")]
    public partial class BcmBcaImprovementActionPlanDetail
    {
        [Key]
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public string? ActionDescription { get; set; }
        [Column("RESPONSIBLE")]
        public long? Responsible { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PlanedStartDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PlanedEndDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualStartDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualEndDate { get; set; }
        [Column("STATUS")]
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public long? Status { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
