using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_MMRs")]
    public partial class BcmBiaMMR : BaseTraceEntity //BcmBiaMMR 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeRequired { get; set; }
        public string? Remark { get; set; }
        public int? Type { get; set; }
        public long? BcmBiaAssessmentId { get; set; } //Assessment
        public long? TimeLineId { get; set; }
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
        public virtual BcmLookupData? TimeLine { get; set; }
    }
}
