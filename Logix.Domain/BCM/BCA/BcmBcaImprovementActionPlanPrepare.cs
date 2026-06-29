using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCA
{
    [Table("BCM_BCA_ImprovementActionPlanPrepare")]
    public partial class BcmBcaImprovementActionPlanPrepare
    {
        [Key]
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PrepareDate { get; set; }
        public long? ResponsibleforUpdationId { get; set; }
        public long? DesignationId { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
