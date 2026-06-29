using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_report")]
    public partial class BcmIapNonConfirmityReportDto
    {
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


        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapNonConfirmityReportEditDto
    {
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
    }
    public partial class BcmIapNonConfirmityReportFilterDto
    {
        public long? Id { get; set; }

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


        public bool? IsDeleted { get; set; }
    }

}
