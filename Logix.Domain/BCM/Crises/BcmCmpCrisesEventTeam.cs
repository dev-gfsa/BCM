using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CrisesEventTeam")]
    public partial class BcmCmpCrisesEventTeam
    {
        [Key]
        public long Id { get; set; }

        public long? BcmTeamId { get; set; }

        public long? BcmCrisesEventId { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        public string? Responsibility { get; set; }

        public long? MemberId { get; set; }

        [Column("BCM_Team_Members_Role_Id")]
        public long? BcmTeamMembersRoleId { get; set; }
    }
}
