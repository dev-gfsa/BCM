using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpRelatedPlanVw
    {
        public long Id { get; set; }
        public long? BcmRelatedPlanId { get; set; }
        [StringLength(250)]
        public string PlanMain { get; set; } = null!;
        public long? BcmPlanId { get; set; }
        [StringLength(250)]
        public string PlanNameAffiliate { get; set; } = null!;
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
