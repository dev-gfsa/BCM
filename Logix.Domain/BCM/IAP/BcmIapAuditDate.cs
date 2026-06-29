using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_AuditDate")]
    public partial class BcmIapAuditDate
    {
        [Key]
        public long Id { get; set; }

        [Column("dateofAudit")]
        public string? DateofAudit { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
