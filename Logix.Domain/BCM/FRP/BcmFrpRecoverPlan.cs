using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_RecoverPlan")]
    public partial class BcmFrpRecoverPlan
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Purpose { get; set; }
        public string? Description { get; set; }
        public long? NormalConditionApplied { get; set; }
        public long? DisruptiveConditionsApplied { get; set; }
        public long? DesignationPersonId { get; set; }
        public long? ProcessActivityid { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

    }
}
