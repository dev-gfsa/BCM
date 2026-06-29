using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCallTreeExerciseListumDto
    {
        public long Id { get; set; }
        public long? BcmEmpId { get; set; }

        public string? TimeOfContact { get; set; }

        public string? ContactMethod { get; set; }

        public string? ContactNumber { get; set; }

        public string? CauseOfFailure { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtCallTreeExerciseListumAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpId { get; set; }
        [Required]
        public string? TimeOfContact { get; set; } = null!;
        [Required]
        public string? ContactMethod { get; set; } = null!;

        public string? ContactNumber { get; set; }

        public string? CauseOfFailure { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CallTreeExerciseMethodId { get; set; }


    }

    public class BcmEtCallTreeExerciseListumEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpId { get; set; }
        [Required]
        public string? TimeOfContact { get; set; } = null!;
        [Required]
        public string? ContactMethod { get; set; } = null!;

        public string? ContactNumber { get; set; }

        public string? CauseOfFailure { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CallTreeExerciseMethodId { get; set; }
    }

    public class BcmEtCallTreeExerciseListumFilterDto
    {

        public long? BcmEmpId { get; set; } = 0;

        public string? TimeOfContact { get; set; } = "";

        public string? PersonContacted { get; set; } = "";


        public string? ContactMethod { get; set; } = "";


        public string? ContactNumber { get; set; } = "";

        public string? CauseOfFailure { get; set; } = "";
        public long? CallTreeExerciseMethodId { get; set; } = 0;


    }
}
