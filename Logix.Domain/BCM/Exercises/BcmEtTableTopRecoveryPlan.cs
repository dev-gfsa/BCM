using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_TableTopRecoveryPlans")]
    public partial class BcmEtTableTopRecoveryPlan
    {
        [Key]
        public long Id { get; set; }
        [Column("IT_DR_PlanId")]
        public long? ItDrPlanId { get; set; }
        public string? EvaluationNote { get; set; }
        [Column("MTPD")]
        public string? Mtpd { get; set; }
        [Column("MTPDJustification")]
        public string? Mtpdjustification { get; set; }
        [Column("RTO")]
        public string? Rto { get; set; }
        [Column("RTOJustification")]
        public string? Rtojustification { get; set; }
        [Column("attribute")]
        public string? Attribute { get; set; }
        [Column("RPOJustification")]
        public string? Rpojustification { get; set; }
        public long? TopTestMethodId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
