using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCrisesEventTeamVw
    {
        public long Id { get; set; }

        public long? BcmCrisesEventId { get; set; }

        public long? MemberId { get; set; }

        public string? Member { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }

        [Column("BCM_Team_Members_Role_Id")]
        public long? BcmTeamMembersRoleId { get; set; }

        [Unicode(false)]
        public string Role { get; set; } = null!;

        public string? Responsibility { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
