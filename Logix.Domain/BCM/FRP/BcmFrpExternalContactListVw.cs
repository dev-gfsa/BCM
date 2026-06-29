using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpExternalContactListVw
    {
        public long Id { get; set; }

        public long? Vendor { get; set; }

        public string? VendorName { get; set; }

        public long? ContactType { get; set; }

        public string? ContactName { get; set; }

        public string? ContactPerson { get; set; }

        public string? ContactDesignation { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
