using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{

    [Table("BCM_FRP_RecoveryScenarios")]
    public partial class BcmFrpRecoveryScenario
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Name { get; set; } = null!;

        [Unicode(false)]
        public string? Strategy { get; set; } = null!;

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
