using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Threats_Scenario")]
    public partial class BcmCrThreatsScenario : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

    }
}
