using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AuditDate")]
    public partial class BcmIapAuditDateDto
    {
        public long Id { get; set; }

        [Column("dateofAudit")]
        public string? DateofAudit { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }


        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditDateEditDto
    {
        public long Id { get; set; }

        [Column("dateofAudit")]
        public string? DateofAudit { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }


    }
    public partial class BcmIapAuditDateFilterDto
    {
        public long Id { get; set; }

        [Column("dateofAudit")]
        public string? DateofAudit { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }


        public bool? IsDeleted { get; set; }
    }

}
