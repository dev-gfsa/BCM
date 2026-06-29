using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpImpcatedVendorsByEventVw
    {
        public long Id { get; set; }
        public long? VendorId { get; set; }

        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        public string? VendorName { get; set; }

        public string? Services { get; set; }
        public string? Address { get; set; }
        public string? CriseName { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
