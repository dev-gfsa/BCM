using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrpPlanVw
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        public string? ApprovalStateName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        public long? ProcessId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
