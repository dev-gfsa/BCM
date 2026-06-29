using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AUDIT_SCHEDULE_Dates")]
    public partial class BcmIapAuditScheduleDateDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        public string? AuidtDate { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditScheduleDateEditDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        public string? AuidtDate { get; set; }

    }
    public partial class BcmIapAuditScheduleDateFilterDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        public string? AuidtDate { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
