using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;



namespace Logix.Domain.BCM.BCM_CR
{
    [Keyless]
    public partial class BcmCrThreatsRiskAssessmentVw
    {
        public long Id { get; set; }
        public long ImpactId { get; set; }
        public long LikelyhoodId { get; set; }
        public long ScenarioId { get; set; }
        public long ThreatId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_Impact")]
        public string? NameImpact { get; set; }
        [Column("Name_LikelyHood")]
        public string? NameLikelyHood { get; set; }
        [Column("Name_Scenario")]
        public string? NameScenario { get; set; }
        [Column("Name_Threats")]
        [StringLength(255)]
        public string? NameThreats { get; set; }
    }
}
