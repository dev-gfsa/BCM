using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Microsoft.EntityFrameworkCore;


namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_TeamType", Schema = "UBcm")]
    public partial class BcmTeamType : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        [Unicode(false)]
        public string Name { get; set; } = null!;
        [Unicode(false)]
        public string Description { get; set; } = null!;

    }
}
