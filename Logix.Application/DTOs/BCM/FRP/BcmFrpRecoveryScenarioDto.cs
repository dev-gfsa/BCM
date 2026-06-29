using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_RecoveryScenarios")]
    public partial class BcmFrpRecoveryScenarioDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Name { get; set; }

        [Unicode(false)]
        public string? Strategy { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpRecoveryScenarioEditDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Name { get; set; }

        [Unicode(false)]
        public string? Strategy { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpRecoveryScenarioFilterDto
    {
        [Key]
        public long? Id { get; set; }

        [Unicode(false)]
        public string? Name { get; set; }

        [Unicode(false)]
        public string? Strategy { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
