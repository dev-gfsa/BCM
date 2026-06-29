using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_TargetAudinace")]
    public partial class BcmBcpTargetAudinace
    {
        [Key]
        public long Id { get; set; }

        public long? AudianceId { get; set; }

        public long? CommId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
