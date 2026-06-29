using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{

    public partial class BcmItdrRecoveryTeamContactVw
    {
        public long Id { get; set; }

        public long? ContactLevel { get; set; }

        public bool? IsDeleted { get; set; }

        public long? PersonInchargeId { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }

        public string? Expr1 { get; set; }

        public string? Expr2 { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        public long? Expr3 { get; set; }

        public string? ItServiceName { get; set; } = null!;

        [Column("ITserviceDescription")]
        public string? ItserviceDescription { get; set; }
    }

}

