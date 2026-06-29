using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_RecoveryTeams")]
    public partial class BcmFrpRecoveryTeamDto
    {
        [Key]
        public long Id { get; set; }

        public long? TeamId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpRecoveryTeamEditDto
    {
        [Key]
        public long Id { get; set; }

        public long? TeamId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpRecoveryTeamFilterDto
    {
        [Key]
        public long? Id { get; set; }

        public long? TeamId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
