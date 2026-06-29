using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CrisisEventManagementPlans")]
    public partial class BcmCmpCrisisEventManagementPlan
    {
        [Key]
        public long Id { get; set; }
        public long? PlanId { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
