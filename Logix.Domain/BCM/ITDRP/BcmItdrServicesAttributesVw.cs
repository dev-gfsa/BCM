using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrServicesAttributesVw
    {
        public long Id { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        [Column("MTPD")]
        public string? Mtpd { get; set; } = null!;

        [Column("RTO")]
        [StringLength(20)]
        public string? Rto { get; set; } = null!;

        [Column("RPO")]
        [StringLength(20)]
        public string? Rpo { get; set; }

        public long? StartTime { get; set; }

        public long? Duration { get; set; }

        public long? Priority { get; set; }

        public bool? IsDeleted { get; set; }

        public string? ItServiceName { get; set; } = null!;

        [Column("ITserviceDescription")]
        public string? ItserviceDescription { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }
    }

}
