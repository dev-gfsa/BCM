using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_PlanTeams")]
    public partial class BcmCmpPlanTeam
    {
        [Key]
        public long Id { get; set; }
        public long? BcmTemId { get; set; }
        public long? BcmCmpPlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
