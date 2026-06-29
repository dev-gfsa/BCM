using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_PeriodImpacts")]
    public partial class BcmBiaPeriodImpact : BaseTraceEntity //BcmBiaPeriodImpact 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }
    }
}
