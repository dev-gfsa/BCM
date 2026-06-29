using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Pro;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_InterRelatedActivities")]
    public partial class BcmBiaInterRelatedActivity : BaseTraceEntity //BiaInterRelatedActivity 
    {
        public string? Name { get; set; }
        public string? Normal { get; set; }
        public string? Restart { get; set; }
        public string? Remark { get; set; }

        public long? BcmProActivityId { get; set; } //BcmProActivity
        public long? BcmBiaAssessmentId { get; set; } //BcmBiaAssessment

        public virtual BcmProActivity? BcmProActivity { get; set; }
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
