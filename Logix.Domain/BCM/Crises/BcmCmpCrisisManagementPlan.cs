using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CrisisManagementPlan")]
    public partial class BcmCmpCrisisManagementPlan
    {
        [Key]
        public long Id { get; set; }
        [StringLength(250)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public long? CrisesEventId { get; set; }
    }
}
