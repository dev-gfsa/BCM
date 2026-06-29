using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_RecoveryLocations")]
    public partial class BcmFrpRecoveryLocation
    {
        [Key]
        public long Id { get; set; }

        public long? LocationId { get; set; }

        public string? LocationType { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
