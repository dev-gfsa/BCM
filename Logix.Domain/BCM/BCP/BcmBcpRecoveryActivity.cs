using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_RecoveryActivities")]
    public partial class BcmBcpRecoveryActivity : BaseTraceEntity //BcmBcpRecoveryActivity 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

    }
}
