using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_CompletionHistories")]
    public partial class BcmBiaCompletionHistory : BaseTraceEntity //BiaCompletionHistory 
    {
        public string? Name { get; set; }
        public string? Date { get; set; }
        public string? Signature { get; set; }
        public string? Remark { get; set; }

        public long? BcmEmployeeId { get; set; } //BcmEmployee
        public long? BcmBiaAssessmentId { get; set; } //BcmBiaAssessment

        public virtual BcmEmployee? BcmEmployee { get; set; }
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
