using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_Dependencies")]
    public partial class BcmBiaDependency : BaseTraceEntity //BcmBiaDependency 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Type { get; set; }
        public long? BcmBiaAssessmentId { get; set; } //Assessment
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
