using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpInternalContactListVw
    {
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public string? EmpName { get; set; }

        public string? EmpEmail { get; set; }

        public string? EmpMobile { get; set; }

        public string? EmpAddress { get; set; }

        public long? Role { get; set; }

        [Unicode(false)]
        public string TeamName { get; set; } = null!;

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
