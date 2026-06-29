using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AUDIT_SCHEDULE_Authors")]
    public partial class BcmIapAuditScheduleAuthorDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        [Column("autherId")]
        public long? AutherId { get; set; }


        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditScheduleAuthorEditDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        [Column("autherId")]
        public long? AutherId { get; set; }
    }
    public partial class BcmIapAuditScheduleAuthorFilterDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        [Column("autherId")]
        public long? AutherId { get; set; }


        public bool? IsDeleted { get; set; }
    }

}
