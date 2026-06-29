using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpRecoveryLocationsVw
    {
        public long Id { get; set; }

        public long? LocationId { get; set; }

        public string? LocationName { get; set; }

        public string? LocationType { get; set; }

        public string? TypeName { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
