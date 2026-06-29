using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_TeamMembers")]
    public partial class BcmTeamMember
    {
        [Key]
        public long Id { get; set; }
        public long MemberId { get; set; }
        public long MemberPositionId { get; set; }
        public long MemberRoleId { get; set; }
        [Unicode(false)]
        public string MemberResponsibility { get; set; } = null!;
        public long TeamId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }

    }
}
