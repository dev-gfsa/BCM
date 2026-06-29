using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_RecoveryStepTeams")]
    public partial class BcmBcpRecoveryStepTeam : BaseTraceEntity //BcmBcpRecoveryStepTeam 
    {
        public long? BcmTeamId { get; set; } //BcmTeam
        public long? BcmBcpRecoveryActivityStepId { get; set; } //BcmBcpRecoveryActivityStep

        public virtual BcmTeam? BcmTeam { get; set; }
        public virtual BcmBcpRecoveryActivityStep? BcmBcpRecoveryActivityStep { get; set; }
    }
}
