using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Keyless]
    public partial class BcmTeamContactVw
    {
        public long Id { get; set; }
        [Column("BCMTeamId")]
        public long BcmteamId { get; set; }
        [Column("BCMTeamMemberId")]
        public long BcmteamMemberId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Team_Name")]
        public string? TeamName { get; set; }
        [Column("Member_Id")]
        public long? MemberId { get; set; }
    }
}
