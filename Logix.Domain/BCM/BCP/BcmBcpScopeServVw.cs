using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpScopeServVw
    {
        public long Id { get; set; }

        [Column("scopeServiceId")]
        public long? ScopeServiceId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
