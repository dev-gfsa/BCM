using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCallTreeExerciseMethodDto
    {
        public long Id { get; set; }
        public long? FunctionTest { get; set; }
        public string? Date { get; set; }

        public long? BcmLocationId { get; set; }

        public long? BcmEmpId { get; set; }
        public string TotalElapsedTime { get; set; } = null!;
        public string? SuccessRate { get; set; }
        public long? ExerciseId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtCallTreeExerciseMethodAddDto
    {


        [Required, Range(1, Int64.MaxValue)]
        public long? FunctionTest { get; set; }
        [Required]
        public string? Date { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpId { get; set; }
        public string TotalElapsedTime { get; set; } = null!;
        public string? SuccessRate { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }
    }

    public class BcmEtCallTreeExerciseMethodEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? FunctionTest { get; set; }
        [Required]
        public string? Date { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpId { get; set; }
        public string TotalElapsedTime { get; set; } = null!;
        public string? SuccessRate { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }


    }

    public class BcmEtCallTreeExerciseMethodFilterDto
    {

        public long? FunctionTest { get; set; } = 0;
        public string? Date { get; set; } = "";

        public long? BcmLocationId { get; set; } = 0;

        public long? BcmEmpId { get; set; } = 0;
        public string? TotalElapsedTime { get; set; } = "";
        public string? SuccessRate { get; set; } = "";
        public long? ExerciseId { get; set; } = 0;


    }
}
