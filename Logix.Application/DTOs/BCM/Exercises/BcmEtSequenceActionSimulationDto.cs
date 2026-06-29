using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtSequenceActionSimulationDto
    {
        public long Id { get; set; }
        public string? Activity { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public long? SimTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtSequenceActionSimulationAddDto
    {

        [Required]
        public string? Activity { get; set; } = null!;
        [Required]
        public string? StartTime { get; set; } = null!;
        [Required]
        public string? EndTime { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; } = null!;
    }

    public class BcmEtSequenceActionSimulationEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Activity { get; set; } = null!;
        [Required]
        public string? StartTime { get; set; } = null!;
        [Required]
        public string? EndTime { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtSequenceActionSimulationFilterDto
    {

        public string? Activity { get; set; } = "";
        public string? StartTime { get; set; } = "";
        public string? EndTime { get; set; } = "";
        public long? SimTestMethodId { get; set; } = 0;

    }
}
