using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpScopeVendorVw
    {
        public long Id { get; set; }

        [Column("scopeVendorId")]
        public long? ScopeVendorId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Services { get; set; }

        public string? ContractExpiration { get; set; }

        public string? Address { get; set; }

        public string? BusinessImpact { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
