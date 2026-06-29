using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCallTreeExerciseListBDto
    {

        public long Id { get; set; }
        public long? BcmEmpId { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? ElapseTime { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtCallTreeExerciseListBAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpId { get; set; }
        [Required]
        public string? StartTime { get; set; } = null!;
        [Required]
        public string? EndTime { get; set; } = null!;

        public string? ElapseTime { get; set; }

        public string? Startdate { get; set; }
        public string? Enddate { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CallTreeExerciseMethodId { get; set; }
    }

    public class BcmEtCallTreeExerciseListBEditDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpId { get; set; }
        [Required]
        public string? StartTime { get; set; } = null!;
        [Required]
        public string? EndTime { get; set; } = null!;

        public string? Startdate { get; set; }
        public string? ElapseTime { get; set; }

        public string? Enddate { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CallTreeExerciseMethodId { get; set; }


    }

    public class BcmEtCallTreeExerciseListBFilterDto
    {


        public long? BcmEmpId { get; set; } = 0;
        public string? StartTime { get; set; } = "";
        public string? EndTime { get; set; } = "";
        public string? ElapseTime { get; set; } = "";
        public long? CallTreeExerciseMethodId { get; set; } = 0;
        public string? PersonContacted { get; set; } = "";



    }
}
