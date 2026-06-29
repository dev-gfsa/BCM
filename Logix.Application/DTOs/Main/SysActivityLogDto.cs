using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysActivityLogDto
    {
        public long ActivityLogId { get; set; }

        [StringLength(50)]
        [CustomDisplay("User", "Main")]
        public string? UserId { get; set; }

        [CustomDisplay("Tdate", "Common")]
        public DateTime? ActivityDate { get; set; }

        public int? TableId { get; set; }

        public long? TablePrimarykey { get; set; }

        [CustomDisplay("ActivityType", "Main")]
        public int? ActivityTypeId { get; set; }

        [CustomDisplay("Screen", "Main")]
        public long? ScreenId { get; set; }
    }

    public class SysActivityLogFilterDto
    {
        public long? ScreenId { get; set; }
        public string? ActivityDateFrom { get; set; } = DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        public string? ActivityDateTo { get; set; } = DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        public int? ActivityTypeId { get; set; }
        public string? UserId { get; set; }
        public long? TablePrimarykey { get; set; }
        public string? UserFullname { get; set; }
    }

    public class SysActivityLogVM
    {
        public string? ScreenName { get; set; }
        public string? ScreenName2 { get; set; }
        public int? TranscationCount { get; set; }
    }
}
