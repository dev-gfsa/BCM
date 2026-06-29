using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_Roles")]
    public partial class BcmBcpRole : BaseTraceEntity //BcmBcpRole 
    {
        public string? Name { get; set; }
        public string? Responsibilities { get; set; }

        public long? BcmBcpPlanId { get; set; } //BcmBcpPlan
        public long? BcmEmployeeId { get; set; } //BcmEmployee
        public long? AlternativeId { get; set; } //Alternative

        public virtual BcmBcpPlan? BcmBcpPlan { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
        public virtual BcmEmployee? Alternative { get; set; }
    }
}
