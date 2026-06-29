using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCheckListExerciseMethodDto
    {

        public long Id { get; set; }
        public string? Details { get; set; }
        public string? Date { get; set; }
        public long? BcmLocationId { get; set; }
        public long? BcmProcesseId { get; set; }
        public long? ExerciseId { get; set; }

        public bool? IsDeleted { get; set; }

    }

    public class BcmEtCheckListExerciseMethodAddDto
    {

        [Required]
        public string? Details { get; set; } = null!;
        [Required]
        public string? Date { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmProcesseId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtCheckListExerciseMethodEditDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Details { get; set; } = null!;
        [Required]
        public string? Date { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmProcesseId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtCheckListExerciseMethodFilterDto
    {


        public string? Details { get; set; } = "";

        public string? Date { get; set; } = "";

        public long? BcmLocationId { get; set; } = 0;

        public long? BcmProcesseId { get; set; } = 0;

        public long? ExerciseId { get; set; } = 0;

    }
}
