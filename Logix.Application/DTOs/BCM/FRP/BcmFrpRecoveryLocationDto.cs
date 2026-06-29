using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_RecoveryLocations")]
    public partial class BcmFrpRecoveryLocationDto
    {
        [Key]
        public long Id { get; set; }

        public long? LocationId { get; set; }

        public string? LocationType { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpRecoveryLocationEditDto
    {
        [Key]
        public long Id { get; set; }

        public long? LocationId { get; set; }

        public string? LocationType { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpRecoveryLocationFilterDto
    {
        [Key]
        public long? Id { get; set; }

        public long? LocationId { get; set; }

        public string? LocationType { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
