using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AUDITSCHEDULE")]
    public partial class BcmIapAuditscheduleDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public long? Dept { get; set; }

        public long? Location { get; set; }

        public string? Duration { get; set; }

        [Column("AuditeeHOD")]
        public long? AuditeeHod { get; set; }

        public string? Comments { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditscheduleEditDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public long? Dept { get; set; }

        public long? Location { get; set; }

        public string? Duration { get; set; }

        [Column("AuditeeHOD")]
        public long? AuditeeHod { get; set; }

        public string? Comments { get; set; }

    }
    public partial class BcmIapAuditscheduleFilterDto
    {
        public long? Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public long? Dept { get; set; }

        public long? Location { get; set; }

        public string? Duration { get; set; }

        [Column("AuditeeHOD")]
        public long? AuditeeHod { get; set; }

        public string? Comments { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
