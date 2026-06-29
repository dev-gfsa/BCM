using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpResourcesRequiredVw
    {
        public long Id { get; set; }

        [Unicode(false)]
        public string? ResourcesAtRestarting { get; set; }

        [Unicode(false)]
        public string? ResourcesAtNormal { get; set; }

        public long? ResourceName { get; set; }

        public string? ResName { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
