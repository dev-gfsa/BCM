using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_OtherRequiredPlansActivated_Plans")]
    public partial class BcmCmpOtherRequiredPlansActivatedPlan
    {
        [Key]
        public long Id { get; set; }
        public long? PlanType { get; set; }
        public long? PlanId { get; set; }
        public long? BcmPlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
