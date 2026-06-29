using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_report")]
    public partial class BcmIapNonConfirmityReport
    {
        [Key]
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public long? Department { get; set; }

        public string? DocumentNo { get; set; }

        public string? RevNo { get; set; }

        public string? DocumentTitle { get; set; }

        public long? AuditNo { get; set; }

        public string? AuidtDate { get; set; }

        [Column("NCRNo")]
        public string? Ncrno { get; set; }

        [Column("OldNCRNo")]
        public string? OldNcrno { get; set; }

        [Column("ISO22301ClauseNo")]
        public string? Iso22301clauseNo { get; set; }

        public string? NonConformityDescription { get; set; }

        [Column("CLOSINGOFNC")]
        public string? Closingofnc { get; set; }

        [Column("NewNCRNo")]
        public string? NewNcrno { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
