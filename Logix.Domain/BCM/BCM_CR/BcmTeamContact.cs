using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_TeamContacts", Schema = "UBcm")]
    public partial class BcmTeamContact : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        [Column("BCMTeamId")]
        public long BcmteamId { get; set; }
        [Column("BCMTeamMemberId")]
        public long BcmteamMemberId { get; set; }

    }
}
