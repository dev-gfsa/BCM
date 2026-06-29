using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_PeriodicRecoverTests")]
    public partial class BcmItdrpPeriodicRecoverTest
    {
        [Key]
        public long Id { get; set; }
        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }
        public long? RecoveryTestTypeId { get; set; }
        public string? Objective { get; set; }
        public string? ServicesCovered { get; set; }
        public long? Location { get; set; }
        public string? Frequency { get; set; }
        public string? Process { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
