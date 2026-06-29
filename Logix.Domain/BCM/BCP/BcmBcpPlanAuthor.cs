using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_PlanAuthors")]
    public partial class BcmBcpPlanAuthor : BaseTraceEntity //BcmBcpPlanAuthor 
    {
        public long? BcmBcpPlanId { get; set; } //BcmBcpPlan
        public long? BcmEmployeeId { get; set; } //BcmEmployee

        public virtual BcmBcpPlan? BcmBcpPlan { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
    }
}
