using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_PeriodicRecoverTestsTypes")]
    public partial class BcmItdrpPeriodicRecoverTestsType
    {
        [Key]
        public long Id { get; set; }
        public string? RecoveryTestTypeName { get; set; }
        public string? RecoveryTestTypeDescription { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
