using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Pro
{
    public class BcmProActivityDto //Activity
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Frequency { get; set; }
        public string? ShiftOfOperation { get; set; }
        public string? DaysOfOperation { get; set; }
        public string? DailyPeakDetails { get; set; }
        public string? WeeklyPeakDetails { get; set; }
        public string? MonthlyPeakDetails { get; set; }
        public string? AnnualPeakDetails { get; set; }

        public long? ActivityClassificationId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmLookupDataDto? ActivityClassification { get; set; } = null;
    }

    public class BcmProActivityAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public string? Frequency { get; set; }
        public string? ShiftOfOperation { get; set; }

        public string? DaysOfOperation { get; set; }

        public string? DailyPeakDetails { get; set; }

        public string? WeeklyPeakDetails { get; set; }

        public string? MonthlyPeakDetails { get; set; }

        public string? AnnualPeakDetails { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? ActivityClassificationId { get; set; }
    }

    public class BcmProActivityEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public string? Frequency { get; set; }
        public string? ShiftOfOperation { get; set; }

        public string? DaysOfOperation { get; set; }

        public string? DailyPeakDetails { get; set; }

        public string? WeeklyPeakDetails { get; set; }

        public string? MonthlyPeakDetails { get; set; }

        public string? AnnualPeakDetails { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? ActivityClassificationId { get; set; }
    }

    public class BcmProActivityFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? Frequency { get; set; } = string.Empty;
        public string? ShiftOfOperation { get; set; } = string.Empty;
        public string? DaysOfOperation { get; set; } = string.Empty;
        public string? DailyPeakDetails { get; set; } = string.Empty;
        public string? WeeklyPeakDetails { get; set; } = string.Empty;
        public string? MonthlyPeakDetails { get; set; } = string.Empty;
        public string? AnnualPeakDetails { get; set; } = string.Empty;
        public long? ActivityClassificationId { get; set; } = null;
    }
}
