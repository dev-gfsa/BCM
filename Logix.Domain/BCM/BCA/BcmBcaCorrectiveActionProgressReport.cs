using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCA
{
    [Table("BCM_BCA_CorrectiveActionProgressReport")]
    public partial class BcmBcaCorrectiveActionProgressReport
    {
        [Key]
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        [Column("CAPRIDate", TypeName = "datetime")]
        public DateTime? Capridate { get; set; }

        public string? DetailOfNonConformance { get; set; } = null!;

        public long? AreaofNonConformance { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
