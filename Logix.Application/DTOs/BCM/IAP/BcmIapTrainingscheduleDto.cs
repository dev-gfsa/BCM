using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_Trainingschedule")]
    public partial class BcmIapTrainingscheduleDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? TraningDate { get; set; }

        [Column("fromTime")]
        public string? FromTime { get; set; }

        public string? ToTime { get; set; }

        public string? Activity { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapTrainingscheduleEditDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? TraningDate { get; set; }

        [Column("fromTime")]
        public string? FromTime { get; set; }

        public string? ToTime { get; set; }

        public string? Activity { get; set; }
    }
    public partial class BcmIapTrainingscheduleFilterDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? TraningDate { get; set; }

        [Column("fromTime")]
        public string? FromTime { get; set; }

        public string? ToTime { get; set; }

        public string? Activity { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
