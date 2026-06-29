using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrServicesandAttributesPlansVw
    {
        public long? Id { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        [Column("MTPD")]
        public string? Mtpd { get; set; }

        [Column("RTO")]
        [StringLength(20)]
        public string? Rto { get; set; }

        [Column("RPO")]
        [StringLength(20)]
        public string? Rpo { get; set; }

        public long? StartTime { get; set; }

        public long? Duration { get; set; }

        public long? Priority { get; set; }

        public bool? IsDeleted { get; set; }

        public string? ItServiceName { get; set; }

        [Column("ITserviceDescription")]
        public string? ItserviceDescription { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }
    }

}
