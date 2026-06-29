using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Pro;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_ProcessDependencies")]
    public partial class BcmBiaProcessDependency : BaseTraceEntity //BiaProcessDependency 
    {
        public long? BcmProActivityId { get; set; } //BcmProActivity
        public long? BcmBiaAssessmentId { get; set; } //BcmBiaAssessment

        public virtual BcmProActivity? BcmProActivity { get; set; }
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
