using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCommunicationChannelsVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CommTeam { get; set; } //BcmTeamId
        [Column("Team_Comm")]
        public string? TeamComm { get; set; }

        [Column("WCPlan")]
        public string? Wcplan { get; set; }
        [Column("WCPId")]
        public long? Wcpid { get; set; }
        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
