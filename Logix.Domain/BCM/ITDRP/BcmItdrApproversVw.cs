using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrApproversVw
    {
        public long Id { get; set; }

        public string? ApproverDescription { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public string? NamePlan { get; set; }

        public string? DescriptionPlan { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        public long? ApproverId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }
    }
}
