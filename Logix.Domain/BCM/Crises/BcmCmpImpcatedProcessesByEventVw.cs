using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpImpcatedProcessesByEventVw
    {

        [Column("id")]
        public long Id { get; set; }

        public long? Processid { get; set; }

        [Column("Pro_Name")]
        public string? ProName { get; set; }

        [Column("Pro_Frequency")]
        public string? ProFrequency { get; set; }

        public string? ShiftOfOperation { get; set; }

        public string? DaysOfOperation { get; set; }

        [Column("Pro_DailyPeakDetails")]
        public string? ProDailyPeakDetails { get; set; }

        public string? WeeklyPeakDetails { get; set; }

        public long? ActivityClassificationId { get; set; }

        [Column("Pro_Classification")]
        public string? ProClassification { get; set; }

        public string? Description { get; set; }

        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
