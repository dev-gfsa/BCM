using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Keyless]
    public partial class BcmTeamMemberVw
    {
        public long Id { get; set; }
        public long MemberId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        [Unicode(false)]
        public string MemberResponsibility { get; set; } = null!;
        public long MemberPositionId { get; set; }
        public string? Position { get; set; }
        public long MemberRoleId { get; set; }
        [Unicode(false)]
        public string? Role { get; set; }
        public long TeamId { get; set; }
        public string? Team { get; set; }
        public bool IsDeleted { get; set; }
    }
}
