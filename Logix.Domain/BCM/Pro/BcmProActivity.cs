using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Pro
{
    [Table("BCM_Pro_Activities")]
    public partial class BcmProActivity : BaseTraceEntity //BcmProActivity 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Frequency { get; set; }
        public string? ShiftOfOperation { get; set; }
        public string? DaysOfOperation { get; set; }
        public string? DailyPeakDetails { get; set; }
        public string? WeeklyPeakDetails { get; set; }
        public string? MonthlyPeakDetails { get; set; }
        public string? AnnualPeakDetails { get; set; }

        public long? ActivityClassificationId { get; set; } //BcmLookupData
        public virtual BcmLookupData? ActivityClassification { get; set; }
    }
}
