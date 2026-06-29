using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_AUDIT_SCHEDULE_Authors")]
    public partial class BcmIapAuditScheduleAuthor
    {
        [Key]
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        [Column("autherId")]
        public long? AutherId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
