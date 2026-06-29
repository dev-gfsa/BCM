using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpExternalDependencyVw
    {
        public long Id { get; set; }

        public string? Description { get; set; }

        public long? OwnerId { get; set; }

        public string? VendorName { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
