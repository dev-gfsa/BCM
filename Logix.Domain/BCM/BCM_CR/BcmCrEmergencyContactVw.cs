using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Keyless]
    public partial class BcmCrEmergencyContactVw
    {
        public long Id { get; set; }
        [Column("Emergency_Function")]
        [Unicode(false)]
        public string? EmergencyFunction { get; set; }
        [StringLength(255)]
        public string? Contact { get; set; }
        [Column("CRPlanId")]
        public long CrplanId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_CRPLAN")]
        [Unicode(false)]
        public string? NameCrplan { get; set; }
    }
}
