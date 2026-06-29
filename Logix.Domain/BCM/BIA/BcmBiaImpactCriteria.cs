using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_ImpactCriterias")]
    public partial class BcmBiaImpactCriteria : BaseTraceEntity //BcmBiaImpactCriteria 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }
    }
}
