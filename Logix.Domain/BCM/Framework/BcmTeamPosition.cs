using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_TeamPositions")]
    public partial class BcmTeamPosition : BaseTraceEntity //BcmTeamPosition 
    {
        public long? BcmPositionId { get; set; }//BcmPosition
        public long? BcmTeamId { get; set; }//BcmTeam

        public virtual BcmPosition? BcmPosition { get; set; }
        public virtual BcmTeam? BcmTeam { get; set; }

    }
}
