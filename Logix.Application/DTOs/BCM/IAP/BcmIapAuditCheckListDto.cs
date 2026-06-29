using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AuditCheckList")]
    public partial class BcmIapAuditCheckListDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? ChklistItemText { get; set; }

        public long? ChklistItemValue { get; set; }

        public string? Comments { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditCheckListEditDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? ChklistItemText { get; set; }

        public long? ChklistItemValue { get; set; }

        public string? Comments { get; set; }

    }
    public partial class BcmIapAuditCheckListFilterDto
    {
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? ChklistItemText { get; set; }

        public long? ChklistItemValue { get; set; }

        public string? Comments { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
