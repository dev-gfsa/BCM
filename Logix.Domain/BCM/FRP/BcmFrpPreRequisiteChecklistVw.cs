using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpPreRequisiteChecklistVw
    {
        public long Id { get; set; }

        [Unicode(false)]
        public string? Item { get; set; }

        public long? Status { get; set; }
        public string? Name { get; set; }
        public string? Justification { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool IsDeleted { get; set; }
    }
}
