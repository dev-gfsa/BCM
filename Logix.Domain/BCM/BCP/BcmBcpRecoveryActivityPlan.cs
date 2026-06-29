using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_RecoveryActivityPlans")]
    public partial class BcmBcpRecoveryActivityPlan : BaseTraceEntity //BcmBcpRecoveryActivityPlan 
    {
        public long? BcmBcpPlanId { get; set; } //BcmBcpPlan
        public long? BcmBcpRecoveryActivityId { get; set; } //BcmBcpRecoveryActivity

        public virtual BcmBcpPlan? BcmBcpPlan { get; set; }
        public virtual BcmBcpRecoveryActivity? BcmBcpRecoveryActivity { get; set; }
    }
}
