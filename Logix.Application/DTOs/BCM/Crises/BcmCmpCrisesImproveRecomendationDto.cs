using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCrisesImproveRecomendationDto
    {

        public long Id { get; set; }
        public string? Issue { get; set; }
        public string? Description { get; set; }
        public string? Recommendation { get; set; }
        public long? BcmCrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpCrisesImproveRecomendationAddDto
    {

        [Required]
        public string? Issue { get; set; } = null!;
        public string? Description { get; set; }
        public string? Recommendation { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCrisesEventId { get; set; }

    }

    public class BcmCmpCrisesImproveRecomendationEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Issue { get; set; } = null!;
        public string? Description { get; set; }
        public string? Recommendation { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCrisesEventId { get; set; }

    }

    public class BcmCmpCrisesImproveRecomendationFilterDto
    {

        public string? Issue { get; set; } = "";
        public string? Description { get; set; } = "";
        public string? Recommendation { get; set; } = "";
        public long? BcmCrisesEventId { get; set; } = 0;

    }
}
