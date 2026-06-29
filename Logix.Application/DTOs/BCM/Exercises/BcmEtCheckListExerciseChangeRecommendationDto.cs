using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCheckListExerciseChangeRecommendationDto
    {
        public long Id { get; set; }
        public string? Text { get; set; }
        public int? IsRequired { get; set; }
        public string? Comments { get; set; }
        public long? ChlistExerciseMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtCheckListExerciseChangeRecommendationAddDto
    {
        [Required]
        public string? Text { get; set; } = null!;
        [Required]
        public int? IsRequired { get; set; } = null!;
        public string? Comments { get; set; }


        [Required, Range(1, Int64.MaxValue)]
        public long? ChlistExerciseMethodId { get; set; } = null!;


    }

    public class BcmEtCheckListExerciseChangeRecommendationEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Text { get; set; } = null!;
        [Required]
        public int? IsRequired { get; set; } = null!;
        public string? Comments { get; set; }

        [Required, Range(1, Int64.MaxValue)]
        public long? ChlistExerciseMethodId { get; set; } = null!;
    }

    public class BcmEtCheckListExerciseChangeRecommendationFilterDto
    {

        public string? Text { get; set; } = "";
        public int? IsRequired { get; set; } = 0;
        public string? Comments { get; set; } = "";
        public long? ChlistExerciseMethodId { get; set; } = 0;

    }
}
