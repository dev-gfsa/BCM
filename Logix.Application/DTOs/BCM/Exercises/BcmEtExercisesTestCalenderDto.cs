using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtExercisesTestCalenderDto
    {

        public long Id { get; set; }
        //public string? Name { get; set; }
        public long TestCalenderType { get; set; }
        public string? PlanToTestid { get; set; }
        public long? Frquency { get; set; }
        public long? ExerciseId { get; set; }

        public bool? IsDeleted { get; set; }
    }


    public class CalenderAdd
    {
        public long? Id { get; set; }
        //[Required]

        //public string Name { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long TestCalenderType { get; set; }
        [Required]

        public string? PlanToTestid { get; set; }
        [Required]
        public long? Frquency { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }
        public List<BcmEtTimeExercisesTestCalenderAddDto> TemsList { get; set; }

    }

    public class CalenderList
    {
        public long Id { get; set; }
        //public string? Name { get; set; }
        public long TestCalenderType { get; set; }
        public string? TestType { get; set; }
        public string? PlanToTestid { get; set; }
        public string? Plantest { get; set; }
        public long? Frquency { get; set; }
        [Column("Test_Frequency")]
        public string? TestFrequency { get; set; }
        public long? ExerciseId { get; set; }
        public bool? IsDeleted { get; set; }


        public virtual List<BcmEtTimeExercisesTestCalenderDto> TemsList { get; set; }


    }

    public class CalenderEdit
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? Id { get; set; }
        //[Required]

        //public string Name { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long TestCalenderType { get; set; }
        [Required]

        public string? PlanToTestid { get; set; }
        [Required]
        public long? Frquency { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }
        public List<BcmEtTimeExercisesTestCalenderEditDto> TemsList { get; set; }
    }
    public class BcmEtExercisesTestCalenderAddDto
    {
        //[Required]

        //public string? Name { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long TestCalenderType { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public string? PlanToTestid { get; set; }
        [Required]
        public long? Frquency { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }


    }

    public class BcmEtExercisesTestCalenderEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        //[Required]
        //public string? Name { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long TestCalenderType { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public string? PlanToTestid { get; set; }
        [Required]

        public long? Frquency { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtExercisesTestCalenderFilterDto
    {

        //public string? Name { get; set; } = "";
        public long TestCalenderType { get; set; } = 0;
        public string? PlanToTestid { get; set; } = "";
        public long? Frquency { get; set; } = 0;
        public long? ExerciseId { get; set; } = 0;

    }

    public class BcmEtCalenderFilterDto
    {

        //public string? Name { get; set; } = "";
        public long TestCalenderType { get; set; } = 0;
        public string? PlanToTestid { get; set; } = "";
        public long? Frquency { get; set; } = 0;
        public long? ExerciseId { get; set; } = 0;
        public string? Year { get; set; } = "";
        public bool? Q1 { get; set; } = null;
        public bool? Q2 { get; set; } = null;
        public bool? Q3 { get; set; } = null;
        public bool? Q4 { get; set; } = null;

    }
}
