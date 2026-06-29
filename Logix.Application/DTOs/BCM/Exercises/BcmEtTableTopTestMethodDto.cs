using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTableTopTestMethodDto
    {

        public long Id { get; set; }
        public string? FunctionTested { get; set; }
        public string? DateofTest { get; set; }
        public long? BcmLocationId { get; set; }
        public long? ProcessesTested { get; set; }
        public long? ExerciseId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTableTopTestMethodAddDto
    {

        [Required]
        public string? FunctionTested { get; set; } = null!;
        [Required]
        public string? DateofTest { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        [Range(1, Int64.MaxValue)]
        public long? ProcessesTested { get; set; }
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtTableTopTestMethodEditDto
    {
        [Required, Range(1, Int64.MaxValue)]

        public long Id { get; set; }

        [Required]
        public string? FunctionTested { get; set; } = null!;
        [Required]
        public string? DateofTest { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ProcessesTested { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtTableTopTestMethodFilterDto
    {


        public string? FunctionTested { get; set; } = "";
        public string? DateofTest { get; set; } = "";
        public long? BcmLocationId { get; set; } = 0;
        public long? ProcessesTested { get; set; } = 0;
        public long? ExerciseId { get; set; } = 0;

    }
}
