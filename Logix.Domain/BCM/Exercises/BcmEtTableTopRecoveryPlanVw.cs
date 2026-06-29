using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtTableTopRecoveryPlanVw
    {
        public long Id { get; set; }
        [Column("IT_DR_PlanId")]
        public long? ItDrPlanId { get; set; }
        [Column("RecoveryPlan_Name")]
        public string? RecoveryPlanName { get; set; }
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
        public string? FunctionTested { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
