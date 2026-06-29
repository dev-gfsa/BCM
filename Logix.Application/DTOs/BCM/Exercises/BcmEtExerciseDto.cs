using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtExerciseDto
    {

        public long Id { get; set; }

        public string? Name { get; set; }
        public long? TestTypeId { get; set; }

        public string? Description { get; set; }
        public string? Objectives { get; set; }

        public string? Date { get; set; }

        public string? Duration { get; set; }
        public long? BcmLocationId { get; set; }
        public long? Facilitator { get; set; }

        public string? DaysExerciseStart { get; set; }
        public string? Rate { get; set; }


        public long? ExercisesStateId { get; set; }


        public string? Rto { get; set; }


        public string? Rpo { get; set; }
        public bool? IsDeleted { get; set; }

    }

    public class BcmEtExerciseAddDto
    {
        [Required]
        public string? Name { get; set; } = null!;
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? TestTypeId { get; set; }

        public string? Description { get; set; }

        public string? Objectives { get; set; }

        public string? Date { get; set; }


        public string? Duration { get; set; }

        public long? BcmLocationId { get; set; }

        public long? Facilitator { get; set; }

        public string? DaysExerciseStart { get; set; } = null!;


        public string? Rate { get; set; }



        public long? ExercisesStateId { get; set; }


        public string? Rto { get; set; }


        public string? Rpo { get; set; }

    }
    public class ExercisesStateCharts
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string Color { get; set; }
        public int? Count { get; set; }
    }
    public class ExercisesTypeCharts
    {
        public long? Id { get; set; }
        public string? Name { get; set; }

        public int? Count { get; set; }
    }


    public class BcmEtExerciseEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]

        public string? Name { get; set; } = null!;
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? TestTypeId { get; set; }


        public string? Description { get; set; }
        

        public string? Objectives { get; set; } 
       

        public string? Date { get; set; } 
       
        public string? Duration { get; set; } 
       
        public long? BcmLocationId { get; set; }
       
        public long? Facilitator { get; set; }
        
        public string? DaysExerciseStart { get; set; } = null!;

        public string? Rate { get; set; }


        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExercisesStateId { get; set; }

        public string? Rto { get; set; }

        public string? Rpo { get; set; }

    }

    public class BcmEtExerciseFilterDto
    {

        public string? Name { get; set; } = "";
        public long? TestTypeId { get; set; } = 0;


        public string? Description { get; set; } = "";
        public string? Objectives { get; set; } = "";


        public string? Date { get; set; } = "";


        public string? Duration { get; set; } = "";
        public long? BcmLocationId { get; set; } = 0;
        public long? Facilitator { get; set; } = 0;


        public string? DaysExerciseStart { get; set; } = "";
        public string? Rate { get; set; } = "";




        public long? ExercisesStateId { get; set; } = 0;


        public string? Rto { get; set; } = "";


        public string? Rpo { get; set; } = "";


    }
}
