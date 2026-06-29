using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrServicesandAppVw
    {
        public long Id { get; set; }

        public string? ItServiceName { get; set; }

        [Column("ITserviceDescription")]
        public string? ItserviceDescription { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        public long? ProcessId { get; set; }
    }

}
