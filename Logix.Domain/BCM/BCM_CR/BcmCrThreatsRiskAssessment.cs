using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;


namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Threats_Risk_Assessment")]
    public partial class BcmCrThreatsRiskAssessment : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        public long ImpactId { get; set; }
        public long LikelyhoodId { get; set; }
        public long ScenarioId { get; set; }
        public long ThreatId { get; set; }


    }
}
