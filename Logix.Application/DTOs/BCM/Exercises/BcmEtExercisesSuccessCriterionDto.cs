using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtExercisesSuccessCriterionDto
    {


        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmEtExercisesSuccessCriterionAddDto
    {


        [CustomRequired]
        public string? Name { get; set; }

        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtExercisesSuccessCriterionEditDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]

        public string? Name { get; set; }


        public string? Description { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

        public long? SuccessRate { get; set; }

    }

    public class BcmEtExercisesSuccessCriterionFilterDto
    {



        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? ExerciseId { get; set; }

    }
}
