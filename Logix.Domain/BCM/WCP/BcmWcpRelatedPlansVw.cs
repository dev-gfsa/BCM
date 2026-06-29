using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Keyless]
    public partial class BcmWcpRelatedPlansVw
    {
        public long Id { get; set; }

        public long RelatedPlanId { get; set; }

        public string? PlanName { get; set; }

        public string? PlanDescription { get; set; }

        [Column("WCPlanId")]
        public long WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
