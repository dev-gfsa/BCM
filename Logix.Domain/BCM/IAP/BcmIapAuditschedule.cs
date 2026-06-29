using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_AUDITSCHEDULE")]
    public partial class BcmIapAuditschedule
    {
        [Key]
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public long? Dept { get; set; }

        public long? Location { get; set; }

        public string? Duration { get; set; }

        [Column("AuditeeHOD")]
        public long? AuditeeHod { get; set; }

        public string? Comments { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
