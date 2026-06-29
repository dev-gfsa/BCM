using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtExercisesReportDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public long? BcmEtTestTypeId { get; set; }
        public string? Result { get; set; }
        public string? NeedsMoreExercise { get; set; }
        public string? LessonedLearned { get; set; }
        public string? AdditionalResourcesRequired { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmEtExercisesReportAddDto
    {

        [Required]
        public string? Name { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmEtTestTypeId { get; set; }
        [Required]
        public string? Result { get; set; } = null!;
        [Required]
        public string? NeedsMoreExercise { get; set; } = null!;
        public string? LessonedLearned { get; set; }
        public string? AdditionalResourcesRequired { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtExercisesReportEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        public string? Name { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmEtTestTypeId { get; set; }
        [Required]
        public string? Result { get; set; } = null!;
        [Required]
        public string? NeedsMoreExercise { get; set; } = null!;
        public string? LessonedLearned { get; set; }
        public string? AdditionalResourcesRequired { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }
    }

    public class BcmEtExercisesReporFilterDto
    {


        public string? Name { get; set; } = "";
        public long? BcmEtTestTypeId { get; set; } = 0;
        public string? Result { get; set; } = "";
        public string? NeedsMoreExercise { get; set; } = "";
        public string? LessonedLearned { get; set; } = "";
        public string? AdditionalResourcesRequired { get; set; } = "";
        public long? ExerciseId { get; set; } = 0;

    }
}
