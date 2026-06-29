using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_BFCategories")]
    public partial class BcmBiaBFCategory : BaseTraceEntity //BcmBiaBFCategory 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaAssessmentId { get; set; } //Assessment
        public long? OptionListId { get; set; }

        public virtual BcmLookupData? OptionList { get; set; }

        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
