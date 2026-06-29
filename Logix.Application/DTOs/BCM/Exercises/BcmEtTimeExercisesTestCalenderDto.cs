using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTimeExercisesTestCalenderDto
    {

        public long Id { get; set; }
        public string? Year { get; set; }
        public bool? Q1 { get; set; }
        public bool? Q2 { get; set; }
        public bool? Q3 { get; set; }
        public bool? Q4 { get; set; }
        public long? ExercisesTestCalenderId { get; set; }

        public long? YearId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTimeExercisesTestCalenderAddDto
    {

        public long? Id { get; set; }
        [Required]
        public string? Year { get; set; } = null!;

        public bool? Q1 { get; set; }

        public bool? Q2 { get; set; }

        public bool? Q3 { get; set; }

        public bool? Q4 { get; set; }
        public long? ExercisesTestCalenderId { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? YearId { get; set; }



    }

    public class BcmEtTimeExercisesTestCalenderEditDto
    {
        [CustomRequired]
        [Range(0, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]

        public string? Year { get; set; } = null!;

        public bool? Q1 { get; set; }

        public bool? Q2 { get; set; }

        public bool? Q3 { get; set; }

        public bool? Q4 { get; set; }

        public long? ExercisesTestCalenderId { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? YearId { get; set; }

    }


    public class BcmEtTimeExercisesTestCalenderFlterDto
    {

        public string? Year { get; set; }
        public bool? Q1 { get; set; }
        public bool? Q2 { get; set; }
        public bool? Q3 { get; set; }
        public bool? Q4 { get; set; }
        public long? ExercisesTestCalenderId { get; set; }


        public long? YearId { get; set; }

    }
}
