using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_ImpactPeriods")]
    public partial class BcmBiaImpactPeriod : BaseTraceEntity //BiaImpactPeriod 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaPeriodImpactId { get; set; } //PeriodImpact
        public virtual BcmBiaPeriodImpact? BcmBiaPeriodImpact { get; set; }
    }
}
