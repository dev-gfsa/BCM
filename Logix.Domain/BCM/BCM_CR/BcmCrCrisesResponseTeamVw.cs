using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Keyless]
    public partial class BcmCrCrisesResponseTeamVw
    {
        public long Id { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmCrisesResponseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        [Column("Name_CrisesResponse")]
        [Unicode(false)]
        public string? NameCrisesResponse { get; set; }
        [Column("Name_Team")]
        public string? NameTeam { get; set; }
        [Column("Team_Responsibilites")]
        public string? TeamResponsibilites { get; set; }
        public string? TeamType { get; set; }
    }
}
