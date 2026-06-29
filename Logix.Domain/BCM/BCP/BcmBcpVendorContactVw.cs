using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpVendorContactVw
    {
        public long Id { get; set; }

        public long? VendorId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Services { get; set; }

        public string? Address { get; set; }

        public string? ContractExpiration { get; set; }

        public string? BusinessImpact { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }

        public long? BcmContactId { get; set; }

        public string? ContactName { get; set; }

        public string? Mobile { get; set; }

        public string? Landline { get; set; }

        public string? Email { get; set; }
    }

}
