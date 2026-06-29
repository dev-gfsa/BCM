using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_RPOs")]
    public partial class BcmBiaRPO : BaseTraceEntity //BcmBiaRPO 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeIndicators { get; set; }
        public string? Details { get; set; }
        public int? Answer { get; set; }
        public long? BcmBiaAssessmentId { get; set; } //Assessment
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
