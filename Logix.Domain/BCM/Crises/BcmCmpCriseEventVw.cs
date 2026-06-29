using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCriseEventVw
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Type { get; set; }

        public string? CrisisClassification { get; set; }

        public string? Description { get; set; }

        public long? CriseEventRootCasueId { get; set; }

        public string? CasuesCreises { get; set; }

        public string? StartDate { get; set; }

        public string? EndDate { get; set; }

        public string? ExpectedCrisesDuration { get; set; }

        public long? BossInVicinity { get; set; }

        public string? EmployeBoss { get; set; }

        public long? CrisesLocationId { get; set; }

        public string? Loctionsname { get; set; }

        public long? ReportEmployeId { get; set; }

        public string? EmployeeReport { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("Stats_Crises")]
        public string? StatsCrises { get; set; }

        public long? CrisesStateLookup { get; set; }

        public long? Impact { get; set; }

        [Column("CMPImpacts_LookUp")]
        public string? CmpimpactsLookUp { get; set; }

        public long? Probability { get; set; }

        [Column("CMPProbability")]
        public string? Cmpprobability { get; set; }

        [StringLength(255)]
        public string? ImpactColor { get; set; }

        [StringLength(255)]
        public string? LikelyHoodColor { get; set; }
    }
}
