using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtSimTestChangeRecommendationDto
    {
        public long Id { get; set; }
        public string? ChangeText { get; set; }
        public int? IsRequired { get; set; }
        public string? Comments { get; set; }
        public long? SimTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }

    }

    public class BcmEtSimTestChangeRecommendationAddDto
    {

        [Required]
        public string? ChangeText { get; set; } = null!;
        [Required]
        public int? IsRequired { get; set; }
        public string? Comments { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtSimTestChangeRecommendationEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? ChangeText { get; set; } = null!;
        [Required]
        public int? IsRequired { get; set; }
        public string? Comments { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }



    }

    public class BcmEtSimTestChangeRecommendationFilterDto
    {

        public string? ChangeText { get; set; } = "";
        public int? IsRequired { get; set; } = 0;
        public string? Comments { get; set; } = "";
        public long? SimTestMethodId { get; set; } = 0;



    }
}
