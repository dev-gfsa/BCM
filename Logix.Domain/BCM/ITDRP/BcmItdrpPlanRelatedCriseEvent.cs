using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_PlanRelated_CriseEvents")]
    public partial class BcmItdrpPlanRelatedCriseEvent
    {
        [Key]
        public long Id { get; set; }
        [Column("BCM_ITDRP_PlanId")]
        public long? BcmItdrpPlanId { get; set; }
        [Column("BCM_CMP_CriseEventId")]
        public long? BcmCmpCriseEventId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
