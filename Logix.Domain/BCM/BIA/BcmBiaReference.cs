using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_References")]
    public partial class BcmBiaReference : BaseTraceEntity //BiaReference 
    {
        public string? Name { get; set; }
        public string? Remark { get; set; }
        public string? URL { get; set; }

        public long? BcmDocumentId { get; set; } //BcmDocument
        public long? BcmBiaAssessmentId { get; set; } //BcmBiaAssessment

        public virtual BcmDocument? BcmDocument { get; set; }
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
