using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Emergency_Contact")]
    public partial class BcmCrEmergencyContact : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        [Column("Emergency_Function")]
        [Unicode(false)]
        public string? EmergencyFunction { get; set; }
        [StringLength(255)]
        public string? Contact { get; set; }
        [Column("CRPlanId")]
        public long CrplanId { get; set; }

    }
}
