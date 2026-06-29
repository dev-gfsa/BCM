using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpScopeProVw
    {
        public long Id { get; set; }

        [Column("scopeProId")]
        public long? ScopeProId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Frequency { get; set; }

        public string? ShiftOfOperation { get; set; }

        public string? DaysOfOperation { get; set; }

        public string? DailyPeakDetails { get; set; }

        public string? WeeklyPeakDetails { get; set; }

        public string? MonthlyPeakDetails { get; set; }

        public string? AnnualPeakDetails { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
