using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_OtherDependencies")]
    public partial class BcmBiaOtherDependency : BaseTraceEntity //BcmBiaOtherDependency 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Type { get; set; }
        public long? CategoryId { get; set; }
        public long? BcmBiaAssessmentId { get; set; } //Assessment
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
        public virtual BcmLookupData? Category { get; set; }
    }
}
