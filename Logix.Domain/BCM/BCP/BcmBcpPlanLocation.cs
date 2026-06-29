using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_PlanLocations")]
    public partial class BcmBcpPlanLocation : BaseTraceEntity //BcmBcpPlanLocation 
    {
        public long? BcmBcpPlanId { get; set; } //BcmBcpPlan
        public long? BcmLocationId { get; set; } //BcmLocation
        public long? LocationTypeId { get; set; } //LocationType

        public virtual BcmLookupData? LocationType { get; set; }
        public virtual BcmBcpPlan? BcmBcpPlan { get; set; }
        public virtual BcmLocation? BcmLocation { get; set; }
    }
}
