using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_AuditCheckList")]
    public partial class BcmIapAuditCheckList
    {
        [Key]
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? ChklistItemText { get; set; }

        public long? ChklistItemValue { get; set; }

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
