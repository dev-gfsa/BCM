using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_ServicesAttributes")]
    public partial class BcmItdrpServicesAttribute
    {
        [Key]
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
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
