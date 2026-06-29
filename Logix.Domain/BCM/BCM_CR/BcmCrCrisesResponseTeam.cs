using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_CrisesResponseTeam")]
    public partial class BcmCrCrisesResponseTeam : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmCrisesResponseId { get; set; }

    }
}
