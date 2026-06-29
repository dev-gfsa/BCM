using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Keyless]
    public partial class BcmWcpSocialMediaCommunicationDuringCrisesVw
    {
        public long Id { get; set; }

        public long SocialMediaId { get; set; }

        [StringLength(255)]
        [Unicode(false)]
        public string SocialName { get; set; } = null!;

        [Unicode(false)]
        public string? SocialMediaMsg { get; set; }

        public long? CommSpokeManId { get; set; }

        public string? PositionName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? TimeofCommunication { get; set; }

        [Column("WCPlanId")]
        public long WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
