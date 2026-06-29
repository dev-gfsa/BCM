using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_LocationDependencies")]
    public partial class BcmBiaLocationDependency : BaseTraceEntity //BiaLocationDependency 
    {
        public long? BcmLocationId { get; set; } //BcmLocation
        public long? BcmBiaAssessmentId { get; set; } //BcmBiaAssessment

        public virtual BcmLocation? BcmLocation { get; set; }
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
