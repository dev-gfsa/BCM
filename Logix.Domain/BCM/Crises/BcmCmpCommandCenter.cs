using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CommandCenter")]
    public partial class BcmCmpCommandCenter
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CenterChairId { get; set; }
        public string? Responsibility { get; set; }
        public long? PrimaryLocationId { get; set; }
        public long? AlternateLocationId { get; set; }
        public long? PlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
