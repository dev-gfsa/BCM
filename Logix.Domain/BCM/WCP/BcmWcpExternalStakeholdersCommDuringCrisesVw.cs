using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Keyless]
    public partial class BcmWcpExternalStakeholdersCommDuringCrisesVw
    {
        public long Id { get; set; }

        public long? StakeholderId { get; set; }

        public string? TargetName { get; set; } = null!;

        public long? ResponsibleForCommId { get; set; }

        public string? PositionName { get; set; }

        [Unicode(false)]
        public string? CommMsg { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
