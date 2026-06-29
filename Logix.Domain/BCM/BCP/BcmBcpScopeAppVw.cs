using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpScopeAppVw
    {
        public long Id { get; set; }

        [Column("scopeAppId")]
        public long? ScopeAppId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Version { get; set; }

        [Column("RTO")]
        public string? Rto { get; set; }

        public string? BusinessImpact { get; set; }

        public string? Comments { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
