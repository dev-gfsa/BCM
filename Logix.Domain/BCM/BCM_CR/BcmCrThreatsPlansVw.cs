using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR

{
    [Keyless]
    public partial class BcmCrThreatsPlansVw
    {
        public long Id { get; set; }
        [Column("CRPlan_Id")]
        public long? CrplanId { get; set; }
        [Column("Threat_Id")]
        public long? ThreatId { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public string? Name { get; set; }
        public string? CrisisClassification { get; set; }
        public string? Description { get; set; }
        public string? CasuesCreises { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? ExpectedCrisesDuration { get; set; }
        public string? EmployeBoss { get; set; }
        public string? Loctionsname { get; set; }
        public string? EmployeeReport { get; set; }
        [Column("Stats_Crises")]
        public string? StatsCrises { get; set; }
        public long? Impact { get; set; }
        public long? Probability { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Name_CRPlan")]
        [Unicode(false)]
        public string? NameCrplan { get; set; }
        [Column("Plan_Description")]
        [Unicode(false)]
        public string? PlanDescription { get; set; }
    }
}
