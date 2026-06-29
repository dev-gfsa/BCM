using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpRecoveryScenariosVw
    {
        public long Id { get; set; }
        [Unicode(false)]
        public string Name { get; set; } = null!;
        [Unicode(false)]
        public string Strategy { get; set; } = null!;
        [Column("FunctionRPId")]
        public long FunctionRpid { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_RecoverPlan")]
        [Unicode(false)]
        public string? NameRecoverPlan { get; set; }
    }
}
